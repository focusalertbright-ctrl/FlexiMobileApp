-- AI Reports (Reports > AI Reports): the figures the app's forecasting, health score, expense analysis, abnormal
-- transaction detection and customer insights are worked out from. The analysis itself (trend and seasonality,
-- scores, outliers, duplicates, churn risk) runs in the app (mobile/lib/features/reports/domain/ai_reports.dart);
-- these functions only read the company's own postings. Company-scoped and SECURITY INVOKER like the other reports
-- (20261018000400_reports.sql).
--
-- Account types (fl_accountype): 4 Bank, 5 Cash, 6 Petty Cash, 7 Customer, 8 Supplier, 9 Customer/Supplier, 13 Income,
-- 14 Expense, 15 Income/Expense, 16 Purchase, 17 Sales, 18 Trading Expenses. Postings are flview_postings (approved
-- vouchers that update the accounts), so returns and credit notes are already netted off.

-- ---------------------------------------------------------------- Day by day

-- Each day of the period with any posting: sales (Sales accounts, credit less debit), purchases, expenses (as
-- report_monthly_expenses), other income, money received and paid through Cash / Bank / Petty Cash accounts, and the
-- number of sales bills (Sales Invoice and POS).
create or replace function public.report_ai_daily(p_company_id uuid, p_from date, p_to date)
returns table (fdate date, sales double precision, purchases double precision, expenses double precision,
               income double precision, receipts double precision, payments double precision, bills bigint)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return query
    select p.fdate,
           sum(case when m.faccountype = 17 then p.fcredit - p.fdebit else 0 end)::float8,
           sum(case when m.faccountype = 16 then p.fdebit - p.fcredit else 0 end)::float8,
           sum(case when m.faccountype in (14, 15, 18) then p.fdebit - p.fcredit else 0 end)::float8,
           sum(case when m.faccountype = 13 then p.fcredit - p.fdebit else 0 end)::float8,
           sum(case when m.faccountype in (4, 5, 6) then p.fdebit else 0 end)::float8,
           sum(case when m.faccountype in (4, 5, 6) then p.fcredit else 0 end)::float8,
           count(distinct case when p.fvchindex in (3000, 4101) then p.fhid end)
    from public.flview_postings p
    join public.fl_customermaster m on m.company_id = p.company_id and m.fmasterid = p.faccid
    where p.company_id = c and p.fdate between p_from and p_to
    group by p.fdate
    order by p.fdate;
end
$$;

-- ---------------------------------------------------------------- Balances

-- The balances on a date: receivables (customers' debit balances), payables (suppliers' credit balances), cash
-- (Cash and Petty Cash) and bank, and how many customers owe money.
create or replace function public.report_ai_balances(p_company_id uuid, p_as_on date)
returns table (receivables double precision, payables double precision, cash double precision, bank double precision,
               debtors bigint, creditors bigint)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return query
    with b as (
        select p.faccid, sum(p.fdebit - p.fcredit) as bal
        from public.flview_postings p
        where p.company_id = c and p.fdate <= p_as_on
        group by p.faccid
    )
    select coalesce(sum(case when m.faccountype in (7, 9) and b.bal > 0 then b.bal else 0 end), 0)::float8,
           coalesce(sum(case when m.faccountype in (8, 9) and b.bal < 0 then -b.bal else 0 end), 0)::float8,
           coalesce(sum(case when m.faccountype in (5, 6) then b.bal else 0 end), 0)::float8,
           coalesce(sum(case when m.faccountype = 4 then b.bal else 0 end), 0)::float8,
           count(case when m.faccountype in (7, 9) and b.bal > 0.5 then 1 end),
           count(case when m.faccountype in (8, 9) and b.bal < -0.5 then 1 end)
    from b
    join public.fl_customermaster m on m.company_id = c and m.fmasterid = b.faccid;
end
$$;

-- ---------------------------------------------------------------- Expenses

