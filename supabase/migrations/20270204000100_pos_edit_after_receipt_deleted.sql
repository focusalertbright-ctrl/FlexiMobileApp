-- POS: a bill whose receipt was deleted (Entries › Receipt) can be opened in POS again and paid anew, even with POS
-- Settings › Allow editing saved bills off (the POS Edit right is still needed). Before, the bill had no Edit (setting
-- off) or its save was refused (setting on: "Receipt not found" while deleting the old receipts).
--
-- app.pos_receipts_deleted / public.pos_receipts_deleted: a receipt the bill made is no longer there.
-- save_pos_bill: as 20270114000100_pos_suspend_from_bills.sql, deleting only the receipts still there, and editing
-- without fedit when a receipt is gone.
-- pos_bill_for_edit: as 20270113000100_audit_log_pos_suspend.sql, opening such a bill without fedit and leaving out
-- the payments whose receipt is gone (they are chosen again).
-- delete_pos_bill: as 20261216000100_pos.sql, deleting only the receipts still there.

create or replace function app.pos_receipts_deleted(p_company_id uuid, p_bill integer)
returns boolean
language sql
stable
set search_path = ''
as $$
    select exists (select 1 from public.fl_pospayment p
                   where p.company_id = p_company_id and p.fhid = p_bill and p.freceipt > 0
                     and not exists (select 1 from public.fl_header h where h.company_id = p.company_id and h.hid = p.freceipt and h.vind = 701))
$$;
revoke all on function app.pos_receipts_deleted(uuid, integer) from public, anon;
grant execute on function app.pos_receipts_deleted(uuid, integer) to authenticated;

-- For the app: whether POS Bills › a bill offers Edit though editing saved bills is off.
create or replace function public.pos_receipts_deleted(p_company_id uuid, p_bill integer)
returns boolean
language plpgsql
stable
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return app.pos_receipts_deleted(p_company_id, p_bill);
end
$$;
revoke all on function public.pos_receipts_deleted(uuid, integer) from public, anon;
grant execute on function public.pos_receipts_deleted(uuid, integer) to authenticated;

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
    old_flag integer;
    suspend_ boolean := coalesce((i ->> 'suspend')::boolean, false);
    approve_ boolean := coalesce((i ->> 'approve')::boolean, false);
    resuspend_ boolean := coalesce((i ->> 'resuspend')::boolean, false);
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
    if suspend_ and not app.has_right(c, 'Pos', 'suspend') then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to suspend POS bills.');
    end if;
    if suspend_ and redeem > 0 then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('points', 'Points cannot be used on a suspended bill: turn off Use points, or save it.'));
    end if;
    if edit_id > 0 then
        select min(d.fdate), max(d.fsuspendflg) into old_date, old_flag
        from public.fl_header h join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid and d.fsuspendflg <> 2
        where h.company_id = c and h.hid = edit_id and h.vind = 4101;
        if old_date is null then
            return jsonb_build_object('ok', false, 'message', 'POS bill not found. It may have been deleted.');
        end if;
        -- Approving a suspended bill re-saves it as it is: no need of POS Settings › Allow editing saved bills.
        if approve_ and old_flag <> 1 then
            return jsonb_build_object('ok', false, 'message', 'This POS bill is not suspended.');
        end if;
        if resuspend_ and old_flag = 1 then
            return jsonb_build_object('ok', false, 'message', 'This POS bill is suspended already.');
        end if;
        -- Approving or suspending a bill as it is needs no POS Settings › Allow editing saved bills.
        -- A bill whose receipt was deleted (Entries › Receipt) is open again: its payment is chosen anew.
        if not approve_ and not resuspend_ and not s.fedit and not app.pos_receipts_deleted(c, edit_id) then
            return jsonb_build_object('ok', false, 'message', 'Editing saved POS bills is off in POS Settings.');
        end if;
        if not resuspend_ and not app.has_right(c, 'Pos', 'edit') then
            return jsonb_build_object('ok', false, 'message', case when approve_ then 'You don''t have rights to approve POS bills.' else 'You don''t have rights to edit POS bills.' end);
        end if;
    end if;
    -- What the audit log says of this bill and its receipts.
    perform set_config('app.audit_note', case when suspend_ then 'Suspended' when edit_id > 0 and old_flag = 1 then 'Approved' else '' end, true);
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
            -- Receipts deleted already (Entries › Receipt) are left out.
            for rec in select p.freceipt from public.fl_pospayment p where p.company_id = c and p.fhid = edit_id and p.freceipt > 0
                       and exists (select 1 from public.fl_header h where h.company_id = c and h.hid = p.freceipt and h.vind = 701) loop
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
            r := public.save_voucher(c, 4101, bill, suspend_);
            perform set_config('app.pos_bill', 'off', true);
            if not coalesce((r ->> 'ok')::boolean, false) then
                raise exception 'POS edit refused' using errcode = 'PX001';
            end if;
        exception when sqlstate 'PX001' then
            return r;
        end;
    else
        perform set_config('app.pos_bill', 'on', true);
        r := public.save_voucher(c, 4101, bill, suspend_);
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
    -- A suspended bill earns no points (nor uses any) until it is approved.
    if customer <> walk and s.fpointsper > 0 and not suspend_ then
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
            'confirmNegativeStock', false), suspend_);
        if not coalesce((rr ->> 'ok')::boolean, false) then
            raise exception 'The % receipt was not saved: %', upper(mode_),
                coalesce(rr ->> 'message', (select string_agg(value, ' ') from jsonb_each_text(coalesce(rr -> 'errors', '{}')))) using errcode = 'P0001';
        end if;
        insert into public.fl_pospayment (company_id, fmasterid, fhid, fdate, fmode, famount, faccount, freceipt, fref, fcustomer, fuser)
        values (c, null, hid, v_date, mode_, amt, acc, (rr ->> 'id')::integer, left(coalesce(p ->> 'ref', ''), 60), customer, coalesce(me.user_id, 0));
    end loop;
    perform set_config('app.pos_receipts', 'off', true);

    if not suspend_ and (earned > 0 or redeem > 0) then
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
        'due', credit, 'earned', earned, 'points', case when customer = walk then null else app.pos_points(c, customer) end, 'edited', edit_id > 0, 'suspended', suspend_);
