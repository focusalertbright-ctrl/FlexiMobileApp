-- POS: a Remarks column on each line (the body's fextra2, saved in fl_extrabody4101), printed under the item; the printed
-- bill also carries the customer's points balance as at the bill. And voucher_has_entries, for the app's "you can set
-- the bill number" hint while a type has no voucher yet.

-- POS Sales' fextra2 column becomes "Remarks" (Normal, text) where it is still the untouched hidden spare column, in
-- every company and the template (new companies copy it).
update public.fl_salesinvoicetransactionsettings
set fdgvsettings = regexp_replace(fdgvsettings,
        '(DBname(\d+)=fextra2,Fieldname\2=)fextra2(,preload\2=[^,]*,view\2=)Hidden',
        '\1Remarks\3Normal')
where fvoucherindex = 4101 and fdgvsettings ~ 'DBname(\d+)=fextra2,Fieldname\1=fextra2,preload\1=[^,]*,view\1=Hidden';

-- A stored voucher for printing (as 20261028000100), and now: each inventory line's extra fields with a value
-- ('extras': [{label, value}], the visible fextra2..15 columns of Transaction Settings, fextra1 being the description),
-- and for a POS bill to a customer (not the walk-in one) 'points': {balance} — earned less used on the bills up to this one.
create or replace function public.voucher_print(p_company_id uuid, p_type integer, p_id integer)
returns jsonb
language plpgsql
stable
set search_path = ''
as $$
declare
    c        uuid := app.require_company(p_company_id);
    t        app.voucher_definitions;
    s        jsonb;
    fr       record;
    v_party  integer;
    v_acc    integer;
    v_lines  jsonb;
    v_custom jsonb;
    v_footer jsonb;
    v_tot    jsonb;
    v_extras jsonb;
    v_points jsonb;
begin
    select * into t from app.voucher_definitions where vindex = p_type;
    if t.vindex is null then
        return null;
    end if;
    select d.*, h.fgross as h_gross, h.ftaxable as h_taxable, h.fcustomerorderno as h_orderno, h.fcustomerorderdate as h_orderdate, h.fcurrency as h_currency,
           coalesce(f.fscreenvalue15, 0) as h_roundoff, coalesce(f.fscreenvalue16, 0) as h_net
    into fr
    from public.fl_header h
    join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid and d.fvchindex = h.vind and d.ffirstrowflag = 0 and d.fsuspendflg <> 2
    left join public.fl_screenfooter f on f.company_id = h.company_id and f.fscreenid = h.hid
    where h.company_id = c and h.hid = p_id and h.vind = p_type
    order by d.fseqid limit 1;
    if fr.fbid is null then
        return null;
    end if;
    s := public.voucher_settings(c, p_type);
    v_party := case when t.party_is_debit then fr.fdebitacc else fr.fcreditacc end;
    v_acc := case when t.party_is_debit then fr.fcreditacc else fr.fdebitacc end;

    if t.kind = 'inventory' then
        select coalesce(jsonb_agg(jsonb_build_object('db', col ->> 'db', 'label', coalesce(nullif(col ->> 'caption', ''), col ->> 'db'))
                                  order by (col ->> 'order')::integer), '[]')
        into v_extras
        from jsonb_array_elements(coalesce(s -> 'columns', '[]')) col
        where col ->> 'db' ~ '^fextra([2-9]|1[0-5])$' and lower(coalesce(col ->> 'view', '')) <> 'hidden';

        execute format($q$
            select coalesce(jsonb_agg(jsonb_build_object(
                       'product', coalesce(nullif(btrim(p.fprintname), ''), p.fname, ''), 'description', coalesce(e.fextra1, ''),
                       'hsn', coalesce(p.fhsncode, ''), 'quantity', d.fqty, 'unit', coalesce(u.fname, ''), 'rate', d.frate,
                       'gross', d.fgross, 'discount', coalesce(sd.fdisval, 0) + coalesce(sd.fdisvalueval, 0),
                       'packing', coalesce(sd.fpackingval, 0), 'freight', coalesce(sd.ffrieightval, 0),
                       'taxable', coalesce(sd.ftaxableval, d.fgross),
                       'cgstRate', coalesce(sd.fcgstper, 0), 'cgst', coalesce(sd.fcgstval, 0),
                       'sgstRate', coalesce(sd.fsgstper, 0), 'sgst', coalesce(sd.fsgstval, 0),
                       'igstRate', coalesce(sd.figstper, 0), 'igst', coalesce(sd.figstval, 0),
                       'cess', coalesce(sd.fcessval, 0),
                       'total', coalesce(nullif(sd.fnettotalval, 0), coalesce(sd.ftaxableval, d.fgross) + coalesce(sd.fcgstval, 0)
                                + coalesce(sd.fsgstval, 0) + coalesce(sd.figstval, 0) + coalesce(sd.fcessval, 0)),
                       'extras', (select coalesce(jsonb_agg(jsonb_build_object('label', x ->> 'label',
                                         'value', case when btrim(to_jsonb(e) ->> (x ->> 'db')) ~ '^\d{4}-\d{2}-\d{2}'
                                                       then left(btrim(to_jsonb(e) ->> (x ->> 'db')), 10)
                                                       else btrim(to_jsonb(e) ->> (x ->> 'db')) end)), '[]')
                                  from jsonb_array_elements($4) x
                                  where coalesce(btrim(to_jsonb(e) ->> (x ->> 'db')), '') not in ('', '0')
                                    and to_jsonb(e) ->> (x ->> 'db') not like '1950-01-01%%' and to_jsonb(e) ->> (x ->> 'db') not like '1900-01-01%%'))
                       order by d.fseqid), '[]')
            from public.fl_data d
            left join public.fl_screendata sd on sd.company_id = d.company_id and sd.fscreenid = d.fbid
            left join public.fl_productmaster p on p.company_id = d.company_id and p.fmasterid = d.fprodid
            left join public.fl_unitsmaster u on u.company_id = d.company_id and u.fmasterid = d.funit
            left join public.%I e on e.company_id = d.company_id and e.feid = d.fbid
            where d.company_id = $1 and d.fhid = $2 and d.fvchindex = $3 and d.ffirstrowflag <> 2 and d.fsuspendflg <> 2 and d.fprodid > 0 $q$,
            'fl_extrabody' || p_type)
        into v_lines using c, p_id, p_type, v_extras;
        select jsonb_build_object(
                   'gross', fr.h_gross, 'taxable', fr.h_taxable,
                   'cgst', coalesce(sum((l ->> 'cgst')::float8), 0), 'sgst', coalesce(sum((l ->> 'sgst')::float8), 0),
                   'igst', coalesce(sum((l ->> 'igst')::float8), 0), 'cess', coalesce(sum((l ->> 'cess')::float8), 0),
                   'roundOff', fr.h_roundoff, 'net', fr.h_net)
        into v_tot from jsonb_array_elements(v_lines) l;
    else
        select coalesce(jsonb_agg(jsonb_build_object(
                   'account', coalesce(a.fname, ''),
                   'debit', case when d.fdebitamount < 0 then -d.fdebitamount else 0 end,
                   'credit', case when d.fdebitamount > 0 then d.fdebitamount else 0 end) order by d.fseqid), '[]')
        into v_lines
        from public.fl_data d
        left join public.fl_customermaster a on a.company_id = d.company_id and a.fmasterid = d.fdebitacc
        where d.company_id = c and d.fhid = p_id and d.fvchindex = p_type and d.ffirstrowflag <> 2 and d.fsuspendflg <> 2
          and t.kind = 'journal';
        v_tot := jsonb_build_object('net', case when t.kind = 'cashbank' then fr.fgross
                                                else (select coalesce(sum((l ->> 'debit')::float8), 0) from jsonb_array_elements(v_lines) l) end);
    end if;

    -- POS: the customer's points after this bill (bills dated before it, and those of its day up to it).
    if p_type = 4101 and v_party > 0
       and v_party <> coalesce((select fwalkin from public.fl_possettings where company_id = c and fmasterid = 1), 0)
       and (coalesce((select fpointsper from public.fl_possettings where company_id = c and fmasterid = 1), 0) > 0
            or exists (select 1 from public.fl_pospoints where company_id = c and fcustomer = v_party)) then
        v_points := jsonb_build_object('balance',
            (select coalesce(sum(pt.fearned - pt.fredeemed), 0) from public.fl_pospoints pt
             where pt.company_id = c and pt.fcustomer = v_party
               and (pt.fdate < fr.fdate or pt.fdate = fr.fdate and pt.fhid <= p_id)));
    end if;

    -- Custom fields as Transaction Settings shows them (visible, with a value).
    execute format('select to_jsonb(x) from public.%I x where company_id = $1 and fcustomid = $2', 'fl_customheader' || p_type)
    into v_custom using c, p_id;
    select coalesce(jsonb_agg(jsonb_build_object('label', cf ->> 'label', 'value',
               case when v_custom ->> ('fcustom' || (cf ->> 'slot')) ~ '^\d{4}-\d{2}-\d{2}' then left(v_custom ->> ('fcustom' || (cf ->> 'slot')), 10)
                    else v_custom ->> ('fcustom' || (cf ->> 'slot')) end) order by (cf ->> 'slot')::integer), '[]')
    into v_custom
    from jsonb_array_elements(coalesce(s -> 'customFields', '[]')) cf
    where lower(coalesce(cf ->> 'view', '')) <> 'hidden' and lower(coalesce(cf ->> 'dtype', '')) <> 'image'
      and coalesce(v_custom ->> ('fcustom' || (cf ->> 'slot')), '') not in ('', '0')
      and v_custom ->> ('fcustom' || (cf ->> 'slot')) not like '1950-01-01%' and v_custom ->> ('fcustom' || (cf ->> 'slot')) not like '1900-01-01%';

    -- Footer charges and deductions with an amount.
    select coalesce(jsonb_agg(jsonb_build_object('label', fi ->> 'label', 'value', (to_jsonb(f) ->> ('fscreenvalue' || (fi ->> 'slot')))::float8)
               order by (fi ->> 'slot')::integer), '[]')
    into v_footer
    from jsonb_array_elements(coalesce(s -> 'footerInputs', '[]')) fi
    join public.fl_screenfooter f on f.company_id = c and f.fscreenid = p_id
    where t.kind = 'inventory' and coalesce(fi ->> 'label', '') <> '' and lower(coalesce(fi ->> 'view', '')) <> 'hidden'
      and coalesce((to_jsonb(f) ->> ('fscreenvalue' || (fi ->> 'slot')))::float8, 0) <> 0;

    return jsonb_build_object(
        'title', t.title, 'kind', t.kind, 'number', fr.fvoucherno, 'date', fr.fdate, 'dueDate', fr.fduedate,
        'orderNo', coalesce(fr.h_orderno, ''),
        'orderDate', case when coalesce(fr.h_orderno, '') <> '' and fr.h_orderdate > '1950-01-01' then fr.h_orderdate end,
        'status', fr.fsuspendflg,
        'currency', (select jsonb_build_object('name', btrim(x.currname), 'code', btrim(x.currcode), 'symbol', btrim(x.currsymbol))
                     from public.fl_currency x where x.company_id = c and x.currid = fr.h_currency and x.currid <> 0),
        'company', (select jsonb_build_object('name', cd.fname, 'address', cd.fcompanyaddress, 'city', coalesce(ci.fname, ''),
                                              'state', coalesce(st.fname, ''), 'pincode', cd.fpin, 'gstin', cd.fgstin,
                                              'mobile', cd.fmobile, 'phone', cd.fphone, 'email', coalesce(cd.femail, ''))
                    from public.fl_companydetails cd
                    left join public.fl_city ci on ci.company_id = cd.company_id and ci.fmasterid = cd.fcity
                    left join public.fl_state st on st.company_id = cd.company_id and st.fmasterid = cd.fstate
                    where cd.company_id = c order by cd.fmasterid limit 1),
        'party', (select jsonb_build_object('name', coalesce(nullif(btrim(p.fprintname), ''), p.fname), 'address', p.faddress,
                                            'city', coalesce(ci.fname, ''), 'state', coalesce(st.fname, ''), 'pincode', p.fpincode,
                                            'gstin', p.fgstin, 'mobile', p.fmobile)
                  from public.fl_customermaster p
                  left join public.fl_city ci on ci.company_id = p.company_id and ci.fmasterid = p.fcity
                  left join public.fl_state st on st.company_id = p.company_id and st.fmasterid = p.fstate
                  where p.company_id = c and p.fmasterid = v_party and t.kind <> 'journal'),
        'placeOfSupply', (select fname from public.fl_state where company_id = c and fmasterid = fr.fstate and fr.fstate > 0),
        'account', (select fname from public.fl_customermaster where company_id = c and fmasterid = v_acc and t.kind = 'cashbank'),
        'lines', v_lines, 'custom', v_custom, 'footer', v_footer, 'totals', v_tot, 'points', v_points);
end
$$;

revoke all on function public.voucher_print(uuid, integer, integer) from public, anon;
grant execute on function public.voucher_print(uuid, integer, integer) to authenticated;

-- A voucher of the type is saved in the working financial year (the platform administrator too, unlike
-- voucher_numbering_locked): while none is, the app tells that the bill number may be set as wanted.
create or replace function public.voucher_has_entries(p_company_id uuid, p_type integer)
returns boolean
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return exists (select 1 from public.fl_companydetails cd
                   join public.fl_data d on d.company_id = cd.company_id and d.fvchindex = p_type and d.ffinid = cd.ffyear and d.fsuspendflg <> 2
                   where cd.company_id = c and cd.fmasterid = 1);
end
$$;

revoke all on function public.voucher_has_entries(uuid, integer) from public, anon;
grant execute on function public.voucher_has_entries(uuid, integer) to authenticated;
