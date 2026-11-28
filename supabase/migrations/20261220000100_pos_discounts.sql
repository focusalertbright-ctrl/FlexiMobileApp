-- POS Settings › Discounts: a discount on each line and an overall discount on the bill, each given only when switched
-- on (both off unless changed). A line discount is a percent of the line (fdisper, the Sales Invoice's Disc % column);
-- the phone also takes it in rupees and turns it into the percent. The overall discount is footer slot 0 as before.
-- save_pos_bill refuses a discount the settings do not allow; the POS bills report counts the line discounts too.
--
-- And the bill's footer values in their slots: footer slot n (0-based) is fscreenvalueN, so Cash (finput3) is slot 2,
-- UPI 3, Card 4, Others 5, Paid 6, Change 7, Points Earned 8, Coupon 9, Credit 10. save_pos_bill wrote them one slot
-- on (a cash bill printed "UPI" and its paid amount as "Change"); the bills saved so far are moved back.

alter table public.fl_possettings add column if not exists flinediscount boolean not null default false;
alter table public.fl_possettings add column if not exists fbilldiscount boolean not null default false;

update public.fl_screenfooter f set
    fscreenvalue2 = f.fscreenvalue3, fscreenvalue3 = f.fscreenvalue4, fscreenvalue4 = f.fscreenvalue5, fscreenvalue5 = f.fscreenvalue6,
    fscreenvalue6 = f.fscreenvalue7, fscreenvalue7 = f.fscreenvalue8, fscreenvalue8 = f.fscreenvalue9, fscreenvalue9 = f.fscreenvalue10,
    fscreenvalue10 = f.fscreenvalue11, fscreenvalue11 = 0
from public.fl_header h
where h.company_id = f.company_id and h.hid = f.fscreenid and h.vind = 4101 and coalesce(f.fscreenvalue2, 0) = 0;

-- As 20261218000100_pos_paper.sql, with the discount switches.
create or replace function public.pos_settings(p_company_id uuid)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c  uuid := app.require_company(p_company_id);
    s  public.fl_possettings;
    walk integer;
begin
    insert into public.fl_possettings (company_id, fmasterid) values (c, 1) on conflict do nothing;
    walk := app.pos_walkin(c);
    select * into s from public.fl_possettings where company_id = c and fmasterid = 1;
    return jsonb_build_object(
        'walkInId', walk,
        'walkInName', (select fname from public.fl_customermaster where company_id = c and fmasterid = walk),
        'cash', jsonb_build_object('id', s.fcashacc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fcashacc)),
        'upi', jsonb_build_object('id', s.fupiacc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fupiacc)),
        'card', jsonb_build_object('id', s.fcardacc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fcardacc)),
        'other', jsonb_build_object('id', s.fotheracc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fotheracc)),
        'coupon', jsonb_build_object('id', s.fcouponacc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fcouponacc)),
        'pointsPer', s.fpointsper, 'pointValue', s.fpointvalue, 'redeem', s.fredeem, 'inclusive', s.fincltax, 'paper', s.fpaper,
        'lineDiscount', s.flinediscount, 'billDiscount', s.fbilldiscount,
        'canEdit', app.has_right(c, 'Pos', 'edit') or app.can_manage_users());
end
$$;

