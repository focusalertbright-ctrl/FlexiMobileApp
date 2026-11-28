-- Credit Note / Debit Note, e-invoice fields hidden on the Sales Invoice, and voucher printing.
--
-- Sales Return (101) is called Credit Note and Purchase Return (3101) Debit Note, in the voucher definitions and in
-- every company's fl_vouchertypes (the name reports show). The Sales Invoice custom fields of the e-invoice
-- (Transaction Type, IRN Number, Ack No, Ack Date, Cancel Reason, Cancel Date) are set to Hidden in Transaction
-- Settings: they keep their data and come back by setting the view to Normal again. public.voucher_print returns a
-- stored voucher as it is printed.

-- ---------------------------------------------------------------- names

update app.voucher_definitions set title = 'Credit Note', number_label = 'Credit Note No' where vindex = 101;
update app.voucher_definitions set title = 'Debit Note', number_label = 'Debit Note No' where vindex = 3101;
update public.fl_vouchertypes set fvouchername = 'Credit Note' where fvouchertype = 101 and fvouchername = 'SalesReturn';
update public.fl_vouchertypes set fvouchername = 'Debit Note' where fvouchertype = 3101 and fvouchername = 'PurchaseReturn';

-- ---------------------------------------------------------------- e-invoice fields hidden

do $$
declare
    i integer;
begin
    for i in 1 .. 30 loop
        execute format(
            'update public.fl_salesinvoicetransactionsettings set %I = ''Hidden'' where fvoucherindex = 3000 and %I in '
            '(''Transaction Type'', ''IRN Number'', ''Ack No'', ''Ack Date'', ''Cancel Reason'', ''Cancel Date'')',
            'fcustom' || i || 'view', 'fcustom' || i || 'text');
    end loop;
end
$$;

-- ---------------------------------------------------------------- printing

-- A stored voucher for printing: {title, number, date, dueDate, orderNo, status, kind, company {...}, party {...},
-- account, lines [...], custom [{label, value}], footer [{label, value}], totals {...}}; null when there is none.
-- Inventory lines carry product, description, hsn, quantity, unit, rate, gross, discount, taxable, the GST rates and
-- amounts and the line total; cash / bank and journal lines carry the account with its debit and credit.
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
begin
    select * into t from app.voucher_definitions where vindex = p_type;
    if t.vindex is null then
        return null;
    end if;
    select d.*, h.fgross as h_gross, h.ftaxable as h_taxable, h.fcustomerorderno as h_orderno,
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
        execute format($q$
            select coalesce(jsonb_agg(jsonb_build_object(
                       'product', coalesce(nullif(btrim(p.fprintname), ''), p.fname, ''), 'description', coalesce(e.fextra1, ''),
                       'hsn', coalesce(p.fhsncode, ''), 'quantity', d.fqty, 'unit', coalesce(u.fname, ''), 'rate', d.frate,
                       'gross', d.fgross, 'discount', coalesce(sd.fdisval, 0) + coalesce(sd.fdisvalueval, 0),
                       'taxable', coalesce(sd.ftaxableval, d.fgross),
                       'cgstRate', coalesce(sd.fcgstper, 0), 'cgst', coalesce(sd.fcgstval, 0),
                       'sgstRate', coalesce(sd.fsgstper, 0), 'sgst', coalesce(sd.fsgstval, 0),
                       'igstRate', coalesce(sd.figstper, 0), 'igst', coalesce(sd.figstval, 0),
                       'cess', coalesce(sd.fcessval, 0),
                       'total', coalesce(nullif(sd.fnettotalval, 0), coalesce(sd.ftaxableval, d.fgross) + coalesce(sd.fcgstval, 0)
                                + coalesce(sd.fsgstval, 0) + coalesce(sd.figstval, 0) + coalesce(sd.fcessval, 0))) order by d.fseqid), '[]')
            from public.fl_data d
            left join public.fl_screendata sd on sd.company_id = d.company_id and sd.fscreenid = d.fbid
            left join public.fl_productmaster p on p.company_id = d.company_id and p.fmasterid = d.fprodid
            left join public.fl_unitsmaster u on u.company_id = d.company_id and u.fmasterid = d.funit
            left join public.%I e on e.company_id = d.company_id and e.feid = d.fbid
            where d.company_id = $1 and d.fhid = $2 and d.fvchindex = $3 and d.ffirstrowflag <> 2 and d.fsuspendflg <> 2 and d.fprodid > 0 $q$,
            'fl_extrabody' || p_type)
        into v_lines using c, p_id, p_type;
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
        'orderNo', coalesce(fr.h_orderno, ''), 'status', fr.fsuspendflg,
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
        'lines', v_lines, 'custom', v_custom, 'footer', v_footer, 'totals', v_tot);
end
$$;

revoke all on function public.voucher_print(uuid, integer, integer) from public, anon;
grant execute on function public.voucher_print(uuid, integer, integer) to authenticated;

-- The isolation guard after every migration.
do $$
declare
    problems text;
begin
    select string_agg(object || ': ' || problem, E'\n') into problems from app.tenant_isolation_problems();
    if problems is not null then
        raise exception E'Company isolation check failed:\n%', problems;
    end if;
end
$$;