end
$$;

-- As 20261216000100_pos.sql, deleting only the receipts still there.
create or replace function public.delete_pos_bill(p_company_id uuid, p_id integer)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c   uuid := app.require_company(p_company_id);
    rec record;
    r   jsonb;
begin
    if not app.has_right(c, 'Pos', 'delete') then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to delete POS bills.');
    end if;
    perform set_config('app.pos_receipts', 'on', true);
    -- Receipts deleted already (Entries › Receipt) are left out.
    for rec in select p.freceipt from public.fl_pospayment p where p.company_id = c and p.fhid = p_id and p.freceipt > 0
               and exists (select 1 from public.fl_header h where h.company_id = c and h.hid = p.freceipt and h.vind = 701) loop
        r := public.delete_voucher(c, 701, rec.freceipt);
        if not coalesce((r ->> 'ok')::boolean, false) then
            raise exception 'A receipt of the bill could not be deleted: %', coalesce(r ->> 'message', r::text) using errcode = 'P0001';
        end if;
    end loop;
    perform set_config('app.pos_receipts', 'off', true);
    delete from public.fl_pospayment where company_id = c and fhid = p_id;
    delete from public.fl_pospoints where company_id = c and fhid = p_id;
    perform set_config('app.pos_bill', 'on', true);
    return public.delete_voucher(c, 4101, p_id);
end
$$;

-- As 20270113000100_audit_log_pos_suspend.sql: such a bill opens without fedit; payments whose receipt is gone are left out.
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
    -- A bill whose receipt was deleted (Entries › Receipt) opens without Allow editing saved bills.
    if not s.fedit and not app.pos_receipts_deleted(c, p_id) then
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
        'status', coalesce((v ->> 'status')::integer, 0),
        'customer', case when customer = s.fwalkin or customer = 0 then null else (
            select jsonb_build_object('id', a.fmasterid, 'name', a.fname, 'mobile', coalesce(a.fmobile, ''),
                       'points', app.pos_points(c, customer)
                                 + coalesce((select sum(pt.fredeemed - pt.fearned) from public.fl_pospoints pt
                                             where pt.company_id = c and pt.fhid = p_id and pt.fcustomer = customer), 0))
            from public.fl_customermaster a where a.company_id = c and a.fmasterid = customer) end,
        'redeemed', coalesce((select sum(pt.fredeemed) from public.fl_pospoints pt where pt.company_id = c and pt.fhid = p_id), 0),
        'payments', coalesce((select jsonb_agg(jsonb_build_object('mode', x.fmode, 'amount', x.famount, 'ref', x.fref) order by x.fmasterid)
                              from public.fl_pospayment x where x.company_id = c and x.fhid = p_id
                                -- a payment whose receipt was deleted is chosen again
                                and (coalesce(x.freceipt, 0) <= 0 or exists (select 1 from public.fl_header h
                                                               where h.company_id = c and h.hid = x.freceipt and h.vind = 701))), '[]'));
end
$$;
