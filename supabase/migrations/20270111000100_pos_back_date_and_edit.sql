-- POS Settings › Entries: two switches, both off unless changed (a POS bill was always dated today and never changed).
--   Previous dates (fbackdate): a bill may be dated before today (within the financial year, as save_voucher checks).
--     Never after today. Off, a bill is dated today; an edited bill may keep its own date.
--   Edit saved bills (fedit): a saved POS bill may be opened again in POS and saved over (POS Edit right). Its receipts,
--     payments and points are made again from the new payments; its number stays. A bill that another (non-POS)
--     voucher has adjusted is refused by save_voucher as any edited invoice is, and nothing of it changes.
--
-- save_pos_bill: the date checks and the edit. pos_bill_for_edit: a saved bill as POS loads it. app.has_right: while a
-- POS bill is edited (app.pos_edit), deleting its own receipts needs the POS Edit right (not POS Delete).

alter table public.fl_possettings add column if not exists fbackdate boolean not null default false;
alter table public.fl_possettings add column if not exists fedit boolean not null default false;

-- As 20261216000100_pos.sql, with the receipts of a POS bill being edited.
create or replace function app.has_right(p_company uuid, p_module text, p_action text)
returns boolean
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    u record;
begin
    if auth.uid() is null then
        return true;   -- service role / migrations
    end if;
    if p_company is distinct from app.current_company_id() then
        return false;
    end if;
    if app.current_company_role() in ('owner', 'admin') then
        return true;
    end if;
    -- An edited POS bill's old receipts go with the POS Edit right.
    if p_module = 'Receipt' and p_action = 'delete' and current_setting('app.pos_edit', true) = 'on' then
        return app.has_right(p_company, 'Pos', 'edit');
    end if;
    if p_module = 'Receipt' and p_action in ('add', 'allowusercontrol', 'delete') and current_setting('app.pos_receipts', true) = 'on' then
        return app.has_right(p_company, 'Pos', case when p_action = 'delete' then 'delete' else 'add' end);
    end if;
    -- POS adds customers (and the walk-in one) for a cashier with the POS Add right (app.pos_customer, set by them).
    if p_module = 'Account Master' and p_action = 'add' and current_setting('app.pos_customer', true) = 'on' then
        return app.has_right(p_company, 'Pos', 'add');
    end if;
    select f.fmasterid, f.block_user, r.rights into u
    from public.fl_user f left join public.fl_role r on r.company_id = f.company_id and r.froleid = f.roleid
    where f.company_id = p_company and f.auth_user_id = auth.uid();
    if u.fmasterid is null or coalesce(u.block_user, 0) = 1 then
        return false;
    end if;
    return u.fmasterid = 1 or (p_module || ',' || p_action) = any (string_to_array(coalesce(u.rights, ''), ';'));
end
$$;

-- As 20261220000100_pos_discounts.sql, with backDate and allowEdit.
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
        'lineDiscount', s.flinediscount, 'billDiscount', s.fbilldiscount, 'backDate', s.fbackdate, 'allowEdit', s.fedit,
        'canEdit', app.has_right(c, 'Pos', 'edit') or app.can_manage_users());
end
$$;

-- p_input: {cash, upi, card, other, coupon (account ids; 0: not taken), pointsPer, pointValue, redeem, inclusive,
--           paper: 3in | 4in | 5in | a4, lineDiscount, billDiscount, backDate, allowEdit}. A switch not sent keeps its value
-- (an older app does not send backDate / allowEdit).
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
        flinediscount = coalesce((i ->> 'lineDiscount')::boolean, false), fbilldiscount = coalesce((i ->> 'billDiscount')::boolean, false),
        fbackdate = coalesce((i ->> 'backDate')::boolean, fbackdate), fedit = coalesce((i ->> 'allowEdit')::boolean, fedit)
    where company_id = c and fmasterid = 1;
    return jsonb_build_object('ok', true);
end
$$;

