-- Bill Outstanding (Receivables / Payables, and the dashboard's Receivables by customer / Payables by supplier) aged its
-- bills from current_date, the database's UTC date: from midnight to 5:30 am India time a bill dated today was a day "in
-- the future" and left out (a Sales Invoice saved at 6:46 am IST on 14 Nov, still 13 Nov in UTC, did not show). Its age is
-- now counted from the company's own date (app.company_today: the company's time zone, else Asia/Kolkata).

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
        select q.*, (coalesce(app.company_today(p_company_id), current_date) - q.bdate) as days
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

revoke all on function public.report_bill_outstanding(uuid, boolean, integer, date, date) from public, anon;
grant execute on function public.report_bill_outstanding(uuid, boolean, integer, date, date) to authenticated;
