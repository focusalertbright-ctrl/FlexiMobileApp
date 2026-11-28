-- Reports › Account List shows only the account types the app's Accounts list shows (master_group_report takes
-- p_types / p_except; called with three arguments it lists every type, as before).

drop function if exists public.master_group_report(uuid, text, integer);

-- Every account (p_kind 'account') or product ('product') under group p_group and the groups below it (0: all), in
-- group then name order, with its details. Groups themselves are not rows. Needs the master's View right.
-- Accounts: only of account types p_types (null: all) and not p_except, as the app's Accounts list.
create or replace function public.master_group_report(p_company_id uuid, p_kind text, p_group integer,
                                                       p_types integer[] default null, p_except integer[] default '{}')
returns jsonb
language plpgsql
stable
set search_path = ''
as $$
declare
    c     uuid := app.require_company(p_company_id);
    today date;
begin
    if p_kind not in ('account', 'product') then
        return '[]'::jsonb;
    end if;
    if not app.has_right(c, case p_kind when 'account' then 'Account Master' else 'Product Master' end, 'view') then
        raise exception 'You don''t have rights to view the %.', case p_kind when 'account' then 'Account Master' else 'Product Master' end;
    end if;
    select (now() at time zone time_zone)::date into today from public.companies where id = c;

    if p_kind = 'account' then
        return coalesce((
            with recursive tree as (
                select m.fmasterid from public.fl_customermaster m
                where m.company_id = c and m.fisgrp = 1 and (coalesce(p_group, 0) = 0 or m.fmasterid = p_group)
                union
                select k.fmasterid from public.fl_customermaster k join tree t on k.fgrpid = t.fmasterid
                where k.company_id = c and k.fisgrp = 1
            )
            select jsonb_agg(jsonb_build_object(
                       'id', m.fmasterid, 'name', m.fname, 'code', coalesce(m.fcode, ''), 'group', coalesce(g.fname, ''),
                       'type', coalesce(ty.fname, ''),
                       'mobile', btrim(coalesce(nullif(btrim(m.fcountrycode), '') || ' ', '') || coalesce(m.fmobile, '')),
                       'email', coalesce(m.femail, ''), 'address', coalesce(m.faddress, ''), 'city', coalesce(ci.fname, ''),
                       'state', coalesce(st.fname, ''), 'country', coalesce(co.fname, ''), 'pin', coalesce(m.fpincode, ''),
                       'gstin', coalesce(m.fgstin, ''), 'pan', coalesce(m.fpan, ''), 'taxpayer', coalesce(tp.fname, ''),
                       'businessType', coalesce(bt.fname, ''), 'creditLimit', coalesce(m.fcreditlimit, 0), 'creditDays', coalesce(m.fcreditdays, 0),
                       'paymentTerms', coalesce(pt.fname, ''), 'active', coalesce(h.fstatus, 1) <> 0)
                   order by lower(coalesce(g.fname, '')), lower(m.fname))
            from public.fl_customermaster m
            join tree t on t.fmasterid = m.fgrpid
            left join public.fl_customerheader h on h.company_id = c and h.fheaderid = m.fheaderid
            left join public.fl_customermaster g on g.company_id = c and g.fmasterid = m.fgrpid
            left join public.fl_accountype ty on ty.company_id = c and ty.fmasterid = m.faccountype
            left join public.fl_city ci on ci.company_id = c and ci.fmasterid = m.fcity and m.fcity <> 0
            left join public.fl_state st on st.company_id = c and st.fmasterid = m.fstate and m.fstate <> 0
            left join public.fl_country co on co.company_id = c and co.fmasterid = m.fcountry and m.fcountry <> 0
            left join public.fl_taxpayer tp on tp.company_id = c and tp.fmasterid = m.ftypeoftexpayer and m.ftypeoftexpayer <> 0
            left join public.fl_businesstype bt on bt.company_id = c and bt.fmasterid = m.fbusinesstype and m.fbusinesstype <> 0
            left join public.fl_paymentterms pt on pt.company_id = c and pt.fmasterid = m.fpayterms and m.fpayterms <> 0
            where m.company_id = c and m.fisgrp = 0 and m.fmasterid <> 0
              and (p_types is null or m.faccountype = any (p_types)) and m.fmasterid <> all (coalesce(p_except, '{}'))), '[]'::jsonb);
    end if;

    return coalesce((
        with recursive tree as (
            select m.fmasterid from public.fl_productmaster m
            where m.company_id = c and m.fisgrp = 1 and (coalesce(p_group, 0) = 0 or m.fmasterid = p_group)
            union
            select k.fmasterid from public.fl_productmaster k join tree t on k.fgrpid = t.fmasterid
            where k.company_id = c and k.fisgrp = 1
        )
        select jsonb_agg(jsonb_build_object(
                   'id', m.fmasterid, 'name', m.fname, 'code', coalesce(m.fcode, ''), 'group', coalesce(g.fname, ''),
                   'type', coalesce(ty.fname, ''), 'category', coalesce(ca.fname, ''), 'hsn', coalesce(m.fhsncode, ''),
                   'tax', coalesce(tx.fname, ''), 'unit', coalesce(un.fname, ''), 'barcode', coalesce(m.fbarcode, ''),
                   'sellingRate', coalesce(sr.frate, 0), 'buyingRate', coalesce(br.frate, 0), 'active', coalesce(h.fstatus, 1) <> 0)
               order by lower(coalesce(g.fname, '')), lower(m.fname))
        from public.fl_productmaster m
        join tree t on t.fmasterid = m.fgrpid
        left join public.fl_productheader h on h.company_id = c and h.fheaderid = m.fheaderid
        left join public.fl_productmaster g on g.company_id = c and g.fmasterid = m.fgrpid
        left join public.fl_productype ty on ty.company_id = c and ty.fmasterid = m.faccountype
        left join public.fl_productcategory ca on ca.company_id = c and ca.fmasterid = m.fproductcategory
        left join public.fl_taxmaster tx on tx.company_id = c and tx.fmasterid = m.ftax and m.ftax <> 0
        left join public.fl_unitconversion uc on uc.company_id = c and uc.fproductid = m.fmasterid
        left join public.fl_unitsmaster un on un.company_id = c and un.fmasterid = uc.funit1
        left join lateral (
            select r.frate from public.fl_ratemaster r
            where r.company_id = c and r.fprodid = m.fmasterid and r.faccounttype = 1 and r.fpricebookid = 1 and r.faccountid = 0
              and r.fcostcenterid = 0 and r.fdate <= today
            order by r.fdate desc, r.fmasterid desc limit 1) sr on true
        left join lateral (
            select r.frate from public.fl_ratemaster r
            where r.company_id = c and r.fprodid = m.fmasterid and r.faccounttype = 2 and r.fpricebookid = 1 and r.faccountid = 0
              and r.fcostcenterid = 0 and r.fdate <= today
            order by r.fdate desc, r.fmasterid desc limit 1) br on true
        where m.company_id = c and m.fisgrp = 0 and m.fmasterid <> 0), '[]'::jsonb);
end
$$;

revoke all on function public.master_group_report(uuid, text, integer, integer[], integer[]) from public, anon;
grant execute on function public.master_group_report(uuid, text, integer, integer[], integer[]) to authenticated;
