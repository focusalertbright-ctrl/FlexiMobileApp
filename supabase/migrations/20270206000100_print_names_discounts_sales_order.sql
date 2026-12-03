-- Prints follow master renames, print the discounts clearly, and Sales Order fixes.
--
-- * Print name follows the name: a master whose print name is only a copy of its name (POS's new customer is saved so)
--   gets the new name as its print name too when it is renamed, in every master with a print name. The app's Account
--   Master has no print name box, so before this a renamed customer still printed under the old name. A product's
--   lines whose description was a copy of its old print name take the new one (the description prints under the item).
--   Customers / products renamed before this, whose audit log shows they were added under the print name they still
--   have, are corrected once.
-- * voucher_print (as 20270201000100): each line's discount % ('discountRate': Disc % of a percentage column, 0 when
--   given in rupees) and each footer amount's % ('rate', percentage inputs only), so the bill can say "Disc 10%".
-- * Sales Order (3301): where its grid adds no tax to the net (the template's: gross only, discount and tax hidden), it
--   takes the Sales Invoice's grid so lines and totals are worked out as on the invoice; its footer's TCS %, Overall Dis
--   and Overall Freight (special inputs that work nothing out) are hidden.
-- * sales_order_pending also gives each line's order Customer Order No / Date (an invoice made from it takes them) and
--   the line's value as ordered (tax and discount in), for the pending value.

-- ---------------------------------------------------------------- print name follows the name
create or replace function app.print_name_follows_name()
returns trigger
language plpgsql
set search_path = ''
as $$
begin
    if new.fname is distinct from old.fname and new.fprintname is not distinct from old.fprintname
       and lower(btrim(coalesce(old.fprintname, ''))) = lower(btrim(coalesce(old.fname, ''))) and btrim(coalesce(old.fprintname, '')) <> '' then
        new.fprintname := new.fname;
    end if;
    return new;
end
$$;
revoke all on function app.print_name_follows_name() from public, anon, authenticated;

do $$
declare
    t text;
begin
    for t in select c1.table_name from information_schema.columns c1
             join information_schema.columns c2 on c2.table_schema = c1.table_schema and c2.table_name = c1.table_name and c2.column_name = 'fprintname'
             join information_schema.tables tb on tb.table_schema = c1.table_schema and tb.table_name = c1.table_name and tb.table_type = 'BASE TABLE'
             where c1.table_schema = 'public' and c1.column_name = 'fname' and c1.table_name like 'fl\_%' loop
        execute format('drop trigger if exists %I on public.%I', t || '_print_name', t);
        execute format('create trigger %I before update of fname on public.%I for each row execute function app.print_name_follows_name()',
                       t || '_print_name', t);
    end loop;
end
$$;

-- A product's printed name changed: the lines whose description is its old printed name (filled in from it when the
-- line was entered) take the new one.
create or replace function app.product_name_to_lines()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
declare
    old_p text := coalesce(nullif(btrim(old.fprintname), ''), btrim(old.fname));
    new_p text := coalesce(nullif(btrim(new.fprintname), ''), btrim(new.fname));
    t     record;
