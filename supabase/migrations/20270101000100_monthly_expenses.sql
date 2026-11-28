-- The home screen's trend chart: the company's expenses month by month, beside its sales and purchases. An expense is
-- what is posted (flview_postings: approved vouchers that update the accounts) to an Expense (14), Income/Expense (15)
-- or Trading Expenses (18) account, debit less credit: Petty Cash, payments and journals to those accounts alike.
-- Purchases post to Purchase accounts (16) and stay out, so nothing is counted twice. Company-scoped and SECURITY
-- INVOKER like the other reports (20261018000400_reports.sql).

create or replace function public.report_monthly_expenses(p_company_id uuid, p_from date, p_to date)
returns table (month date, amount double precision)
language plpgsql
stable
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return query
    select date_trunc('month', p.fdate)::date, sum(p.fdebit - p.fcredit)
    from public.flview_postings p
    join public.fl_customermaster m on m.company_id = p.company_id and m.fmasterid = p.faccid
    where p.company_id = p_company_id and p.fdate between p_from and p_to and m.faccountype in (14, 15, 18)
    group by 1
    order by 1;
end
$$;

revoke all on function public.report_monthly_expenses(uuid, date, date) from public, anon;
grant execute on function public.report_monthly_expenses(uuid, date, date) to authenticated;
