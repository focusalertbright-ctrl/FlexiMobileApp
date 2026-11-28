-- The reference a bill shows where it is adjusted (receipt, payment, debit note, journal: app.open_bills.voucher):
--   a Purchase Bill (1)    its supplier's bill no (fl_header.fcustomerorderno), as the supplier knows it;
--   an Opening Balance     the line's Bill No (fl_extrabody4201.fextra1, typed in the app);
--   otherwise              "<voucher abbreviation> No:<voucher no>", else the voucher no (Opening Balance had no
--                          abbreviation, so its bills showed "Bill 11"), else "Bill <n>".
-- Otherwise as in 20261019000100_vouchers.sql.

create or replace function app.open_bills(p_company uuid, p_party integer, p_exclude_hid integer)
returns table (billno bigint, balance double precision, voucher text, date date, duedate date)
language sql
stable
set search_path = ''
as $$
    with b as (
        select case when b.fref < 0 then b.fref + 432147483648 else b.fref end as billno, b.famount
        from public.fl_billadjust b join public.fl_data d on d.company_id = b.company_id and d.fbid = b.frefid
        where b.company_id = p_company and b.faccid = p_party and d.fhid <> p_exclude_hid and d.fsuspendflg <> 2),
    pending as (select billno, sum(famount) as balance from b group by billno having abs(sum(famount)) >= 0.005)
    select o.billno, o.balance,
           coalesce(case when od.fvchindex = 1 then nullif(btrim(h.fcustomerorderno), '') end,
                    case when od.fvchindex = 4201 then nullif(btrim(eb.fextra1), '') end,
                    vt.fvoucherabr || ' No:' || od.fvoucherno,
                    nullif(btrim(od.fvoucherno), ''),
                    'Bill ' || o.billno),
           coalesce(src.fdate_, '1900-01-01'), coalesce(src.fduedate, '1900-01-01')
    from pending o
    left join lateral (select s.frefid, s.fdate_, s.fduedate from public.fl_billadjust s
                       where s.company_id = p_company and s.fref = o.billno - 432147483648 and s.faccid = p_party order by s.frefid limit 1) src on true
    left join public.fl_data od on od.company_id = p_company and od.fbid = src.frefid
    left join public.fl_header h on h.company_id = p_company and h.hid = od.fhid
    left join public.fl_extrabody4201 eb on eb.company_id = p_company and eb.feid = src.frefid
    left join public.fl_vouchertypes vt on vt.company_id = p_company and vt.fvouchertype = od.fvchindex
    order by src.fdate_, o.billno
$$;
