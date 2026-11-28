-- report_voucher_lines keeps the voucher's footer amounts (fscreenperN / fscreenvalueN) even when 0: the report takes
-- a voucher's net from its footer whenever the voucher has one (VoucherReportBuilder), so a 0 must not read as "no
-- footer". Other zero amounts stay left out (a missing number is 0). Otherwise as 20261205000100.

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
                              where jsonb_typeof(e.value) = 'number' and ((e.value #>> '{}')::numeric <> 0 or e.key ~ '^fscreen(per|value)[0-9]+$')),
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