-- As 20261220000100_pos_discounts.sql, with the date checks and the edit (bill.id > 0, POS Settings › Edit saved bills).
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
    today_   date;
    edit_id  integer := coalesce((bill ->> 'id')::integer, 0);
    old_date date;
    rec      record;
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
    perform public.pos_settings(c);
    select * into s from public.fl_possettings where company_id = c and fmasterid = 1;
    walk := s.fwalkin;
    select (now() at time zone time_zone)::date into today_ from public.companies where id = c;
    today_ := coalesce(today_, current_date);
    if edit_id > 0 then
        if not s.fedit then
            return jsonb_build_object('ok', false, 'message', 'Editing saved POS bills is off in POS Settings.');
        end if;
        if not app.has_right(c, 'Pos', 'edit') then
            return jsonb_build_object('ok', false, 'message', 'You don''t have rights to edit POS bills.');
        end if;
        select min(d.fdate) into old_date
        from public.fl_header h join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid and d.fsuspendflg <> 2
        where h.company_id = c and h.hid = edit_id and h.vind = 4101;
        if old_date is null then
            return jsonb_build_object('ok', false, 'message', 'POS bill not found. It may have been deleted.');
        end if;
    end if;
    -- The date: never after today; before today only with POS Settings › Previous dates (an edited bill keeps its own).
    if v_date > today_ then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('date', 'A POS bill cannot be dated after today.'));
    end if;
    if v_date < today_ and not s.fbackdate and v_date is distinct from old_date then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('date', 'Previous dates are off in POS Settings: the bill is dated today.'));
    end if;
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
    -- Points redeemed: the customer's, not the walk-in one's, worth what the footer takes off. An edited bill gives its
    -- customer back what it used and takes back what it earned.
    if redeem > 0 then
        if not s.fredeem or s.fpointvalue <= 0 then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('points', 'Points are not redeemed in POS (POS Settings).'));
        end if;
        if customer = walk then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('points', 'Choose the customer to redeem their points.'));
        end if;
        have := app.pos_points(c, customer)
                + coalesce((select sum(pt.fredeemed - pt.fearned) from public.fl_pospoints pt
                            where pt.company_id = c and pt.fhid = edit_id and pt.fcustomer = customer and edit_id > 0), 0);
        if redeem > have then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('points', format('%s has %s points.', (select fname from public.fl_customermaster where company_id = c and fmasterid = customer), have)));
        end if;
        bill := jsonb_set(bill, '{footer}', coalesce(bill -> 'footer', '{}') || jsonb_build_object('1', (redeem * s.fpointvalue)::text));
    else
        bill := jsonb_set(bill, '{footer}', coalesce(bill -> 'footer', '{}') || jsonb_build_object('1', ''));
    end if;

    if edit_id > 0 then
        -- The old receipts, payments and points go, then the bill is saved over. Refused (a non-POS voucher adjusted
        -- the bill, a closed year...), all of it is undone and the refusal answered.
        begin
            perform set_config('app.pos_receipts', 'on', true);
            perform set_config('app.pos_edit', 'on', true);
            for rec in select freceipt from public.fl_pospayment where company_id = c and fhid = edit_id and freceipt > 0 loop
                rr := public.delete_voucher(c, 701, rec.freceipt);
                if not coalesce((rr ->> 'ok')::boolean, false) then
                    raise exception 'A receipt of the bill could not be changed: %', coalesce(rr ->> 'message', rr::text) using errcode = 'P0001';
                end if;
            end loop;
            perform set_config('app.pos_edit', 'off', true);
            perform set_config('app.pos_receipts', 'off', true);
            delete from public.fl_pospayment where company_id = c and fhid = edit_id;
            delete from public.fl_pospoints where company_id = c and fhid = edit_id;
            perform set_config('app.pos_bill', 'on', true);
            r := public.save_voucher(c, 4101, bill, false);
            perform set_config('app.pos_bill', 'off', true);
            if not coalesce((r ->> 'ok')::boolean, false) then
                raise exception 'POS edit refused' using errcode = 'PX001';
            end if;
        exception when sqlstate 'PX001' then
            return r;
        end;
    else
        perform set_config('app.pos_bill', 'on', true);
        r := public.save_voucher(c, 4101, bill, false);
        perform set_config('app.pos_bill', 'off', true);
        if not coalesce((r ->> 'ok')::boolean, false) then
            return r;
        end if;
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
        'due', credit, 'earned', earned, 'points', case when customer = walk then null else app.pos_points(c, customer) end, 'edited', edit_id > 0);
end
$$;

-- A saved POS bill as POS opens it to edit: {ok, input (voucher_input's), customer: {id, name, mobile, points} or null
-- for the walk-in customer, redeemed, payments: [{mode, amount, ref}]}. The customer's points leave out what this bill
-- earned and give back what it used, as save_pos_bill counts them. {ok: false, message} when it cannot be edited.
create or replace function public.pos_bill_for_edit(p_company_id uuid, p_id integer)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c        uuid := app.require_company(p_company_id);
    s        public.fl_possettings;
    v        jsonb;
    customer integer;
begin
    perform public.pos_settings(c);
    select * into s from public.fl_possettings where company_id = c and fmasterid = 1;
    if not s.fedit then
        return jsonb_build_object('ok', false, 'message', 'Editing saved POS bills is off in POS Settings.');
    end if;
    if not app.has_right(c, 'Pos', 'edit') then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to edit POS bills.');
    end if;
    v := public.voucher_input(c, 4101, p_id);
    if v is null then
        return jsonb_build_object('ok', false, 'message', 'POS bill not found. It may have been deleted.');
    end if;
    customer := coalesce((v #>> '{input,partyId}')::integer, 0);
    return jsonb_build_object(
        'ok', true,
        'input', v -> 'input',
        'customer', case when customer = s.fwalkin or customer = 0 then null else (
            select jsonb_build_object('id', a.fmasterid, 'name', a.fname, 'mobile', coalesce(a.fmobile, ''),
                       'points', app.pos_points(c, customer)
                                 + coalesce((select sum(pt.fredeemed - pt.fearned) from public.fl_pospoints pt
                                             where pt.company_id = c and pt.fhid = p_id and pt.fcustomer = customer), 0))
            from public.fl_customermaster a where a.company_id = c and a.fmasterid = customer) end,
        'redeemed', coalesce((select sum(pt.fredeemed) from public.fl_pospoints pt where pt.company_id = c and pt.fhid = p_id), 0),
        'payments', coalesce((select jsonb_agg(jsonb_build_object('mode', x.fmode, 'amount', x.famount, 'ref', x.fref) order by x.fmasterid)
                              from public.fl_pospayment x where x.company_id = c and x.fhid = p_id), '[]'));
end
$$;

revoke all on function public.pos_bill_for_edit(uuid, integer) from public, anon;
grant execute on function public.pos_bill_for_edit(uuid, integer) to authenticated;

select app.refresh_zero_rows();
