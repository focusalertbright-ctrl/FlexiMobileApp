-- The home screen's trend chart: the profit (a loss below zero) month by month. Each month is the Profit & Loss report
-- of that month (report_profit_and_loss, stock valued from the inventory): every P&L account's credit less debit, less
-- the month's opening stock, plus its closing stock. A month's closing stock is the next one's opening, so the year's
-- months add up to the year's Profit & Loss. Company-scoped and SECURITY INVOKER like the other reports.

create or replace function public.report_monthly_profit(p_company_id uuid, p_from date, p_to date)
returns table (month date, amount double precision)
language plpgsql
stable
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return query
    select m.month_start::date,
           coalesce((select sum(pl.amount)
                     from public.report_profit_and_loss(p_company_id, greatest(m.month_start::date, p_from),
                                                        least((m.month_start + interval '1 month - 1 day')::date, p_to)) pl), 0)
    from generate_series(date_trunc('month', p_from), date_trunc('month', p_to), interval '1 month') m (month_start)
    order by 1;
end
$$;

revoke all on function public.report_monthly_profit(uuid, date, date) from public, anon;
grant execute on function public.report_monthly_profit(uuid, date, date) to authenticated;
