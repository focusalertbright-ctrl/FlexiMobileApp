-- The web's voucher report (Reports/{type}: VoucherReportRepository) for the app: the lines a voucher type's report is
-- built from, and each master filter's choices. The app groups them into the view (Voucher-wise, Detail, Month-wise,
-- Week-wise, Year-wise, by party / account / product / cost center / warehouse) with the columns of the company's
-- report settings (fl_reportvchcolumn), as VoucherReportBuilder does.
--
-- Lines: fl_data joined to fl_header and fl_screendata (and the voucher's fl_screenfooter), of the voucher type,
-- approved (or only suspended), not deleted (ffirstrowflag 2), dated within the range unless all dates (the year-wise
-- view), narrowed by debit / credit account, product, cost center and warehouse; a chosen master takes in everything
-- below it (a group, its members). Each line carries its non-zero numbers by column name (fl_data first, then fl_screendata;
-- the footer's fscreenperN / fscreenvalueN over both) and, when asked for, text columns of flview_datareport,
-- fl_customheaderN and fl_extrabodyN (in that order of preference). Rights: the type's report right ("Sales Report,
-- view", "Purchase Bill Report,view", ...).

create or replace function app.report_subtree(p_company uuid, p_table text, p_id integer)
returns setof integer
language plpgsql
stable
set search_path = ''
as $$
begin
    if p_table not in ('fl_customermaster', 'fl_productmaster', 'fl_costcentermaster', 'fl_warehouse') then
        raise exception 'Not a report master: %', p_table;
    end if;
    return query execute format($q$
        with recursive t as (
            select fmasterid from public.%1$I where company_id = $1 and fmasterid = $2
            union
            select m.fmasterid from public.%1$I m join t on m.fgrpid = t.fmasterid
            where m.company_id = $1 and m.fmasterid <> m.fgrpid and m.fmasterid <> 0)
        select fmasterid from t
        $q$, p_table) using p_company, p_id;
end
$$;

-- The reported lines' fbid: type, status, dates and the master filters, without p_skip's own (a filter's choices).
create or replace function app.report_voucher_line_ids(p_company uuid, p_voucher_type integer, p_from date, p_to date, p_all_dates boolean,
    p_debit integer, p_credit integer, p_product integer, p_cost_center integer, p_warehouse integer, p_suspended_only boolean,
    p_skip text default '')
returns setof integer
language sql
stable
set search_path = ''
as $$
    select d.fbid
    from public.fl_data d
    join public.fl_header h on h.company_id = d.company_id and h.hid = d.fhid
    join public.fl_screendata s on s.company_id = d.company_id and s.fscreenid = d.fbid
    where d.company_id = p_company and d.fvchindex = p_voucher_type and d.ffirstrowflag <> 2
      and (case when p_suspended_only then d.fsuspendflg not in (0, 2, 3) else d.fsuspendflg not in (1, 2, 3) end)
      and (p_all_dates or (d.fdate >= p_from and d.fdate <= p_to))
      and (coalesce(p_debit, 0) <= 0 or p_skip = 'debit' or d.fdebitacc in (select app.report_subtree(p_company, 'fl_customermaster', p_debit)))
      and (coalesce(p_credit, 0) <= 0 or p_skip = 'credit' or d.fcreditacc in (select app.report_subtree(p_company, 'fl_customermaster', p_credit)))
      and (coalesce(p_product, 0) <= 0 or p_skip = 'product' or d.fprodid in (select app.report_subtree(p_company, 'fl_productmaster', p_product)))
      and (coalesce(p_cost_center, 0) <= 0 or p_skip = 'costCenter'
           or d.fcostcenter in (select app.report_subtree(p_company, 'fl_costcentermaster', p_cost_center)))
      and (coalesce(p_warehouse, 0) <= 0 or p_skip = 'warehouse' or d.fwarehouse in (select app.report_subtree(p_company, 'fl_warehouse', p_warehouse)))
$$;

create or replace function app.require_voucher_report(p_company uuid, p_voucher_type integer)
returns void
language plpgsql
stable
set search_path = ''
as $$
declare
    item text;
begin
    select case when vindex = 3000 then 'Sales Report' else rights_item || ' Report' end into item
    from app.voucher_definitions where vindex = p_voucher_type;
    if item is null then
        raise exception 'Unknown voucher type %', p_voucher_type using errcode = '22023';
    end if;
    if not app.has_right(p_company, item, 'view') then
        raise exception 'You don''t have rights to view this report.' using errcode = '42501';
    end if;
end
$$;

create or replace function public.report_voucher_lines(p_company_id uuid, p_voucher_type integer, p_from date, p_to date, p_all_dates boolean default false,
    p_debit integer default 0, p_credit integer default 0, p_product integer default 0, p_cost_center integer default 0, p_warehouse integer default 0,
    p_suspended_only boolean default false, p_texts text[] default '{}')
returns jsonb
language plpgsql
stable
set search_path = ''
as $$
declare
    c      uuid := app.require_company(p_company_id);
    texts  text[] := coalesce(p_texts, '{}');
    header boolean := to_regclass(format('public.fl_customheader%s', p_voucher_type)) is not null;
    extra  boolean := to_regclass(format('public.fl_extrabody%s', p_voucher_type)) is not null;
    text_sql text := '''{}''::jsonb';
    joins  text := '';
    result jsonb;
begin
    perform app.require_voucher_report(c, p_voucher_type);
    if cardinality(texts) > 0 then
        -- The text columns asked for, from where they are: the view first, then the custom header, then the extra body.
        joins := ' left join lateral (select to_jsonb(vr) as j from public.flview_datareport vr where vr.company_id = d.company_id and vr.fbid = d.fbid limit 1) tv on true';
        text_sql := 'coalesce(tv.j, ''{}'')';
        if header then
            joins := joins || format(' left join public.fl_customheader%s ch on ch.company_id = d.company_id and ch.fcustomid = d.fhid', p_voucher_type);
            text_sql := format('coalesce(to_jsonb(ch), ''{}'') || %s', text_sql);
        end if;
        if extra then
            joins := joins || format(' left join public.fl_extrabody%s eb on eb.company_id = d.company_id and eb.feid = d.fbid', p_voucher_type);
            text_sql := format('coalesce(to_jsonb(eb), ''{}'') || %s', text_sql);
        end if;
        text_sql := format('(select coalesce(jsonb_object_agg(e.key, e.value #>> ''{}''), ''{}'') from jsonb_each(%s) e where e.key = any ($3) and e.value <> ''null'')', text_sql);
    end if;
    execute format($q$
        select coalesce(jsonb_agg(jsonb_build_object(
                   'hid', d.fhid, 'bid', d.fbid, 'seq', d.fseqid, 'no', coalesce(d.fvoucherno, ''), 'date', d.fdate, 'status', d.fsuspendflg,
                   'first', d.ffirstrowflag = 0, 'orderNo', btrim(coalesce(h.fcustomerorderno, '')),
                   'debit', jsonb_build_array(d.fdebitacc, btrim(coalesce(dm.fname, ''))),
                   'credit', jsonb_build_array(d.fcreditacc, btrim(coalesce(cm.fname, ''))),
                   'product', jsonb_build_array(d.fprodid, btrim(coalesce(pm.fname, ''))),
                   'costCenter', jsonb_build_array(d.fcostcenter, btrim(coalesce(cc.fname, ''))),
                   'warehouse', jsonb_build_array(d.fwarehouse, btrim(coalesce(wh.fname, ''))),
                   'values', (select coalesce(jsonb_object_agg(e.key, e.value), '{}')
                              from jsonb_each(to_jsonb(s) || to_jsonb(d) || coalesce(ft.j, '{}')) e
                              where jsonb_typeof(e.value) = 'number' and (e.value #>> '{}')::numeric <> 0),
                   'texts', %s
               ) order by d.fdate, d.fhid, d.fseqid), '[]')
        from public.fl_data d
        join public.fl_header h on h.company_id = d.company_id and h.hid = d.fhid
        join public.fl_screendata s on s.company_id = d.company_id and s.fscreenid = d.fbid
        left join public.fl_screenfooter f on f.company_id = d.company_id and f.fscreenid = h.hid
        left join lateral (select jsonb_object_agg(e.key, e.value) as j from jsonb_each(to_jsonb(f)) e where e.key ~ '^fscreen(per|value)[0-9]+$') ft on true
        left join public.fl_customermaster dm on dm.company_id = d.company_id and dm.fmasterid = d.fdebitacc
        left join public.fl_customermaster cm on cm.company_id = d.company_id and cm.fmasterid = d.fcreditacc
        left join public.fl_productmaster pm on pm.company_id = d.company_id and pm.fmasterid = d.fprodid
        left join public.fl_costcentermaster cc on cc.company_id = d.company_id and cc.fmasterid = d.fcostcenter
        left join public.fl_warehouse wh on wh.company_id = d.company_id and wh.fmasterid = d.fwarehouse
        %s
        where d.company_id = $1 and d.fbid in (select x from unnest($2) x)
        $q$, text_sql, joins)
    into result
    using c, array(select app.report_voucher_line_ids(c, p_voucher_type, p_from, p_to, coalesce(p_all_dates, false), p_debit, p_credit, p_product,
                                                       p_cost_center, p_warehouse, coalesce(p_suspended_only, false))), texts;
    return result;
end
$$;

-- A filter's choices (VoucherReportRepository.OptionsAsync): the masters on the reported lines that pass the other
-- filters, the groups above them (a group can be chosen), and the current choice; groups first, then by name.
create or replace function public.report_voucher_filter_options(p_company_id uuid, p_voucher_type integer, p_field text, p_from date, p_to date,
    p_all_dates boolean default false, p_debit integer default 0, p_credit integer default 0, p_product integer default 0,
    p_cost_center integer default 0, p_warehouse integer default 0, p_suspended_only boolean default false)
returns table (id integer, name text, is_group boolean)
language plpgsql
stable
set search_path = ''
as $$
declare
    c      uuid := app.require_company(p_company_id);
    col    text := case p_field when 'debit' then 'fdebitacc' when 'credit' then 'fcreditacc' when 'product' then 'fprodid'
                                when 'costCenter' then 'fcostcenter' when 'warehouse' then 'fwarehouse' end;
    tbl    text := case p_field when 'debit' then 'fl_customermaster' when 'credit' then 'fl_customermaster' when 'product' then 'fl_productmaster'
                                when 'costCenter' then 'fl_costcentermaster' when 'warehouse' then 'fl_warehouse' end;
    chosen integer := case p_field when 'debit' then p_debit when 'credit' then p_credit when 'product' then p_product
                                   when 'costCenter' then p_cost_center when 'warehouse' then p_warehouse end;
begin
    if col is null then
        raise exception 'Unknown report filter %', p_field using errcode = '22023';
    end if;
    perform app.require_voucher_report(c, p_voucher_type);
    return query execute format($q$
        with recursive used as (
            select distinct d.%1$I as mid from public.fl_data d where d.company_id = $1 and d.fbid in (select x from unnest($2) x)),
        chain as (
            select m.fmasterid, m.fgrpid from public.%2$I m join used u on m.fmasterid = u.mid where m.company_id = $1
            union
            select g.fmasterid, g.fgrpid from public.%2$I g join chain t on g.fmasterid = t.fgrpid
            where g.company_id = $1 and t.fgrpid <> t.fmasterid and g.fmasterid <> 0)
        select m.fmasterid, btrim(coalesce(m.fname, ''))::text, coalesce(m.fisgrp, 0) = 1
        from public.%2$I m
        where m.company_id = $1 and m.fmasterid <> 0 and (m.fmasterid in (select fmasterid from chain) or m.fmasterid = $3)
        order by case when coalesce(m.fisgrp, 0) = 1 then 0 else 1 end, lower(m.fname), m.fmasterid
        $q$, col, tbl)
    using c, array(select app.report_voucher_line_ids(c, p_voucher_type, p_from, p_to, coalesce(p_all_dates, false), p_debit, p_credit, p_product,
                                                       p_cost_center, p_warehouse, coalesce(p_suspended_only, false), p_field)),
          coalesce(chosen, 0);
end
$$;

revoke all on function public.report_voucher_lines(uuid, integer, date, date, boolean, integer, integer, integer, integer, integer, boolean, text[]),
    public.report_voucher_filter_options(uuid, integer, text, date, date, boolean, integer, integer, integer, integer, integer, boolean) from public, anon;
grant execute on function public.report_voucher_lines(uuid, integer, date, date, boolean, integer, integer, integer, integer, integer, boolean, text[]),
    public.report_voucher_filter_options(uuid, integer, text, date, date, boolean, integer, integer, integer, integer, integer, boolean) to authenticated;
