-- Report functions (Supabase RPC), company-scoped.
--
-- Each takes p_company_id first: the Flutter app passes the company it locked at sign-in, and app.require_company()
-- refuses any company that is not the caller's active one. They are SECURITY INVOKER, so the tables' RLS applies as
-- well, and every table is filtered and joined on company_id.
--
-- Posting rule (verified on Manishee00001: every posted voucher's rows sum to 0): an fl_data row posts fdebitamount to
-- fdebitacc and fcreditamount to fcreditacc, each signed credit − debit (a debit is stored negative). Only approved
-- vouchers (fsuspendflg 0) that update the accounts (ffinupdate 1) post.
--
-- Sources: Voucher reports = Manishee.Services/Reports/VoucherReportService (docs/migration/reports.md, corrected totals);
-- Stock Summary = Manishee.Data/Reports/stock-summary.sql; Bill Outstanding = AgeingReportRepository.BillsAsync.
-- Day Book, Ledger, Trial Balance, Profit & Loss and Balance Sheet are new (the web has none): they follow the posting
-- rule above and the account tree's primary groups (root fgtype: 1 assets, 2 liabilities, 3 control; others P&L).

-- ---------------------------------------------------------------- helpers

-- Natural voucher-number order (the desktop's): the letters before the first digit, then the rest padded to 50.
create or replace function app.vno_sort_key(p_vno text)
returns text
language sql
immutable
parallel safe
as $$
    select coalesce(substring(p_vno from '^[^0-9]*'), '') || lpad(coalesce(substring(p_vno from '[0-9].*$'), ''), 50, '0')
$$;

-- One row per account movement.
create view public.flview_postings with (security_invoker = true) as
select d.company_id, d.fhid, d.fbid, d.fvchindex, d.fvoucherno, d.fdate, d.ffinid, d.fcostcenter, p.faccid, p.famount,
       greatest(-p.famount, 0) as fdebit, greatest(p.famount, 0) as fcredit
from public.fl_data d
cross join lateral (values (d.fdebitacc, d.fdebitamount), (d.fcreditacc, d.fcreditamount)) p (faccid, famount)
where d.fsuspendflg = 0 and d.ffinupdate = 1 and p.faccid is not null and coalesce(p.famount, 0) <> 0;

-- Every account with its primary group (the top of its tree) and that group's type.
create view public.flview_accountroots with (security_invoker = true) as
with recursive tree as (
    select company_id, fmasterid, fmasterid as root_id
    from public.fl_customermaster where fgrpid = -1 and fmasterid <> 0
    union all
    select m.company_id, m.fmasterid, t.root_id
    from public.fl_customermaster m join tree t on t.company_id = m.company_id and m.fgrpid = t.fmasterid
    where m.fmasterid <> m.fgrpid
) cycle company_id, fmasterid set is_cycle using path
select t.company_id, t.fmasterid as faccid, a.fname as accountname, a.fcode, a.fgrpid, g.fname as groupname, a.fisgrp,
       t.root_id, r.fname as rootname, r.fgtype as root_gtype,
       case when r.fgtype in (1, 2, 3) then 'BS' else 'PL' end as statement
from tree t
join public.fl_customermaster a on a.company_id = t.company_id and a.fmasterid = t.fmasterid
join public.fl_customermaster r on r.company_id = t.company_id and r.fmasterid = t.root_id
left join public.fl_customermaster g on g.company_id = t.company_id and g.fmasterid = a.fgrpid
where not t.is_cycle;

-- An account and, for a group, every account under it (LoadChainGroupForReport).
create or replace function app.account_chain(p_company_id uuid, p_account integer)
returns table (faccid integer)
language sql
stable
as $$
    with recursive c as (
        select fmasterid from public.fl_customermaster where company_id = p_company_id and fmasterid = p_account
        union
        select m.fmasterid from public.fl_customermaster m join c on m.fgrpid = c.fmasterid
        where m.company_id = p_company_id and m.fmasterid <> 0
    )
    select fmasterid from c
$$;

-- ---------------------------------------------------------------- Day Book

create or replace function public.report_day_book(p_company_id uuid, p_from date, p_to date, p_voucher_type integer default null)
returns table (fdate date, fvchindex integer, vouchername text, fvoucherno text, fhid integer,
               faccid integer, accountname text, debit double precision, credit double precision)
language plpgsql
stable
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return query
    select p.fdate, p.fvchindex, vt.fvouchername::text, p.fvoucherno::text, p.fhid, p.faccid, a.fname::text,
           sum(p.fdebit), sum(p.fcredit)
    from public.flview_postings p
    left join public.fl_customermaster a on a.company_id = p.company_id and a.fmasterid = p.faccid
    left join public.fl_vouchertypes vt on vt.company_id = p.company_id and vt.fvouchertype = p.fvchindex
    where p.company_id = p_company_id and p.fdate between p_from and p_to
      and (p_voucher_type is null or p.fvchindex = p_voucher_type)
    group by p.fdate, p.fvchindex, vt.fvouchername, p.fvoucherno, p.fhid, p.faccid, a.fname
    order by p.fdate, p.fvchindex, app.vno_sort_key(p.fvoucherno), p.fhid, sum(p.fdebit) desc, a.fname;
end
$$;

-- ---------------------------------------------------------------- Ledger

-- An account's (or a group's) movements with the opening balance first and a running balance (positive = Dr).
create or replace function public.report_ledger(p_company_id uuid, p_account integer, p_from date, p_to date)
returns table (fdate date, fvchindex integer, vouchername text, fvoucherno text, fhid integer, faccid integer, accountname text,
               particulars text, debit double precision, credit double precision, balance double precision)
language plpgsql
stable
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return query
    with accs as (select c.faccid from app.account_chain(p_company_id, p_account) c),
    opening as (
        select coalesce(sum(p.fdebit - p.fcredit), 0) as amount
        from public.flview_postings p
        where p.company_id = p_company_id and p.fdate < p_from and p.faccid in (select a.faccid from accs a)
    ),
    moves as (
        select p.fdate, p.fvchindex, p.fvoucherno, p.fhid, p.faccid, sum(p.fdebit) as debit, sum(p.fcredit) as credit
        from public.flview_postings p
        where p.company_id = p_company_id and p.fdate between p_from and p_to and p.faccid in (select a.faccid from accs a)
        group by p.fdate, p.fvchindex, p.fvoucherno, p.fhid, p.faccid
    ),
    rows_ as (
        select p_from as fdate, null::integer as fvchindex, null::text as vouchername, null::text as fvoucherno, null::integer as fhid,
               p_account as faccid, 'Opening Balance'::text as particulars,
               greatest(o.amount, 0) as debit, greatest(-o.amount, 0) as credit, 0 as sort1, ''::text as sort2
        from opening o
        union all
        select m.fdate, m.fvchindex, vt.fvouchername::text, m.fvoucherno::text, m.fhid, m.faccid,
               -- The other accounts of the voucher.
               (select string_agg(distinct oa.fname, ', ')
                from public.flview_postings op
                join public.fl_customermaster oa on oa.company_id = op.company_id and oa.fmasterid = op.faccid
                where op.company_id = p_company_id and op.fhid = m.fhid and op.faccid not in (select a.faccid from accs a)),
               m.debit, m.credit, 1, app.vno_sort_key(m.fvoucherno)
        from moves m
        left join public.fl_vouchertypes vt on vt.company_id = p_company_id and vt.fvouchertype = m.fvchindex
    )
    select r.fdate, r.fvchindex, r.vouchername, r.fvoucherno, r.fhid, r.faccid, a.fname::text, r.particulars, r.debit, r.credit,
           sum(r.debit - r.credit) over (order by r.sort1, r.fdate, r.fvchindex, r.sort2, r.fhid, r.faccid rows unbounded preceding)
    from rows_ r
    left join public.fl_customermaster a on a.company_id = p_company_id and a.fmasterid = r.faccid
    order by r.sort1, r.fdate, r.fvchindex, r.sort2, r.fhid, r.faccid;
end
$$;

-- ---------------------------------------------------------------- Trial Balance

create or replace function public.report_trial_balance(p_company_id uuid, p_from date, p_to date)
returns table (faccid integer, fcode text, accountname text, fgrpid integer, groupname text, rootname text, root_gtype integer,
               statement text, opening double precision, debit double precision, credit double precision, closing double precision)
language plpgsql
stable
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return query
    with m as (
        select p.faccid,
               sum(case when p.fdate < p_from then p.fdebit - p.fcredit else 0 end) as opening,
               sum(case when p.fdate >= p_from then p.fdebit else 0 end) as debit,
               sum(case when p.fdate >= p_from then p.fcredit else 0 end) as credit
        from public.flview_postings p
        where p.company_id = p_company_id and p.fdate <= p_to
        group by p.faccid
    )
    select m.faccid, r.fcode::text, r.accountname::text, r.fgrpid, r.groupname::text, r.rootname::text, r.root_gtype, r.statement,
           m.opening, m.debit, m.credit, m.opening + m.debit - m.credit
    from m
    left join public.flview_accountroots r on r.company_id = p_company_id and r.faccid = m.faccid
    where round((abs(m.opening) + m.debit + m.credit)::numeric, 2) <> 0
    order by r.root_id, r.groupname, r.accountname;
end
$$;

-- ---------------------------------------------------------------- Stock Summary (stock-summary.sql)

create or replace function public.report_stock_summary(p_company_id uuid, p_from date, p_to date,
                                                       p_products integer[] default null, p_warehouses integer[] default null)
returns table (sno bigint, fprodid integer, fwarehouse integer, warehousename text, productname text, productcode text, unit text,
               groupname text, opening_qty double precision, opening_value double precision, received_qty double precision,
               received_value double precision, issued_qty double precision, issued_value double precision, balance_qty double precision,
               balance_value double precision, avg_rate double precision, serialnos text)
language plpgsql
stable
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return query
    with lines as (
        select d.fprodid, d.fwarehouse, d.fdate, d.fpostqty, coalesce(d.fstockvalue, 0) as fstockvalue
        from public.fl_data d
        where d.company_id = p_company_id and d.fsuspendflg = 0 and d.ffirstrowflag in (0, 1) and d.finvupdate = 1 and d.fdate <= p_to
          and (p_products is null or d.fprodid = any (p_products)) and (p_warehouses is null or d.fwarehouse = any (p_warehouses))
    ),
    leger as (
        select l.fprodid, l.fwarehouse,
               sum(case when l.fdate < p_from then l.fpostqty else 0 end) as opening_qty,
               sum(case when l.fdate < p_from then (case when l.fpostqty > 0 then l.fstockvalue else 0 end)
                                                   - (case when l.fpostqty < 0 then l.fstockvalue else 0 end) else 0 end) as opening_value,
               sum(case when l.fdate >= p_from and l.fpostqty > 0 then l.fpostqty else 0 end) as qtyrec,
               sum(case when l.fdate >= p_from and l.fpostqty > 0 then l.fstockvalue else 0 end) as qtyrecvalue,
               sum(case when l.fdate >= p_from and l.fpostqty < 0 then l.fpostqty else 0 end) as qtyissue,
               sum(case when l.fdate >= p_from and l.fpostqty < 0 then l.fstockvalue else 0 end) as qtyissuevalue
        from lines l
        group by l.fprodid, l.fwarehouse
    )
    select row_number() over (order by g.fprodid, g.fwarehouse), g.fprodid, g.fwarehouse, w.fname::text, pm.fname::text, pm.fcode::text,
           um.fname::text, pg.fname::text,
           g.opening_qty, g.opening_value, g.qtyrec, g.qtyrecvalue, g.qtyissue, g.qtyissuevalue,
           g.opening_qty + g.qtyrec + g.qtyissue,
           case when g.opening_qty + g.qtyrec + g.qtyissue > 0 and g.opening_value + g.qtyrecvalue - g.qtyissuevalue > 0
                then g.opening_value + g.qtyrecvalue - g.qtyissuevalue else 0 end,
           case when g.opening_qty + g.qtyrec + g.qtyissue > 0 and g.opening_value + g.qtyrecvalue - g.qtyissuevalue > 0
                then (g.opening_value + g.qtyrecvalue - g.qtyissuevalue) / (g.opening_qty + g.qtyrec + g.qtyissue) else 0 end,
           -- Serial numbers in stock on p_to: received by then and not issued (fstype 1) by then.
           coalesce((select string_agg(s.fserialno::text, ',' order by s.fserialno)
                     from public.fl_snotracking s
                     join public.fl_data sd on sd.company_id = s.company_id and sd.fserialnoid = s.fserialid
                     where s.company_id = p_company_id and s.fproductid = g.fprodid and s.fwarid = g.fwarehouse and sd.fdate <= p_to
                       and s.fserialno not in (select s2.fserialno from public.fl_snotracking s2
                                               join public.fl_data d2 on d2.company_id = s2.company_id and d2.fserialnoid = s2.fserialid
                                               where s2.company_id = p_company_id and s2.fstype = 1 and d2.fdate <= p_to)), '')
    from leger g
    left join public.fl_warehouse w on w.company_id = p_company_id and w.fmasterid = g.fwarehouse
    left join public.fl_productmaster pm on pm.company_id = p_company_id and pm.fmasterid = g.fprodid
    left join public.fl_productmaster pg on pg.company_id = p_company_id and pg.fmasterid = pm.fgrpid
    left join public.fl_unitconversion uc on uc.company_id = p_company_id and uc.fproductid = g.fprodid
    left join public.fl_unitsmaster um on um.company_id = p_company_id and um.fmasterid = uc.funit1
    order by g.fprodid, g.fwarehouse;
end
$$;

-- ---------------------------------------------------------------- Profit & Loss / Balance Sheet

-- Period movement of every P&L account (amount = credit − debit: income positive, expense negative), plus the stock
-- valued by Stock Summary (opening stock an expense, closing stock an income) unless the books carry stock themselves.
create or replace function public.report_profit_and_loss(p_company_id uuid, p_from date, p_to date, p_stock_from_inventory boolean default true)
returns table (section text, faccid integer, accountname text, amount double precision)
language plpgsql
stable
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return query
    select r.rootname::text, p.faccid, r.accountname::text, sum(p.fcredit - p.fdebit)
    from public.flview_postings p
    join public.flview_accountroots r on r.company_id = p.company_id and r.faccid = p.faccid
    where p.company_id = p_company_id and p.fdate between p_from and p_to and r.statement = 'PL'
    group by r.root_id, r.rootname, p.faccid, r.accountname
    having round(sum(p.fcredit - p.fdebit)::numeric, 2) <> 0
    union all
    select 'Opening Stock', null, 'Opening Stock (inventory)', -coalesce(sum(s.opening_value), 0)
    from public.report_stock_summary(p_company_id, p_from, p_to) s where p_stock_from_inventory
    union all
    select 'Closing Stock', null, 'Closing Stock (inventory)', coalesce(sum(s.balance_value), 0)
    from public.report_stock_summary(p_company_id, p_from, p_to) s where p_stock_from_inventory;
end
$$;

-- Balances on p_as_on (assets positive on the Assets side, liabilities positive on the Liabilities side). The P&L
-- accounts' balance to date is one "Profit & Loss A/c" line, and the inventory's closing value an asset, so the two
-- sides agree.
create or replace function public.report_balance_sheet(p_company_id uuid, p_as_on date, p_stock_from_inventory boolean default true)
returns table (side text, groupname text, faccid integer, accountname text, amount double precision)
language plpgsql
stable
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return query
    with bal as (
        select p.faccid, sum(p.fdebit - p.fcredit) as dr
        from public.flview_postings p
        where p.company_id = p_company_id and p.fdate <= p_as_on
        group by p.faccid
    ),
    stock as (
        select coalesce(sum(s.balance_value), 0) as value
        from public.report_stock_summary(p_company_id, p_as_on, p_as_on) s where p_stock_from_inventory
    )
    select case when b.dr >= 0 then 'Assets' else 'Liabilities' end, coalesce(r.groupname, r.rootname)::text, b.faccid, r.accountname::text,
           abs(b.dr)
    from bal b join public.flview_accountroots r on r.company_id = p_company_id and r.faccid = b.faccid
    where r.statement = 'BS' and round(b.dr::numeric, 2) <> 0
    union all
    select case when x.profit >= 0 then 'Liabilities' else 'Assets' end, 'Profit & Loss A/c', null, 'Net profit / loss to date', abs(x.profit)
    from (select coalesce(sum(-b.dr), 0) + (select value from stock) as profit
          from bal b join public.flview_accountroots r on r.company_id = p_company_id and r.faccid = b.faccid
          where r.statement = 'PL') x
    union all
    select 'Assets', 'Closing Stock', null, 'Closing Stock (inventory)', s.value from stock s where s.value <> 0;
end
$$;

-- ---------------------------------------------------------------- Voucher registers (Sales Register, ...)

-- One row per voucher of a type: lines summed, the voucher-level net (footer slot 16) and round-off (slot 15) once.
create or replace function public.report_voucher_register(p_company_id uuid, p_voucher_type integer, p_from date, p_to date,
                                                          p_suspended_only boolean default false)
returns table (fhid integer, fvoucherno text, fdate date, partyid integer, partyname text, partygstin text, accountid integer,
               accountname text, qty double precision, gross double precision, discount double precision, taxable double precision,
               cgst double precision, sgst double precision, igst double precision, cess double precision,
               roundoff double precision, net double precision, status text)
language plpgsql
stable
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return query
    with v as (
        select d.fhid,
               max(d.fvoucherno) as fvoucherno, max(d.fdate) as fdate,
               max(case when d.ffirstrowflag = 0 then d.fdebitacc end) as partyid,
               max(case when d.ffirstrowflag = 0 then d.fcreditacc end) as accountid,
               sum(d.fqty) as qty, sum(d.fgross) as gross, sum(s.fdisval) as discount, sum(s.ftaxableval) as taxable,
               sum(s.fcgstval) as cgst, sum(s.fsgstval) as sgst, sum(s.figstval) as igst, sum(s.fcessval) as cess,
               max(d.fsuspendflg) as fsuspendflg
        from public.fl_data d
        left join public.fl_screendata s on s.company_id = d.company_id and s.fscreenid = d.fbid
        where d.company_id = p_company_id and d.fvchindex = p_voucher_type and d.ffirstrowflag in (0, 1)
          and d.fdate between p_from and p_to and d.fsuspendflg = case when p_suspended_only then 1 else 0 end
        group by d.fhid
    )
    select v.fhid, v.fvoucherno::text, v.fdate, v.partyid, pa.fname::text, pa.fgstin::text, v.accountid, ac.fname::text,
           v.qty, v.gross, v.discount, v.taxable, v.cgst, v.sgst, v.igst, v.cess,
           coalesce(f.fscreenvalue15, 0), coalesce(f.fscreenvalue16, 0),
           case v.fsuspendflg when 0 then 'Approved' when 1 then 'Suspended' end
    from v
    left join public.fl_screenfooter f on f.company_id = p_company_id and f.fscreenid = v.fhid
    left join public.fl_customermaster pa on pa.company_id = p_company_id and pa.fmasterid = v.partyid
    left join public.fl_customermaster ac on ac.company_id = p_company_id and ac.fmasterid = v.accountid
    order by v.fdate, app.vno_sort_key(v.fvoucherno), v.fhid;
end
$$;

-- Sales Invoice (3000) register.
create or replace function public.report_sales_register(p_company_id uuid, p_from date, p_to date, p_suspended_only boolean default false)
returns table (fhid integer, fvoucherno text, fdate date, partyid integer, partyname text, partygstin text, accountid integer,
               accountname text, qty double precision, gross double precision, discount double precision, taxable double precision,
               cgst double precision, sgst double precision, igst double precision, cess double precision,
               roundoff double precision, net double precision, status text)
language sql
stable
set search_path = ''
as $$
    select * from public.report_voucher_register(p_company_id, 3000, p_from, p_to, p_suspended_only)
$$;

-- ---------------------------------------------------------------- Bill Outstanding / Ageing (AgeingReportRepository)

-- Open bills of a party (or every party under a group): receivables (customers, debit bills) or payables.
create or replace function public.report_bill_outstanding(p_company_id uuid, p_receivables boolean, p_party integer, p_from date, p_to date)
returns table (accountid integer, accountname text, billno text, date text, duedate text, invoiceamount double precision,
               adjustamount double precision, balanceamount double precision, tds double precision, debit double precision,
               ageingdays integer, voucherno text, voucherindex integer, headerid integer)
language plpgsql
stable
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return query
    with recursive party as (
        select m.fmasterid, m.fisgrp from public.fl_customermaster m where m.company_id = p_company_id and m.fmasterid = p_party
        union all
        select m.fmasterid, m.fisgrp from public.fl_customermaster m join party p on m.fgrpid = p.fmasterid
        where m.company_id = p_company_id and m.fmasterid <> m.fgrpid and m.fmasterid <> 0
    ),
    b as (
        -- The bill reference: fref, negative on the bill's own row (fref + 432147483648 there).
        select b.*, case when b.fref < 0 then b.fref + 432147483648 else b.fref end as ref
        from public.fl_billadjust b
        where b.company_id = p_company_id
    ),
    qry1 as (
        select max(case when b.fref < 0 then d.fvoucherno else '' end) as voucherno,
               max(case when b.fref < 0 then d.fvchindex else 0 end) as vindex,
               max(case when b.fref < 0 then h.fcustomerorderno else '' end) as billno,
               max(case when b.fref < 0 then d.fhid else 0 end) as hid,
               b.faccid,
               max(case when b.fref < 0 then b.fdate_ end) as bdate,
               max(case when b.fref < 0 then b.fduedate end) as bduedate,
               abs(sum(case when b.fref < 0 then round(b.famount::numeric, 2) else 0 end)) as billamount,
               sum(case when b.frefid <> 0 then round(b.famount::numeric, 2) else 0 end) as pendingamount,
               abs(sum(case when b.frefid = 0 and b.freftype = 3 then round(b.famount::numeric, 2) else 0 end)) as adjamt,
               sum(case when b.fref < 0 then b.famount else 0 end) as drcr,
               abs(sum(case when b.fref >= 0 and b.freftype = 4 then round(b.famount::numeric, 2) else 0 end)) as tds,
               abs(sum(case when b.fref >= 0 and b.freftype = 5 then round(b.famount::numeric, 2) else 0 end)) as debitamt
        from b
        join public.fl_data d on d.company_id = b.company_id and d.fbid = b.frefid
        join public.fl_header h on h.company_id = d.company_id and h.hid = d.fhid
        where b.freftype <> 2 and d.fdate between p_from and p_to
          and b.faccid in (select p.fmasterid from party p where p.fisgrp = 0 and p.fmasterid > 0)
        group by b.faccid, b.ref
        having max(case when b.fref < 0 then b.frefid else 0 end) > 0
    ),
    qry2 as (
        select q.*, (current_date - q.bdate) as days
        from qry1 q
        where (q.pendingamount <> 0 or q.adjamt <> 0) and case when p_receivables then q.drcr < 0 else q.drcr > 0 end
    )
    select q.faccid, coalesce(cm.fname, '')::text,
           coalesce(case when q.drcr > 0 then q.billno else q.voucherno end, '')::text,
           to_char(q.bdate, 'DD/MM/YYYY'), to_char(q.bduedate, 'DD/MM/YYYY'),
           abs(q.billamount)::double precision,
           (case when p_receivables then q.billamount + q.pendingamount else q.billamount - q.pendingamount end)::double precision,
           abs(q.pendingamount)::double precision, q.tds::double precision, q.debitamt::double precision,
           q.days, coalesce(q.voucherno, '')::text, q.vindex, q.hid
    from qry2 q join public.fl_customermaster cm on cm.company_id = p_company_id and cm.fmasterid = q.faccid
    where q.days >= 0;
end
$$;

-- ---------------------------------------------------------------- grants

revoke all on function app.vno_sort_key(text), app.account_chain(uuid, integer) from public, anon;
grant execute on function app.vno_sort_key(text), app.account_chain(uuid, integer) to authenticated, service_role;

revoke all on function
    public.report_day_book(uuid, date, date, integer),
    public.report_ledger(uuid, integer, date, date),
    public.report_trial_balance(uuid, date, date),
    public.report_stock_summary(uuid, date, date, integer[], integer[]),
    public.report_profit_and_loss(uuid, date, date, boolean),
    public.report_balance_sheet(uuid, date, boolean),
    public.report_voucher_register(uuid, integer, date, date, boolean),
    public.report_sales_register(uuid, date, date, boolean),
    public.report_bill_outstanding(uuid, boolean, integer, date, date)
from public, anon;
grant execute on function
    public.report_day_book(uuid, date, date, integer),
    public.report_ledger(uuid, integer, date, date),
    public.report_trial_balance(uuid, date, date),
    public.report_stock_summary(uuid, date, date, integer[], integer[]),
    public.report_profit_and_loss(uuid, date, date, boolean),
    public.report_balance_sheet(uuid, date, boolean),
    public.report_voucher_register(uuid, integer, date, date, boolean),
    public.report_sales_register(uuid, date, date, boolean),
    public.report_bill_outstanding(uuid, boolean, integer, date, date)
to authenticated;

revoke all on public.flview_postings, public.flview_accountroots from anon, authenticated;
grant select on public.flview_postings, public.flview_accountroots to authenticated;
