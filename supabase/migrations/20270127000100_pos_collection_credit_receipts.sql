-- POS Collection: a Receipt made later against a POS bill given on Credit counts as collected on the receipt's date.
-- Its mode follows the account it was received into (POS Settings: Cash / UPI / Card / Coupon account, else Others);
-- only the part adjusted against POS bills counts. POS's own receipts (fl_pospayment.freceipt) are counted already.
-- from_credit: how much of the amount came in that way.
drop function if exists public.report_pos_collection(uuid, date, date);

create function public.report_pos_collection(p_company_id uuid, p_from date, p_to date)
returns table (fdate date, mode text, bills bigint, amount numeric, from_credit numeric)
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
    with s as (select ps.* from public.fl_possettings ps where ps.company_id = c limit 1),
    at_bill as (
        select x.fdate, x.fmode, x.fhid, x.famount, 0::numeric as from_credit
        from public.fl_pospayment x
        where x.company_id = c and x.fdate between p_from and p_to
          -- Not what a suspended bill took (it is out of the accounts until approved).
          and not exists (select 1 from public.fl_data d where d.company_id = c and d.fhid = x.fhid and d.fvchindex = 4101 and d.fsuspendflg = 1)
    ),
    later as (
        -- Each adjustment of a Receipt (701) against a POS bill's reference.
        select rd.fdate, rd.fhid as receipt, bd.fhid as bill, round(abs(adj.famount)::numeric, 2) as amt
        from public.fl_billadjust adj
        join public.fl_data rd on rd.company_id = adj.company_id and rd.fbid = adj.frefid and rd.fvchindex = 701 and rd.fsuspendflg = 0
        join lateral (select b.frefid from public.fl_billadjust b
                      where b.company_id = c and b.fref = adj.fref - 432147483648 and b.faccid = adj.faccid
                      order by b.frefid limit 1) src on true
        join public.fl_data bd on bd.company_id = c and bd.fbid = src.frefid and bd.fvchindex = 4101 and bd.fsuspendflg = 0
        where adj.company_id = c and adj.freftype = 3 and adj.fref > 0 and rd.fdate between p_from and p_to
          and not exists (select 1 from public.fl_pospayment p where p.company_id = c and p.freceipt = rd.fhid)
    ),
    later_mode as (
        select l.fdate, l.bill, l.amt,
               (select case acc.faccid when s.fcashacc then 'cash' when s.fupiacc then 'upi' when s.fcardacc then 'card'
                                       when s.fcouponacc then 'coupon' else 'other' end
                from public.flview_postings acc left join s on true
                where acc.company_id = c and acc.fhid = l.receipt and acc.fvchindex = 701 and acc.fdebit > 0
                order by acc.fdebit desc, acc.faccid limit 1) as fmode
        from later l
    ),
    all_ as (
        select a.fdate, a.fmode, a.fhid, a.famount, a.from_credit from at_bill a
        union all
        select m.fdate, coalesce(m.fmode, 'other'), m.bill, m.amt, m.amt from later_mode m
    )
    select x.fdate, x.fmode, count(distinct x.fhid), sum(x.famount), sum(x.from_credit)
    from all_ x
    group by x.fdate, x.fmode
    order by x.fdate, array_position(array['cash', 'upi', 'card', 'other', 'coupon', 'credit'], x.fmode);
end
$$;

revoke all on function public.report_pos_collection(uuid, date, date) from public, anon;
grant execute on function public.report_pos_collection(uuid, date, date) to authenticated, service_role;
