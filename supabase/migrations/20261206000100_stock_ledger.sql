-- Report › Stock Ledger Report (frm_stockledger_report fstocktype 1; the web's StockReports: stock-ledger.sql) for the
-- app. For a product or product group (0: all) and a warehouse or group (0: all), each product on each warehouse:
-- its heading (name and code), the opening balance before the period (quantity and the value then), every stock
-- movement in the period with the received / issued quantity and value, the running balance quantity and value and the
-- average rate, and a sub total of the period's movements.
--
-- As the desktop: approved lines that update stock (fsuspendflg 0, ffirstrowflag 0 / 1, finvupdate 1), numbered per
-- product and warehouse by date, voucher type and natural voucher number; the balance value runs on while the balance
-- quantity is above 0 and starts again from 0 after the stock runs out; the average rate is, for the weighted average
-- (valuation 1), the received rate while out of stock, else the balance value / quantity, or the issue rate; for FIFO /
-- LIFO kinds (2-4) the issue rate, or the previous line's. Rights: "Stock Ledger Report,view".
--
-- report_stock_summary_for: Stock Summary with the same rights check ("Stock Summary Report,view") and a product /
-- warehouse or group by id.

create or replace function public.report_stock_ledger(p_company_id uuid, p_from date, p_to date, p_product integer default 0, p_warehouse integer default 0)
returns table (date text, voucher text, voucherno text, qtyreceived double precision, qtyrecvalue double precision, qtyissue double precision,
               qtyissuevalue double precision, balance double precision, balvalue double precision, fprodid integer, warehouse text,
               fwarehouse integer, "row" bigint, avg_rate double precision, fvchindex integer, fhid integer, serialnos text)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not app.has_right(c, 'Stock Ledger Report', 'view') then
        raise exception 'You don''t have rights to the Stock Ledger Report.' using errcode = '42501';
    end if;
    return query
    with recursive leger as (
        select d.fdate, d.fvoucherno, d.fvchindex, d.fhid, d.fbid, d.fprodid, d.fwarehouse, coalesce(d.fserialnoid, 0) as fserialnoid,
               row_number() over (partition by d.fprodid, d.fwarehouse
                                  order by d.fdate, d.fvchindex,
                                           case when d.fvoucherno ~ '[0-9]' then substring(d.fvoucherno from '^[^0-9]*') else d.fvoucherno end,
                                           lpad(case when d.fvoucherno ~ '[0-9]' then substring(d.fvoucherno from '[0-9].*$') else right(d.fvoucherno, 1) end, 50, '0'),
                                           d.fbid) as rn,
               (case when d.fpostqty < 0 then d.fpostqty else 0 end)::float8 as qtyissue,
               (case when d.fpostqty > 0 then d.fpostqty else 0 end)::float8 as qtyrec,
               (case when d.fpostqty < 0 then coalesce(d.fstockvalue, 0) else 0 end)::float8 as qtyissuevalue,
               (case when d.fpostqty > 0 then coalesce(d.fstockvalue, 0) else 0 end)::float8 as qtyrecvalue,
               vm.fmasterid as valuation
        from public.fl_data d
        left join public.fl_productmaster pm on pm.company_id = d.company_id and pm.fmasterid = d.fprodid
        left join public.fl_productvaluationmethod vm on vm.company_id = d.company_id and vm.fmasterid = pm.fvaluationmethod
        where d.company_id = c and d.fsuspendflg = 0 and d.ffirstrowflag in (0, 1) and d.finvupdate = 1
          and (coalesce(p_product, 0) <= 0 or d.fprodid in (select app.report_subtree(c, 'fl_productmaster', p_product)))
          and (coalesce(p_warehouse, 0) <= 0 or d.fwarehouse in (select app.report_subtree(c, 'fl_warehouse', p_warehouse)))
    ),
    bal as (
        select l.*, sum(l.qtyrec + l.qtyissue) over (partition by l.fprodid, l.fwarehouse order by l.rn rows unbounded preceding) as balance
        from leger l
    ),
    -- The balance value runs on while the balance is above 0; out of stock it is 0, and the next line starts from there.
    bv as (
        select b.*, (case when b.balance > 0 then b.qtyrecvalue - b.qtyissuevalue else 0 end)::float8 as balvalue
        from bal b where b.rn = 1
        union all
        select b.*, (case when b.balance > 0 then v.balvalue + b.qtyrecvalue - b.qtyissuevalue else 0 end)::float8
        from bal b join bv v on v.fprodid = b.fprodid and v.fwarehouse = b.fwarehouse and b.rn = v.rn + 1
    ),
    cte2 as (
        select v.*,
               case when v.valuation = 1 then
                        case when v.qtyrec > 0 and v.balance <= 0 then v.qtyrecvalue / v.qtyrec
                             when v.qtyrec > 0 and v.balance > 0 then coalesce(v.balvalue / nullif(v.balance, 0), 0)
                             when v.qtyissue < 0 then coalesce(v.qtyissuevalue / nullif(v.qtyissue, 0), 0)
                             else 0 end
                    when v.valuation in (2, 3, 4) then
                        case when v.qtyissue < 0 then v.qtyissuevalue / v.qtyissue
                             else coalesce(lag(v.qtyissuevalue / nullif(v.qtyissue, 0)) over (partition by v.fprodid, v.fwarehouse order by v.rn), 0) end
               end as avg_rate
        from bv v
    ),
    shown as (
        select * from cte2 where cte2.fdate >= p_from and cte2.fdate <= p_to
    )
    select x.date, x.voucher, x.voucherno, x.qtyreceived, x.qtyrecvalue, x.qtyissue, x.qtyissuevalue, x.balance, x.balvalue, x.fprodid,
           x.warehouse, x.fwarehouse, x.row, x.avg_rate, x.fvchindex, x.fhid, x.serialnos
    from (
        select to_char(s.fdate, 'DD/MM/YYYY') as date, coalesce(vt.fvouchername, '')::text as voucher, coalesce(s.fvoucherno, '')::text as voucherno,
               s.qtyrec as qtyreceived, s.qtyrecvalue, s.qtyissue, s.qtyissuevalue, s.balance, s.balvalue, s.fprodid,
               coalesce(w.fname, '')::text as warehouse, s.fwarehouse, s.rn as row, abs(s.avg_rate) as avg_rate, s.fvchindex, s.fhid,
               coalesce((select string_agg(t.fserialno::text, ',') from public.fl_snotracking t where t.company_id = c and t.fserialid = s.fserialnoid
                         and s.fserialnoid <> 0), '') as serialnos
        from shown s
        left join public.fl_vouchertypes vt on vt.company_id = c and vt.fvouchertype = s.fvchindex
        left join public.fl_warehouse w on w.company_id = c and w.fmasterid = s.fwarehouse
        union all
        -- The product's heading, when it moved in the period.
        select '', coalesce(pm.fname, '')::text, coalesce(pm.fcode, '')::text, 0, 0, 0, 0, 0, 0, g.fprodid, coalesce(w.fname, '')::text, g.fwarehouse,
               -3, 0, 0, 0, ''
        from (select distinct s.fprodid, s.fwarehouse from shown s) g
        left join public.fl_productmaster pm on pm.company_id = c and pm.fmasterid = g.fprodid
        left join public.fl_warehouse w on w.company_id = c and w.fmasterid = g.fwarehouse
        union all
        -- The opening balance: what moved before the period, and the balance value at its last line.
        select '', 'Opening Balance', '', 0, 0, 0, 0, sum(o.qtyrec + o.qtyissue),
               (select ct.balvalue from cte2 ct where ct.fprodid = o.fprodid and ct.fwarehouse = o.fwarehouse and ct.rn = max(o.rn)),
               o.fprodid, '', o.fwarehouse, 0, 0, 0, 0, ''
        from cte2 o where o.fdate < p_from group by o.fprodid, o.fwarehouse
        union all
        select 'Sub Total', '', '', sum(s.qtyrec), sum(s.qtyrecvalue), sum(s.qtyissue), sum(s.qtyissuevalue), 0, 0, s.fprodid, '', s.fwarehouse,
               max(s.rn) + 1, 0, 0, 0, ''
        from shown s group by s.fprodid, s.fwarehouse
    ) x
    order by x.fprodid, x.fwarehouse, x.row;
end
$$;

revoke all on function public.report_stock_ledger(uuid, date, date, integer, integer) from public, anon;
grant execute on function public.report_stock_ledger(uuid, date, date, integer, integer) to authenticated;

-- Stock Summary by a product / warehouse or group (0: all), with its rights: report_stock_summary for the members.
create or replace function public.report_stock_summary_for(p_company_id uuid, p_from date, p_to date, p_product integer default 0,
                                                           p_warehouse integer default 0)
returns table (sno bigint, fprodid integer, fwarehouse integer, warehousename text, productname text, productcode text, unit text,
               groupname text, opening_qty double precision, opening_value double precision, received_qty double precision,
               received_value double precision, issued_qty double precision, issued_value double precision, balance_qty double precision,
               balance_value double precision, avg_rate double precision, serialnos text)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not app.has_right(c, 'Stock Summary Report', 'view') then
        raise exception 'You don''t have rights to the Stock Summary Report.' using errcode = '42501';
    end if;
    return query select * from public.report_stock_summary(c, p_from, p_to,
        case when coalesce(p_product, 0) > 0 then array(select app.report_subtree(c, 'fl_productmaster', p_product)) end,
        case when coalesce(p_warehouse, 0) > 0 then array(select app.report_subtree(c, 'fl_warehouse', p_warehouse)) end);
end
$$;

revoke all on function public.report_stock_summary_for(uuid, date, date, integer, integer) from public, anon;
grant execute on function public.report_stock_summary_for(uuid, date, date, integer, integer) to authenticated;