begin
    if old_p = new_p or old_p = '' then
        return null;
    end if;
    for t in select c.table_name, substring(c.table_name from '\d+$')::integer as vind from information_schema.columns c
             where c.table_schema = 'public' and c.table_name ~ '^fl_extrabody\d+$' and c.column_name = 'fextra1' loop
        execute format('update public.%I e set fextra1 = $1 from public.fl_data d
                        where e.company_id = $3 and d.company_id = $3 and d.fvchindex = $5 and d.fbid = e.feid and d.fprodid = $4
                          and btrim(e.fextra1) = $2', t.table_name)
        using new_p, old_p, new.company_id, new.fmasterid, t.vind;
    end loop;
    return null;
end
$$;
revoke all on function app.product_name_to_lines() from public, anon, authenticated;

drop trigger if exists fl_productmaster_name_to_lines on public.fl_productmaster;
create trigger fl_productmaster_name_to_lines after update of fname, fprintname on public.fl_productmaster
for each row when (old.fname is distinct from new.fname or old.fprintname is distinct from new.fprintname)
execute function app.product_name_to_lines();

-- Renamed before this: added under the print name they still have (the audit log's first "Added" for the record),
-- renamed since.
update public.fl_customermaster m set fprintname = m.fname
where btrim(m.fprintname) <> '' and lower(btrim(m.fprintname)) <> lower(btrim(m.fname)) and m.fisgrp = 0
  and exists (select 1 from app_private.audit_log a
              where a.company_id = m.company_id and a.record_key = 'fl_customermaster:' || m.fmasterid and a.action = 'Added'
                and lower(btrim(a.record)) = lower(btrim(m.fprintname)));
update public.fl_productmaster m set fprintname = m.fname
where btrim(m.fprintname) <> '' and lower(btrim(m.fprintname)) <> lower(btrim(m.fname)) and m.fisgrp = 0
  and exists (select 1 from app_private.audit_log a
              where a.company_id = m.company_id and a.record_key = 'fl_productmaster:' || m.fmasterid and a.action = 'Added'
                and lower(btrim(a.record)) = lower(btrim(m.fprintname)));

-- ---------------------------------------------------------------- Sales Order grid and footer
create or replace function app.grid_adds_tax(p_grid text)
returns boolean
language plpgsql
immutable
set search_path = ''
as $$
declare
    n text;
    col text;
begin
    foreach col in array array['fcgstval', 'figstval', 'fnettotalval'] loop
        n := substring(coalesce(p_grid, '') from 'DBname(\d+)=' || col || ',');
        if n is not null and p_grid ~* ('addtonet' || n || '=Yes') then
            return true;
        end if;
    end loop;
    return false;
end
$$;

update public.fl_salesinvoicetransactionsettings so
set fdgvsettings = si.fdgvsettings
from public.fl_salesinvoicetransactionsettings si
where so.fvoucherindex = 3301 and si.company_id = so.company_id and si.fvoucherindex = 3000
  and not app.grid_adds_tax(so.fdgvsettings) and app.grid_adds_tax(si.fdgvsettings);

update public.fl_salesinvoicefootersettings
set finput13view = case when finput13text ~* 'tcs' then 'Hidden' else finput13view end,
    finput14view = case when finput14text ~* 'dis' then 'Hidden' else finput14view end,
    finput15view = case when finput15text ~* 'freight' then 'Hidden' else finput15view end
where fvoucherindex = 3301;

drop function app.grid_adds_tax(text);

-- ---------------------------------------------------------------- printing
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
    v_disper boolean;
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
        -- Disc % is a percentage (not rupees) unless its column says Value.
        v_disper := not exists (select 1 from jsonb_array_elements(coalesce(s -> 'columns', '[]')) col
                                where col ->> 'db' = 'fdisper' and lower(coalesce(col ->> 'formulatype', '')) = 'value');

        execute format($q$
            select coalesce(jsonb_agg(jsonb_build_object(
                       'product', coalesce(nullif(btrim(p.fprintname), ''), p.fname, ''), 'description', coalesce(e.fextra1, ''),
                       'hsn', coalesce(p.fhsncode, ''), 'quantity', d.fqty, 'unit', coalesce(u.fname, ''), 'rate', d.frate,
                       'gross', d.fgross, 'discount', coalesce(sd.fdisval, 0) + coalesce(sd.fdisvalueval, 0),
                       'discountRate', case when $5 and coalesce(sd.fdisvalueval, 0) = 0 then coalesce(sd.fdisper, 0) else 0 end,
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
        into v_lines using c, p_id, p_type, v_extras, v_disper;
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

    -- Footer charges and deductions with an amount; a percentage input also its %.
    select coalesce(jsonb_agg(jsonb_build_object('label', fi ->> 'label', 'value', (to_jsonb(f) ->> ('fscreenvalue' || (fi ->> 'slot')))::float8,
                                                 'rate', case when lower(coalesce(fi ->> 'formulatype', '')) = 'value' then 0
                                                              else coalesce((to_jsonb(f) ->> ('fscreenper' || (fi ->> 'slot')))::float8, 0) end)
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

-- ---------------------------------------------------------------- pending order lines
drop function if exists public.sales_order_pending(uuid, integer, integer, integer);
create function public.sales_order_pending(p_company_id uuid, p_party integer default 0, p_exclude integer default 0, p_order integer default 0)
returns table (link integer, hid integer, vno text, fdate date, party integer, customer text, product integer, product_name text, unit integer,
               tax integer, rate double precision, ordered double precision, pending double precision, entries jsonb,
               order_no text, order_date date, line_value double precision)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not (app.has_right(c, 'Sales Invoice', 'add') or app.has_right(c, 'Sales Invoice', 'edit') or app.has_right(c, 'Sales Order', 'view')) then
        raise exception 'You don''t have rights to the Sales Orders.' using errcode = '42501';
    end if;
    return query
    select l.link, l.hid, l.vno, l.fdate, l.party, coalesce(a.fname, '')::text, l.product, coalesce(p.fname, '')::text, l.unit, l.tax, l.rate,
           l.ordered, l.pending,
           (select coalesce(jsonb_object_agg(k, (to_jsonb(s) ->> k)::float8), '{}')
            from unnest(array['fdisper', 'fdisvalueper', 'fpackingper', 'ffreightper']) k where coalesce((to_jsonb(s) ->> k)::float8, 0) <> 0),
           coalesce(btrim(h.fcustomerorderno), '')::text,
           case when coalesce(btrim(h.fcustomerorderno), '') <> '' and h.fcustomerorderdate > '1950-01-01' then h.fcustomerorderdate::date end,
           abs(coalesce(nullif(s.fnettotalval, 0), l.ordered * l.rate))
    from app.sales_order_lines(c, p_exclude) l
    left join public.fl_screendata s on s.company_id = c and s.fscreenid = l.bid
    left join public.fl_header h on h.company_id = c and h.hid = l.hid and h.vind = 3301
    left join public.fl_customermaster a on a.company_id = c and a.fmasterid = l.party
    left join public.fl_productmaster p on p.company_id = c and p.fmasterid = l.product
    where l.pending > 1e-9 and not l.closed and (p_party = 0 or l.party = p_party) and (p_order = 0 or l.hid = p_order)
    order by l.fdate, l.vno, l.bid;
end
$$;

revoke all on function public.sales_order_pending(uuid, integer, integer, integer) from public, anon;
grant execute on function public.sales_order_pending(uuid, integer, integer, integer) to authenticated;
