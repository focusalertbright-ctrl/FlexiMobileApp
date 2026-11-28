-- POS Bills and POS Collection leave out suspended bills (they are out of the accounts until approved); the suspended
-- ones have their own report, Suspended POS Bills (report_pos_bills with p_suspended).

drop function if exists public.report_pos_bills(uuid, date, date);

-- As 20270113000100_audit_log_pos_suspend.sql, the approved bills unless p_suspended.
create or replace function public.report_pos_bills(p_company_id uuid, p_from date, p_to date, p_suspended boolean default false)
returns table (hid integer, vno text, fdate date, customer text, mobile text, taxable double precision, cgst double precision, sgst double precision,
               igst double precision, cess double precision, discount double precision, net double precision, cash numeric, upi numeric,
               card numeric, other numeric, coupon numeric, credit numeric, change numeric, due numeric, earned numeric, redeemed numeric, status integer)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not (app.has_right(c, 'POS Report', 'view') or app.has_right(c, 'Pos', 'view')) then
        raise exception 'You don''t have rights to the POS Report.' using errcode = '42501';
    end if;
    return query
    with bills as (
        select h.hid, h.vno::text as vno, min(d.fdate) as fdate, max(case when d.ffirstrowflag = 0 then d.fdebitacc end) as party,
               max(d.fsuspendflg)::integer as status
        from public.fl_header h join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid and d.fvchindex = 4101 and d.fsuspendflg <> 2
        where h.company_id = c and h.vind = 4101 and d.fdate between p_from and p_to
        group by h.hid, h.vno
        -- The approved bills, or (p_suspended) only the suspended ones.
        having (max(d.fsuspendflg) = 1) = coalesce(p_suspended, false)
    ), lines as (
        select d.fhid, sum(coalesce(sd.ftaxableval, 0)) as taxable, sum(coalesce(sd.fcgstval, 0)) as cgst, sum(coalesce(sd.fsgstval, 0)) as sgst,
               sum(coalesce(sd.figstval, 0)) as igst, sum(coalesce(sd.fcessval, 0)) as cess,
               sum(abs(coalesce(sd.fdisval, 0))) as linedis
        from public.fl_data d
        left join public.fl_screendata sd on sd.company_id = d.company_id and sd.fscreenid = d.fbid
        where d.company_id = c and d.fvchindex = 4101 and d.fhid in (select b.hid from bills b) and d.fsuspendflg <> 2 and d.fprodid > 0
        group by d.fhid
    ), pays as (
        select x.fhid, sum(case when x.fmode = 'cash' then x.famount else 0 end) as cash, sum(case when x.fmode = 'upi' then x.famount else 0 end) as upi,
               sum(case when x.fmode = 'card' then x.famount else 0 end) as card, sum(case when x.fmode = 'other' then x.famount else 0 end) as other,
               sum(case when x.fmode = 'coupon' then x.famount else 0 end) as coupon, sum(case when x.fmode = 'credit' then x.famount else 0 end) as credit,
               sum(case when x.fmode <> 'credit' then x.famount else 0 end) as received
        from public.fl_pospayment x where x.company_id = c and x.fhid in (select b.hid from bills b) group by x.fhid
    )
    select b.hid, b.vno, b.fdate, coalesce(a.fname, '')::text, coalesce(a.fmobile, '')::text,
           coalesce(l.taxable, 0), coalesce(l.cgst, 0), coalesce(l.sgst, 0), coalesce(l.igst, 0), coalesce(l.cess, 0),
           coalesce(l.linedis, 0) + abs(coalesce(f.fscreenvalue0, 0)) + abs(coalesce(f.fscreenvalue1, 0)), coalesce(f.fscreenvalue16, 0),
           coalesce(pa.cash, 0), coalesce(pa.upi, 0), coalesce(pa.card, 0), coalesce(pa.other, 0), coalesce(pa.coupon, 0), coalesce(pa.credit, 0),
           coalesce(f.fscreenvalue7, 0)::numeric,
           greatest(coalesce(f.fscreenvalue16, 0)::numeric - coalesce(pa.received, 0), 0),
           coalesce((select sum(pt.fearned) from public.fl_pospoints pt where pt.company_id = c and pt.fhid = b.hid), 0),
           coalesce((select sum(pt.fredeemed) from public.fl_pospoints pt where pt.company_id = c and pt.fhid = b.hid), 0),
           b.status
    from bills b
    left join lines l on l.fhid = b.hid
    left join pays pa on pa.fhid = b.hid
    left join public.fl_screenfooter f on f.company_id = c and f.fscreenid = b.hid
    left join public.fl_customermaster a on a.company_id = c and a.fmasterid = b.party
    order by b.fdate, b.vno;
end
$$;

revoke all on function public.report_pos_bills(uuid, date, date, boolean) from public, anon;
grant execute on function public.report_pos_bills(uuid, date, date, boolean) to authenticated;

-- As 20261216000100_pos.sql, without suspended bills' payments (coupon and credit ordered after the rest).
create or replace function public.report_pos_collection(p_company_id uuid, p_from date, p_to date)
returns table (fdate date, mode text, bills bigint, amount numeric)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not (app.has_right(c, 'POS Report', 'view') or app.has_right(c, 'Pos', 'view')) then
        raise exception 'You don''t have rights to the POS Report.' using errcode = '42501';
    end if;
    return query
    select x.fdate, x.fmode, count(distinct x.fhid), sum(x.famount)
    from public.fl_pospayment x
    where x.company_id = c and x.fdate between p_from and p_to
      -- Not what a suspended bill took (it is out of the accounts until approved).
      and not exists (select 1 from public.fl_data d where d.company_id = c and d.fhid = x.fhid and d.fvchindex = 4101 and d.fsuspendflg = 1)
    group by x.fdate, x.fmode
    order by x.fdate, array_position(array['cash', 'upi', 'card', 'other', 'coupon', 'credit'], x.fmode);
end
$$;