-- Each expense account's (Expense, Income/Expense, Trading Expenses) amount and number of entries month by month.
create or replace function public.report_ai_expenses(p_company_id uuid, p_from date, p_to date)
returns table (faccid integer, accountname text, groupname text, month date, amount double precision, entries bigint)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return query
    select p.faccid, btrim(coalesce(m.fname, ''))::text, btrim(coalesce(g.fname, ''))::text, date_trunc('month', p.fdate)::date,
           sum(p.fdebit - p.fcredit)::float8, count(distinct p.fhid)
    from public.flview_postings p
    join public.fl_customermaster m on m.company_id = p.company_id and m.fmasterid = p.faccid
    left join public.fl_customermaster g on g.company_id = m.company_id and g.fmasterid = m.fgrpid and g.fmasterid <> m.fmasterid
    where p.company_id = c and p.fdate between p_from and p_to and m.faccountype in (14, 15, 18)
    group by p.faccid, m.fname, g.fname, date_trunc('month', p.fdate)
    order by 4, 1;
end
$$;

-- ---------------------------------------------------------------- Vouchers

-- Every voucher of the period that posted to the accounts, with what abnormal transaction detection looks at: its
-- amount (the debit side), the cash moved, sales lines sold below their stock cost, when it was saved and last edited
-- and by whom; then the vouchers deleted in the period (deleted true, edited = when it was deleted).
create or replace function public.report_ai_vouchers(p_company_id uuid, p_from date, p_to date)
returns table (fhid integer, fvchindex integer, vouchername text, fvoucherno text, fdate date, party_id integer, party text,
               amount double precision, cash double precision, below_cost_lines bigint, below_cost double precision,
               created timestamp, edited timestamp, created_by text, deleted boolean)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return query
    with v as (
        select p.fhid, p.fvchindex, min(p.fvoucherno)::text as vno, min(p.fdate) as fdate, sum(p.fdebit) as amount,
               sum(case when m.faccountype in (5, 6) then greatest(p.fdebit, p.fcredit) else 0 end) as cash
        from public.flview_postings p
        left join public.fl_customermaster m on m.company_id = p.company_id and m.fmasterid = p.faccid
        where p.company_id = c and p.fdate between p_from and p_to
        group by p.fhid, p.fvchindex
    ),
    lines as (
        select d.fhid,
               case when coalesce(s.ftaxableval, 0) <> 0 then s.ftaxableval else d.fgross - coalesce(s.fdisval, 0) end as value,
               abs(coalesce(d.fstockvalue, 0)) as cost
        from public.fl_data d
        left join public.fl_screendata s on s.company_id = d.company_id and s.fscreenid = d.fbid
        where d.company_id = c and d.fvchindex in (3000, 4101) and d.ffirstrowflag in (0, 1) and d.fsuspendflg = 0
          and d.fprodid > 0 and d.fdate between p_from and p_to
    ),
    loss as (
        select l.fhid, count(*) as n, sum(l.cost - l.value) as amount
        from lines l
        where l.cost > 0 and l.value < l.cost - 0.01
        group by l.fhid
    ),
    hd as (
        select h.hid, h.vind, h.vno::text as vno, h.finvoicetot, h.creationtime as deleted_at, coalesce(u.fname, '')::text as who,
               (select dd.fdate from public.fl_datadelete dd
                where dd.company_id = c and dd.fhid = h.hid and dd.fvchindex = h.vind order by dd.ffirstrowflag limit 1) as fdate,
               (select case when vd.party_is_debit then dd.fdebitacc else dd.fcreditacc end from public.fl_datadelete dd
                left join app.voucher_definitions vd on vd.vindex = dd.fvchindex
                where dd.company_id = c and dd.fhid = h.hid and dd.fvchindex = h.vind and dd.ffirstrowflag = 0 limit 1) as party_id
        from public.fl_headerdelete h
        left join public.fl_user u on u.company_id = h.company_id and u.fmasterid = h.fuserid
        where h.company_id = c and h.creationdate between p_from and p_to
    )
    select v.fhid, v.fvchindex, coalesce(vt.fvouchername, '')::text, v.vno, v.fdate, vl.party_id, coalesce(vl.party, '')::text,
           v.amount::float8, v.cash::float8, coalesce(ls.n, 0), coalesce(ls.amount, 0)::float8,
           h.creationtime, h.lastedittime, coalesce(vl.created_by, '')::text, false
    from v
    left join public.fl_header h on h.company_id = c and h.hid = v.fhid
    left join public.flview_voucherlist vl on vl.company_id = c and vl.hid = v.fhid
    left join public.fl_vouchertypes vt on vt.company_id = c and vt.fvouchertype = v.fvchindex
    left join loss ls on ls.fhid = v.fhid
    union all
    select hd.hid, hd.vind, coalesce(vt.fvouchername, '')::text, hd.vno, coalesce(hd.fdate, hd.deleted_at::date), hd.party_id,
           btrim(coalesce(pm.fname, ''))::text, coalesce(hd.finvoicetot, 0)::float8, 0::float8, 0::bigint, 0::float8,
           null::timestamp, hd.deleted_at, hd.who, true
    from hd
    left join public.fl_vouchertypes vt on vt.company_id = c and vt.fvouchertype = hd.vind
    left join public.fl_customermaster pm on pm.company_id = c and pm.fmasterid = hd.party_id
    order by 5, 2, 1;
