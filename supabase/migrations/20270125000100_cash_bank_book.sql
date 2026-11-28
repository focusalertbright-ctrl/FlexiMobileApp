-- Cash Book / Bank Book: the Ledger of every Cash (account type 5) or Bank (account type 4) account, or of one picked
-- account (p_account <> 0, with any accounts under it). Same rows as report_ledger: an Opening Balance line, then each
-- voucher's movement per account with the other side, in save order, and the running balance. The app lays the
-- balance out daily, monthly or straight through (balance carried forward).
create or replace function public.report_cash_bank_book(p_company_id uuid, p_bank boolean, p_account integer, p_from date, p_to date)
returns table (fdate date, fvchindex integer, vouchername text, fvoucherno text, fhid integer, faccid integer, accountname text,
               particulars text, debit double precision, credit double precision, balance double precision)
language plpgsql
stable
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return query
    with accs as (
        select c.faccid from app.account_chain(p_company_id, p_account) c where coalesce(p_account, 0) <> 0
        union
        select m.fmasterid from public.fl_customermaster m
        where coalesce(p_account, 0) = 0 and m.company_id = p_company_id and m.fmasterid <> 0 and coalesce(m.fisgrp, 0) = 0
          and m.faccountype = case when p_bank then 4 else 5 end
    ),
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
               nullif(coalesce(p_account, 0), 0) as faccid, 'Opening Balance'::text as particulars,
               greatest(o.amount, 0) as debit, greatest(-o.amount, 0) as credit, 0 as sort1, null::timestamp as saved, ''::text as sort2
        from opening o
        union all
        select m.fdate, m.fvchindex, vt.fvouchername::text, m.fvoucherno::text, m.fhid, m.faccid,
               -- The other accounts of the voucher (a transfer between two cash accounts names the other one).
               coalesce((select string_agg(distinct oa.fname, ', ')
                         from public.flview_postings op
                         join public.fl_customermaster oa on oa.company_id = op.company_id and oa.fmasterid = op.faccid
                         where op.company_id = p_company_id and op.fhid = m.fhid and op.faccid not in (select a.faccid from accs a)),
                        (select string_agg(distinct oa.fname, ', ')
                         from public.flview_postings op
                         join public.fl_customermaster oa on oa.company_id = op.company_id and oa.fmasterid = op.faccid
                         where op.company_id = p_company_id and op.fhid = m.fhid and op.faccid <> m.faccid)),
               m.debit, m.credit, 1,
               (select min(d.fcreatedate) from public.fl_data d where d.company_id = p_company_id and d.fhid = m.fhid),
               app.vno_sort_key(m.fvoucherno)
        from moves m
        left join public.fl_vouchertypes vt on vt.company_id = p_company_id and vt.fvouchertype = m.fvchindex
    )
    select r.fdate, r.fvchindex, r.vouchername, r.fvoucherno, r.fhid, r.faccid, a.fname::text, r.particulars, r.debit, r.credit,
           sum(r.debit - r.credit) over (order by r.sort1, r.fdate, r.saved nulls last, r.fvchindex, r.sort2, r.fhid, r.faccid rows unbounded preceding)
    from rows_ r
    left join public.fl_customermaster a on a.company_id = p_company_id and a.fmasterid = r.faccid
    order by r.sort1, r.fdate, r.saved nulls last, r.fvchindex, r.sort2, r.fhid, r.faccid;
end
$$;

revoke all on function public.report_cash_bank_book(uuid, boolean, integer, date, date) from public, anon;
grant execute on function public.report_cash_bank_book(uuid, boolean, integer, date, date) to authenticated, service_role;