-- p_input: {cash, upi, card, other, coupon (account ids; 0: not taken), pointsPer, pointValue, redeem, inclusive,
--           paper: 3in | 4in | 5in | a4, lineDiscount, billDiscount}.
create or replace function public.save_pos_settings(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c     uuid := app.require_company(p_company_id);
    i     jsonb := coalesce(p_input, '{}');
    errs  jsonb := '{}';
    k     text;
    acc   integer;
    paper text := coalesce(nullif(i ->> 'paper', ''), '4in');
begin
    if not (app.has_right(c, 'Pos', 'edit') or app.can_manage_users()) then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to the POS Settings.');
    end if;
    if coalesce((i ->> 'cash')::integer, 0) = 0 then
        errs := errs || jsonb_build_object('cash', 'Choose the cash account.');
    end if;
    foreach k in array array['cash', 'upi', 'card', 'other', 'coupon'] loop
        acc := coalesce((i ->> k)::integer, 0);
        if acc <> 0 and not exists (select 1 from public.fl_customermaster where company_id = c and fmasterid = acc and fisgrp = 0) then
            errs := errs || jsonb_build_object(k, 'Choose an account.');
        end if;
    end loop;
    if coalesce((i ->> 'pointsPer')::numeric, 0) < 0 then errs := errs || jsonb_build_object('pointsPer', 'Enter 0 or more.'); end if;
    if coalesce((i ->> 'pointValue')::numeric, 0) < 0 then errs := errs || jsonb_build_object('pointValue', 'Enter 0 or more.'); end if;
    if paper not in ('3in', '4in', '5in', 'a4') then errs := errs || jsonb_build_object('paper', 'Choose 3, 4 or 5 inch, or A4.'); end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;
    insert into public.fl_possettings (company_id, fmasterid) values (c, 1) on conflict do nothing;
    update public.fl_possettings set
        fcashacc = coalesce((i ->> 'cash')::integer, 0), fupiacc = coalesce((i ->> 'upi')::integer, 0),
        fcardacc = coalesce((i ->> 'card')::integer, 0), fotheracc = coalesce((i ->> 'other')::integer, 0),
        fcouponacc = coalesce((i ->> 'coupon')::integer, 0),
        fpointsper = coalesce((i ->> 'pointsPer')::numeric, 0), fpointvalue = coalesce((i ->> 'pointValue')::numeric, 0),
        fredeem = coalesce((i ->> 'redeem')::boolean, true), fincltax = coalesce((i ->> 'inclusive')::boolean, true),
        fpaper = paper,
        flinediscount = coalesce((i ->> 'lineDiscount')::boolean, false), fbilldiscount = coalesce((i ->> 'billDiscount')::boolean, false)
    where company_id = c and fmasterid = 1;
    return jsonb_build_object('ok', true);
end
$$;

-- As 20261217000100_pos_split_coupon_credit.sql, with the discount checks.
-- p_input: {bill: <save_voucher input of a POS bill; footer slots 0-1 discount and points value>,
--           payments: [{mode: cash|upi|card|other|coupon|credit, amount, ref}], redeemPoints: n}.
-- A mode may come more than once (split payment). Every line but Credit becomes a Receipt into its mode's account,
-- against the bill; the change comes back from the cash lines; Credit stays as the customer's due. The lines must
-- cover the bill. All or nothing. Returns {ok, id, number, net, paid, change, credit, due, earned, points}.
create or replace function public.save_pos_bill(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c        uuid := app.require_company(p_company_id);
    i        jsonb := coalesce(p_input, '{}');
    bill     jsonb := coalesce(i -> 'bill', '{}');
    pays     jsonb := coalesce(i -> 'payments', '[]');
    s        public.fl_possettings;
    customer integer := coalesce((bill ->> 'partyId')::integer, 0);
    walk     integer;
    redeem   numeric := greatest(coalesce((i ->> 'redeemPoints')::numeric, 0), 0);
    have     numeric;
    r        jsonb;
    hid      integer;
    number_  text;
    v_date   date := coalesce(nullif(bill ->> 'date', '')::date, current_date);
    net      numeric;
    received numeric := 0;     -- every line but Credit
    credit   numeric := 0;
    cash_in  numeric := 0;
    change_  numeric := 0;
    change_left numeric;
    earned   numeric := 0;
    p        jsonb;
    amt      numeric;
    acc      integer;
    mode_    text;
    bill_no  bigint;
    rr       jsonb;
    me       record;
    ln       jsonb;
    dis      numeric;
begin
    if (bill ? 'id') and coalesce((bill ->> 'id')::integer, 0) > 0 then
        return jsonb_build_object('ok', false, 'message', 'A saved POS bill cannot be changed. Delete it and make it again.');
    end if;
    perform public.pos_settings(c);
    select * into s from public.fl_possettings where company_id = c and fmasterid = 1;
    walk := s.fwalkin;
    -- Discounts only as POS Settings allow: on a line (a percent of it, 0 to 100), on the bill (not more than it).
    for ln in select e from jsonb_array_elements(coalesce(bill -> 'lines', '[]')) e loop
        dis := coalesce(nullif(ln #>> '{entries,fdisper}', '')::numeric, 0);
        if (dis <> 0 or coalesce(nullif(ln #>> '{entries,fdisvalueper}', '')::numeric, 0) <> 0) and not s.flinediscount then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('discount', 'Line discount is off in POS Settings.'));
        end if;
        if dis < 0 or dis > 100 then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('discount', 'A line discount is 0 to 100%.'));
        end if;
    end loop;
    dis := coalesce(nullif(bill #>> '{footer,0}', '')::numeric, 0);
    if dis <> 0 and not s.fbilldiscount then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('discount', 'Overall discount is off in POS Settings.'));
    end if;
    if dis < 0 then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('discount', 'A discount cannot be negative.'));
    end if;
    if customer = 0 then
        customer := walk;
        bill := bill || jsonb_build_object('partyId', walk);
    end if;
    if coalesce((bill ->> 'currencyId')::integer, 0) = 0 then
        bill := bill || jsonb_build_object('currencyId', coalesce((select currid from public.fl_currency where company_id = c and currid <> 0 order by currid limit 1), 0));
    end if;
    -- The payment lines: known modes, an account for each (Credit needs none), a coupon number, no negative amounts.
    for p in select e from jsonb_array_elements(pays) e loop
        amt := coalesce((p ->> 'amount')::numeric, 0);
        mode_ := coalesce(p ->> 'mode', '');
        if amt < 0 then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('payments', 'A payment cannot be negative.'));
        end if;
        continue when amt = 0;
        if mode_ = 'credit' then
            if customer = walk then
                return jsonb_build_object('ok', false, 'errors', jsonb_build_object('payments', 'Choose the customer to give credit: the walk-in customer pays in full.'));
            end if;
            credit := credit + amt;
            continue;
        end if;
        if (case mode_ when 'cash' then s.fcashacc when 'upi' then s.fupiacc when 'card' then s.fcardacc when 'other' then s.fotheracc
                        when 'coupon' then s.fcouponacc else -1 end) <= 0 then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('payments',
                case when mode_ in ('cash', 'upi', 'card', 'other', 'coupon') then 'Set the ' || upper(mode_) || ' account in POS Settings first.'
                     else 'Unknown payment mode ' || mode_ || '.' end));
        end if;
        if mode_ = 'coupon' and btrim(coalesce(p ->> 'ref', '')) = '' then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('payments', 'Enter the coupon number.'));
        end if;
        received := received + amt;
        if mode_ = 'cash' then cash_in := cash_in + amt; end if;
    end loop;
    -- Points redeemed: the customer's, not the walk-in one's, worth what the footer takes off.
    if redeem > 0 then
        if not s.fredeem or s.fpointvalue <= 0 then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('points', 'Points are not redeemed in POS (POS Settings).'));
        end if;
        if customer = walk then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('points', 'Choose the customer to redeem their points.'));
        end if;
        have := app.pos_points(c, customer);
        if redeem > have then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('points', format('%s has %s points.', (select fname from public.fl_customermaster where company_id = c and fmasterid = customer), have)));
        end if;
        bill := jsonb_set(bill, '{footer}', coalesce(bill -> 'footer', '{}') || jsonb_build_object('1', (redeem * s.fpointvalue)::text));
    else
        bill := jsonb_set(bill, '{footer}', coalesce(bill -> 'footer', '{}') || jsonb_build_object('1', ''));
    end if;

    perform set_config('app.pos_bill', 'on', true);
    r := public.save_voucher(c, 4101, bill, false);
    perform set_config('app.pos_bill', 'off', true);
    if not coalesce((r ->> 'ok')::boolean, false) then
        return r;
    end if;
    hid := (r ->> 'id')::integer;
    number_ := r ->> 'number';
    select f.fscreenvalue16 into net from public.fl_screenfooter f where f.company_id = c and f.fscreenid = hid;
    net := coalesce(net, 0);
    -- The lines must cover the bill; only cash may be more (the change).
    if received + credit < net - 0.005 then
        raise exception 'The payments are % short of the bill: add another payment or Credit.', round(net - received - credit, 2) using errcode = 'P0001';
    end if;
    change_ := greatest(received + credit - net, 0);
    if change_ > 0.005 and credit > 0 then
        raise exception 'The payments are more than the bill: lower the Credit.' using errcode = 'P0001';
    end if;
    if change_ > cash_in + 0.005 then
        raise exception 'Change can only be given back from cash: % more than the bill was paid by other modes.', round(change_ - cash_in, 2)
            using errcode = 'P0001';
    end if;
    if customer <> walk and s.fpointsper > 0 then
        earned := floor(net / s.fpointsper);
    end if;
    -- The bill's open bill, as app.open_bills numbers it (a negative reference shifted back).
    select case when b.fref < 0 then b.fref + 432147483648 else b.fref end into bill_no
    from public.fl_billadjust b join public.fl_data d on d.company_id = b.company_id and d.fbid = b.frefid
    where b.company_id = c and d.fhid = hid and b.faccid = customer order by b.fref limit 1;
    select * into me from app.manishee_user(c);

    change_left := change_;
    perform set_config('app.pos_receipts', 'on', true);
    for p in select e from jsonb_array_elements(pays) e loop
        amt := coalesce((p ->> 'amount')::numeric, 0);
        mode_ := p ->> 'mode';
        continue when amt <= 0;
        if mode_ = 'credit' then
            insert into public.fl_pospayment (company_id, fmasterid, fhid, fdate, fmode, famount, faccount, freceipt, fref, fcustomer, fuser)
            values (c, null, hid, v_date, 'credit', amt, customer, 0, left(coalesce(p ->> 'ref', ''), 60), customer, coalesce(me.user_id, 0));
            continue;
        end if;
        -- The change back comes off the cash lines, the first ones first.
        if mode_ = 'cash' and change_left > 0 then
            if amt <= change_left then
                change_left := change_left - amt;
                continue;
            end if;
            amt := amt - change_left;
            change_left := 0;
        end if;
        acc := case mode_ when 'cash' then s.fcashacc when 'upi' then s.fupiacc when 'card' then s.fcardacc when 'other' then s.fotheracc else s.fcouponacc end;
        rr := public.save_voucher(c, 701, jsonb_build_object(
            'date', v_date, 'dueDate', v_date, 'partyId', customer, 'accountId', acc, 'amount', amt, 'remainderOnAccount', true,
            'currencyId', (bill ->> 'currencyId')::integer, 'customerOrderNo', left(coalesce(nullif(btrim(p ->> 'ref'), ''), number_), 50),
            'custom', '{}'::jsonb, 'footer', '{}'::jsonb, 'lines', '[]'::jsonb,
            'adjustments', case when bill_no is null then '[]'::jsonb else jsonb_build_array(jsonb_build_object('billNo', bill_no, 'amount', amt)) end,
            'confirmNegativeStock', false), false);
        if not coalesce((rr ->> 'ok')::boolean, false) then
            raise exception 'The % receipt was not saved: %', upper(mode_),
                coalesce(rr ->> 'message', (select string_agg(value, ' ') from jsonb_each_text(coalesce(rr -> 'errors', '{}')))) using errcode = 'P0001';
        end if;
        insert into public.fl_pospayment (company_id, fmasterid, fhid, fdate, fmode, famount, faccount, freceipt, fref, fcustomer, fuser)
        values (c, null, hid, v_date, mode_, amt, acc, (rr ->> 'id')::integer, left(coalesce(p ->> 'ref', ''), 60), customer, coalesce(me.user_id, 0));
    end loop;
    perform set_config('app.pos_receipts', 'off', true);

    if earned > 0 or redeem > 0 then
        insert into public.fl_pospoints (company_id, fmasterid, fhid, fcustomer, fdate, fearned, fredeemed) values (c, null, hid, customer, v_date, earned, redeem);
    end if;
    -- The bill's footer keeps each mode as paid, the change, the points earned, coupon and credit.
    update public.fl_screenfooter set
        fscreenvalue2 = (select coalesce(sum((e ->> 'amount')::numeric), 0) from jsonb_array_elements(pays) e where e ->> 'mode' = 'cash'),
        fscreenvalue3 = (select coalesce(sum((e ->> 'amount')::numeric), 0) from jsonb_array_elements(pays) e where e ->> 'mode' = 'upi'),
        fscreenvalue4 = (select coalesce(sum((e ->> 'amount')::numeric), 0) from jsonb_array_elements(pays) e where e ->> 'mode' = 'card'),
        fscreenvalue5 = (select coalesce(sum((e ->> 'amount')::numeric), 0) from jsonb_array_elements(pays) e where e ->> 'mode' = 'other'),
        fscreenvalue6 = received, fscreenvalue7 = change_, fscreenvalue8 = earned,
        fscreenvalue9 = (select coalesce(sum((e ->> 'amount')::numeric), 0) from jsonb_array_elements(pays) e where e ->> 'mode' = 'coupon'),
        fscreenvalue10 = credit
    where company_id = c and fscreenid = hid;
    return jsonb_build_object('ok', true, 'id', hid, 'number', number_, 'net', net, 'paid', received, 'change', change_, 'credit', credit,
        'due', credit, 'earned', earned, 'points', case when customer = walk then null else app.pos_points(c, customer) end);
