-- Sales Analysis (Reports > Sales): one row per product sold in the period, which the app ranks by value, by quantity,
-- by profit, by product group and as an ABC analysis, with a graph.
--
-- Sales are approved, not deleted lines (ffirstrowflag 0 / 1) of Sales Invoice (3000) and POS Sales (4101); Credit Note
-- (101, the sales return) lines are taken off. Estimation and Delivery Note are not sales (a delivery note is invoiced
-- later). Quantity is in the base unit (fqty × fconv); value is the line's taxable value (after discounts, before tax;
-- the gross less discount when the voucher has no taxable column) and amount its net total with tax; cost is the
-- stock value the line moved (fstockvalue), so profit is value less cost. A product / group narrows to it and below.
--
-- Rights: Sales Invoice and Credit Note lines with "Sales Report,view", POS lines with "POS Report,view" or "Pos,view";
-- neither: refused.

create or replace function public.report_sales_analysis(p_company_id uuid, p_from date, p_to date, p_product integer default 0)
returns table (fprodid integer, productname text, productcode text, unit text, groupid integer, groupname text,
               sold_qty double precision, sold_value double precision, sold_amount double precision,
               return_qty double precision, return_value double precision, return_amount double precision,
               cost double precision, bills bigint, customers bigint, first_sale date, last_sale date)
language plpgsql
stable
set search_path = ''
as $$
declare
    c        uuid := app.require_company(p_company_id);
    sales_ok boolean := app.has_right(c, 'Sales Report', 'view');
    pos_ok   boolean := app.has_right(c, 'POS Report', 'view') or app.has_right(c, 'Pos', 'view');
begin
    if not (sales_ok or pos_ok) then
        raise exception 'You don''t have rights to the Sales Analysis.' using errcode = '42501';
    end if;
    return query
    with lines as (
        select d.fprodid, d.fhid, d.fdebitacc, d.fdate, d.fvchindex = 101 as is_return,
               d.fqty * coalesce(nullif(d.fconv, 0), 1) as qty,
               case when coalesce(s.ftaxableval, 0) <> 0 then s.ftaxableval else d.fgross - coalesce(s.fdisval, 0) end as value,
               case when coalesce(s.fnettotalval, 0) <> 0 then s.fnettotalval
                    when coalesce(s.ftaxableval, 0) <> 0 then s.ftaxableval else d.fgross - coalesce(s.fdisval, 0) end as amount,
               abs(coalesce(d.fstockvalue, 0)) as cost
        from public.fl_data d
        left join public.fl_screendata s on s.company_id = d.company_id and s.fscreenid = d.fbid
        where d.company_id = c and d.ffirstrowflag in (0, 1) and d.fsuspendflg = 0 and d.fprodid > 0
          and d.fdate >= p_from and d.fdate <= p_to
          and ((sales_ok and d.fvchindex in (3000, 101)) or (pos_ok and d.fvchindex = 4101))
          and (coalesce(p_product, 0) <= 0 or d.fprodid in (select app.report_subtree(c, 'fl_productmaster', p_product)))
    ),
    g as (
        select l.fprodid,
               sum(case when not l.is_return then l.qty else 0 end) as sold_qty,
               sum(case when not l.is_return then l.value else 0 end) as sold_value,
               sum(case when not l.is_return then l.amount else 0 end) as sold_amount,
               sum(case when l.is_return then l.qty else 0 end) as return_qty,
               sum(case when l.is_return then l.value else 0 end) as return_value,
               sum(case when l.is_return then l.amount else 0 end) as return_amount,
               sum(case when l.is_return then -l.cost else l.cost end) as cost,
               count(distinct case when not l.is_return then l.fhid end) as bills,
               count(distinct case when not l.is_return then l.fdebitacc end) as customers,
               min(case when not l.is_return then l.fdate end) as first_sale,
               max(case when not l.is_return then l.fdate end) as last_sale
        from lines l
        group by l.fprodid
    )
    select g.fprodid, btrim(coalesce(pm.fname, ''))::text, btrim(coalesce(pm.fcode, ''))::text,
           coalesce((select btrim(um.fname) from public.fl_unitconversion uc
                     join public.fl_unitsmaster um on um.company_id = uc.company_id and um.fmasterid = uc.funit1
                     where uc.company_id = c and uc.fproductid = g.fprodid limit 1), '')::text,
           coalesce(pm.fgrpid, 0), btrim(coalesce(pg.fname, ''))::text,
           g.sold_qty::float8, g.sold_value::float8, g.sold_amount::float8, g.return_qty::float8, g.return_value::float8,
           g.return_amount::float8, g.cost::float8, g.bills, g.customers, g.first_sale, g.last_sale
    from g
    left join public.fl_productmaster pm on pm.company_id = c and pm.fmasterid = g.fprodid
    left join public.fl_productmaster pg on pg.company_id = c and pg.fmasterid = pm.fgrpid and pg.fmasterid <> pm.fmasterid
    order by g.sold_value - g.return_value desc, lower(pm.fname);
end
$$;

revoke all on function public.report_sales_analysis(uuid, date, date, integer) from public, anon;
grant execute on function public.report_sales_analysis(uuid, date, date, integer) to authenticated;