end
$$;

-- ---------------------------------------------------------------- Customers

-- Each customer (Customer and Customer/Supplier accounts) with sales in the period or money owed on its last day:
-- the sales bills (Sales Invoice, POS), their amount with tax, returns (Credit Note), the first and last bill in the
-- period, the last bill ever before its end, the last payment (any credit to the customer but a return), and the
-- balance on the last day.
create or replace function public.report_ai_customers(p_company_id uuid, p_from date, p_to date)
returns table (faccid integer, customer text, mobile text, bills bigint, sales double precision, returns double precision,
               first_bill date, last_bill date, last_bill_ever date, last_paid date, balance double precision)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return query
    with s as (
        select p.faccid, p.fhid, p.fdate, p.fvchindex, p.fdebit, p.fcredit
        from public.flview_postings p
        join public.fl_customermaster m on m.company_id = p.company_id and m.fmasterid = p.faccid
        where p.company_id = c and p.fdate <= p_to and m.faccountype in (7, 9) and coalesce(m.fisgrp, 0) = 0
    ),
    g as (
        select s.faccid,
               count(distinct case when s.fvchindex in (3000, 4101) and s.fdate >= p_from and s.fdebit > 0 then s.fhid end) as bills,
               sum(case when s.fvchindex in (3000, 4101) and s.fdate >= p_from then s.fdebit - s.fcredit else 0 end) as sales,
               sum(case when s.fvchindex = 101 and s.fdate >= p_from then s.fcredit - s.fdebit else 0 end) as returns,
               min(case when s.fvchindex in (3000, 4101) and s.fdate >= p_from and s.fdebit > 0 then s.fdate end) as first_bill,
               max(case when s.fvchindex in (3000, 4101) and s.fdate >= p_from and s.fdebit > 0 then s.fdate end) as last_bill,
               max(case when s.fvchindex in (3000, 4101) and s.fdebit > 0 then s.fdate end) as last_bill_ever,
               max(case when s.fvchindex not in (3000, 4101, 101) and s.fcredit > 0 then s.fdate end) as last_paid,
               sum(s.fdebit - s.fcredit) as balance
        from s
        group by s.faccid
    )
    select g.faccid, btrim(coalesce(m.fname, ''))::text, btrim(coalesce(m.fmobile, ''))::text, g.bills, g.sales::float8,
           g.returns::float8, g.first_bill, g.last_bill, g.last_bill_ever, g.last_paid, g.balance::float8
    from g
    join public.fl_customermaster m on m.company_id = c and m.fmasterid = g.faccid
    where g.bills > 0 or g.balance > 0.5 or g.last_bill_ever is not null
    order by g.sales desc, lower(m.fname);
end
$$;

revoke all on function public.report_ai_daily(uuid, date, date), public.report_ai_balances(uuid, date),
    public.report_ai_expenses(uuid, date, date), public.report_ai_vouchers(uuid, date, date),
    public.report_ai_customers(uuid, date, date) from public, anon;
grant execute on function public.report_ai_daily(uuid, date, date), public.report_ai_balances(uuid, date),
    public.report_ai_expenses(uuid, date, date), public.report_ai_vouchers(uuid, date, date),
    public.report_ai_customers(uuid, date, date) to authenticated;