end
$$;

-- As 20261217000100_pos_split_coupon_credit.sql, with the line discounts.
-- POS bills of a period: the customer, the values without and with tax, each mode paid (coupon and credit too),
-- the change and the points. The discount: the line discounts, the overall discount and the points redeemed.
create or replace function public.report_pos_bills(p_company_id uuid, p_from date, p_to date)
returns table (hid integer, vno text, fdate date, customer text, mobile text, taxable double precision, cgst double precision, sgst double precision,
               igst double precision, cess double precision, discount double precision, net double precision, cash numeric, upi numeric,
               card numeric, other numeric, coupon numeric, credit numeric, change numeric, due numeric, earned numeric, redeemed numeric)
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
        select h.hid, h.vno::text as vno, min(d.fdate) as fdate, max(case when d.ffirstrowflag = 0 then d.fdebitacc end) as party
        from public.fl_header h join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid and d.fvchindex = 4101 and d.fsuspendflg <> 2
        where h.company_id = c and h.vind = 4101 and d.fdate between p_from and p_to
        group by h.hid, h.vno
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
           coalesce((select sum(pt.fredeemed) from public.fl_pospoints pt where pt.company_id = c and pt.fhid = b.hid), 0)
    from bills b
    left join lines l on l.fhid = b.hid
    left join pays pa on pa.fhid = b.hid
    left join public.fl_screenfooter f on f.company_id = c and f.fscreenid = b.hid
    left join public.fl_customermaster a on a.company_id = c and a.fmasterid = b.party
    order by b.fdate, b.vno;
end
$$;

select app.refresh_zero_rows();
