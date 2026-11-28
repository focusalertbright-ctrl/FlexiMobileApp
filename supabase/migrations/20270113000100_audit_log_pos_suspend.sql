-- Audit Report (owners and admins): when everything happened in the company, and who did it.
--   Masters and Settings: every add, change and delete of the tables below (a change names the fields changed).
--   Transactions: every voucher added, changed (edited, suspended, approved) and deleted (fl_header), POS's too.
--   Reports: each report the app opens (log_report_view), with its period.
-- Written by triggers, so the web app's and the desktop sync's changes are logged as the app's are; the service role
-- (migrations, background jobs) is not logged. Rows live in app_private.audit_log (no API role reads it); the app reads
-- them with report_audit. One save writes one row per record (a voucher added then updated in the same save: one
-- "Added"); a save that touches many rows of one table (a company made from the template) keeps 5 and counts the rest.
--
-- And POS suspend / approve (below).

create table if not exists app_private.audit_log (
    id          bigint generated always as identity primary key,
    company_id  uuid not null references public.companies (id) on delete cascade,
    at          timestamptz not null default now(),
    txid        bigint not null default txid_current(),
    user_id     uuid default auth.uid(),
    user_label  text not null default '',
    area        text not null check (area in ('Masters', 'Transactions', 'Reports', 'Settings')),
    action      text not null,               -- Added, Changed, Deleted, Viewed
    item        text not null,               -- Account Master, Sales Invoice, Trial Balance, POS Settings...
    record      text not null default '',    -- its name / number
    record_key  text not null default '',    -- table:id, one row per record and save
    detail      text not null default '',
    more        integer not null default 0   -- rows of the same save left out
);
create index if not exists audit_log_company_at_idx on app_private.audit_log (company_id, at desc);
create index if not exists audit_log_company_txid_idx on app_private.audit_log (company_id, txid);

-- Who: the user's name in the company (a staff user, the owner's user 1), else their sign-in e-mail.
create or replace function app.audit_user_label(p_company uuid)
returns text
language sql
stable
security definer
set search_path = ''
as $$
    select coalesce(
        (select nullif(btrim(u.fname), '') from public.fl_user u where u.company_id = p_company and u.auth_user_id = auth.uid() limit 1),
        (select email from auth.users where id = auth.uid()),
        '')
$$;

create or replace function app.audit_write(p_company uuid, p_area text, p_action text, p_item text, p_record text, p_key text, p_detail text)
returns void
language plpgsql
security definer
set search_path = ''
as $$
declare
    n     integer;
    last_ bigint;
begin
    if p_company is null or auth.uid() is null then
        return;
    end if;
    -- One row per record and save: an add then its update stays "Added"; a delete in the same save wins.
    if p_key <> '' and exists (select 1 from app_private.audit_log where company_id = p_company and txid = txid_current() and record_key = p_key) then
        if p_action = 'Deleted' then
            update app_private.audit_log set action = 'Deleted' where company_id = p_company and txid = txid_current() and record_key = p_key;
        end if;
        return;
    end if;
    select count(*), max(id) into n, last_ from app_private.audit_log
    where company_id = p_company and txid = txid_current() and item = p_item and action = p_action;
    if n >= 5 then
        update app_private.audit_log set more = more + 1 where id = last_;
        return;
    end if;
    insert into app_private.audit_log (company_id, user_label, area, action, item, record, record_key, detail)
    values (p_company, app.audit_user_label(p_company), p_area, p_action, p_item, left(coalesce(p_record, ''), 200), coalesce(p_key, ''),
            left(coalesce(p_detail, ''), 500));
end
$$;
revoke all on function app.audit_user_label(uuid), app.audit_write(uuid, text, text, text, text, text, text) from public, anon, authenticated;

-- A master or setting row: TG_ARGV[0] the area, TG_ARGV[1] what it is. A change names the fields that changed (the
-- last-edit stamps left out); a change that changes nothing is not logged. Never stops the save it logs.
create or replace function app.audit_row()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
declare
    j       jsonb := to_jsonb(case when tg_op = 'DELETE' then old else new end);
    o       jsonb;
    changed text;
    rec     text;
begin
    if auth.uid() is null then
        return null;
    end if;
    if tg_op = 'UPDATE' then
        o := to_jsonb(old);
        select string_agg(regexp_replace(e.key, '^f', ''), ', ' order by e.key) into changed
        from jsonb_each(j) e
        where e.key not in ('flasteditdt', 'flastedittime', 'fuser', 'lasteditdate', 'lastedittime', 'fuserid', 'frole', 'fseqid',
                            'fcreationdt', 'fcreationtime', 'company_id')
          and (o -> e.key) is distinct from e.value;
        if changed is null then
            return null;
        end if;
    end if;
    rec := coalesce(nullif(btrim(j ->> 'fname'), ''), nullif(btrim(j ->> 'fusername'), ''), nullif(btrim(j ->> 'fcode'), ''),
                    nullif(btrim(j ->> 'fvoucherno'), ''), '');
    perform app.audit_write((j ->> 'company_id')::uuid, tg_argv[0],
        case tg_op when 'INSERT' then 'Added' when 'UPDATE' then 'Changed' else 'Deleted' end, tg_argv[1], rec,
        tg_table_name || ':' || coalesce(j ->> 'fmasterid', j ->> 'froleid', j ->> 'id', rec),
        case when tg_op = 'UPDATE' then 'Changed: ' || changed else '' end);
    return null;
exception when others then
    return null;
end
$$;
revoke all on function app.audit_row() from public, anon, authenticated;

-- A voucher (its header): Added / Changed / Deleted, its type and number; "Suspended" / "Approved" from the save
-- (app.audit_note), "from a POS bill" for POS's receipts.
create or replace function app.audit_voucher()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
declare
    j    jsonb := to_jsonb(case when tg_op = 'DELETE' then old else new end);
    vind integer := (j ->> 'vind')::integer;
begin
    if auth.uid() is null then
        return null;
    end if;
    perform app.audit_write((j ->> 'company_id')::uuid, 'Transactions',
        case tg_op when 'INSERT' then 'Added' when 'UPDATE' then 'Changed' else 'Deleted' end,
        coalesce((select d.title from app.voucher_definitions d where d.vindex = vind), 'Voucher ' || vind),
        coalesce(j ->> 'vno', ''), 'fl_header:' || (j ->> 'hid'),
        concat_ws(' · ', nullif(current_setting('app.audit_note', true), ''),
                  case when vind = 701 and current_setting('app.pos_receipts', true) = 'on' then 'from a POS bill' end));
    return null;
exception when others then
    return null;
end
$$;
revoke all on function app.audit_voucher() from public, anon, authenticated;

drop trigger if exists fl_header_audit on public.fl_header;
create trigger fl_header_audit after insert or update or delete on public.fl_header for each row execute function app.audit_voucher();

-- The masters and settings the app (and the web) change, by what the user calls them.
do $$
declare
    t record;
begin
    for t in select * from (values
        ('fl_customermaster', 'Masters', 'Account Master'),
        ('fl_productmaster', 'Masters', 'Product Master'),
        ('fl_productcategory', 'Masters', 'Product Category'),
        ('fl_unitsmaster', 'Masters', 'Unit Master'),
        ('fl_unitconversion', 'Masters', 'Unit Conversion'),
        ('fl_ratemaster', 'Masters', 'Rate Master'),
        ('fl_taxmaster', 'Masters', 'Tax Master'),
        ('fl_city', 'Masters', 'City Master'),
        ('fl_state', 'Masters', 'State Master'),
        ('fl_country', 'Masters', 'Country Master'),
        ('fl_paymentterms', 'Masters', 'Payment Terms'),
        ('fl_bankmaster', 'Masters', 'Bank Master'),
        ('fl_currency', 'Masters', 'Currency Master'),
        ('fl_warehouse', 'Masters', 'Warehouse Master'),
        ('fl_costcentermaster', 'Masters', 'Cost Center Master'),
        ('fl_shiptomaster', 'Masters', 'Ship To Master'),
        ('fl_remainder', 'Masters', 'Reminder'),
        ('fl_companydetails', 'Settings', 'Company details'),
        ('fl_possettings', 'Settings', 'POS Settings'),
        ('fl_inventorysettings', 'Settings', 'Inventory Settings'),
        ('fl_financialyearsetting', 'Settings', 'Numbering (Financial Year Setting)'),
        ('fl_finacialyear', 'Settings', 'Financial Year'),
        ('fl_user', 'Settings', 'Users'),
        ('fl_role', 'Settings', 'Roles & rights'),
        ('fl_transactionsettings', 'Settings', 'Transaction Settings'),
        ('fl_salesinvoicetransactionsettings', 'Settings', 'Transaction Settings (columns)'),
        ('fl_salesinvoicefootersettings', 'Settings', 'Transaction Settings (footer)'),
        ('fl_vouchertypes', 'Settings', 'Voucher Types'),
        ('fl_settings', 'Settings', 'Settings'),
        ('fl_printsettings', 'Settings', 'Print Settings'),
        ('fl_mastersettings', 'Settings', 'Master Settings')
    ) v (table_name, area, item) loop
        continue when to_regclass('public.' || t.table_name) is null;
        execute format('drop trigger if exists %I on public.%I', t.table_name || '_audit', t.table_name);
        execute format('create trigger %I after insert or update or delete on public.%I for each row execute function app.audit_row(%L, %L)',
                       t.table_name || '_audit', t.table_name, t.area, t.item);
    end loop;
end
$$;

-- The app opened a report: [p_report] for [p_detail] (its period). The same report and period by the same user within
-- 2 minutes (a refresh, a filter changed back) is one view.
create or replace function public.log_report_view(p_company_id uuid, p_report text, p_detail text default '')
returns void
language plpgsql
security definer
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if exists (select 1 from app_private.audit_log where company_id = c and area = 'Reports' and user_id = auth.uid()
               and item = left(coalesce(p_report, ''), 120) and detail = left(coalesce(p_detail, ''), 500) and at > now() - interval '2 minutes') then
        return;
    end if;
    insert into app_private.audit_log (company_id, user_label, area, action, item, detail)
    values (c, app.audit_user_label(c), 'Reports', 'Viewed', left(coalesce(p_report, ''), 120), left(coalesce(p_detail, ''), 500));
end
$$;
revoke all on function public.log_report_view(uuid, text, text) from public, anon;
grant execute on function public.log_report_view(uuid, text, text) to authenticated;

-- The Audit Report: a period (the company's days), one area or all; newest first, at most 5,000 rows. Owners and admins.
create or replace function public.report_audit(p_company_id uuid, p_from date, p_to date, p_area text default '')
returns table (at timestamp, user_label text, area text, action text, item text, record text, detail text, more integer)
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    c  uuid := app.require_company(p_company_id);
    tz text := coalesce((select time_zone from public.companies where id = c), 'Asia/Kolkata');
begin
    if not app.can_manage_users() then
        raise exception 'You don''t have rights to the Audit Report.' using errcode = '42501';
    end if;
    return query
    select (a.at at time zone tz)::timestamp, a.user_label, a.area, a.action, a.item, a.record, a.detail, a.more
    from app_private.audit_log a
    where a.company_id = c
      and a.at >= (p_from::timestamp at time zone tz) and a.at < ((p_to + 1)::timestamp at time zone tz)
      and (coalesce(p_area, '') = '' or a.area = p_area)
    order by a.at desc, a.id desc
    limit 5000;
end
$$;
revoke all on function public.report_audit(uuid, date, date, text) from public, anon;
grant execute on function public.report_audit(uuid, date, date, text) to authenticated;

-- ================================================================ POS: suspend and approve
--
-- A POS bill saved suspended (the payment sheet's Suspend, the POS Suspend right): the bill and its receipts are
-- saved suspended (out of the accounts, as any suspended voucher) and it earns no points; it cannot use points either.
-- approve_pos_bill puts it in the accounts: its receipts are made again unsuspended from its payments and it earns
-- its points (the POS Edit right; POS Settings › Allow editing saved bills is not needed).

-- As 20270111000100_pos_back_date_and_edit.sql, with Suspend for the receipts of a POS bill.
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
    if p_module = 'Receipt' and p_action in ('add', 'allowusercontrol', 'delete', 'suspend') and current_setting('app.pos_receipts', true) = 'on' then
        return app.has_right(p_company, 'Pos', case when p_action in ('delete', 'suspend') then p_action else 'add' end);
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

-- As 20270111000100_pos_back_date_and_edit.sql, with input.suspend (save suspended) and input.approve (a suspended
-- bill saved over unsuspended); the audit note.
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
        if not approve_ and not s.fedit then
            return jsonb_build_object('ok', false, 'message', 'Editing saved POS bills is off in POS Settings.');
        end if;
        if not app.has_right(c, 'Pos', 'edit') then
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

-- Approves a suspended POS bill: saved over as it is, unsuspended, with its own payments; it earns its points.
create or replace function public.approve_pos_bill(p_company_id uuid, p_id integer)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c    uuid := app.require_company(p_company_id);
    v    jsonb := public.voucher_input(c, 4101, p_id);
    pays jsonb;
begin
    if v is null then
        return jsonb_build_object('ok', false, 'message', 'POS bill not found. It may have been deleted.');
    end if;
    if coalesce((v ->> 'status')::integer, 0) <> 1 then
        return jsonb_build_object('ok', false, 'message', 'This POS bill is not suspended.');
    end if;
    select coalesce(jsonb_agg(jsonb_build_object('mode', x.fmode, 'amount', x.famount, 'ref', x.fref) order by x.fmasterid), '[]') into pays
    from public.fl_pospayment x where x.company_id = c and x.fhid = p_id;
    return public.save_pos_bill(c, jsonb_build_object('bill', (v -> 'input') || jsonb_build_object('confirmNegativeStock', true),
                                                     'payments', pays, 'redeemPoints', 0, 'approve', true));
end
$$;

revoke all on function public.approve_pos_bill(uuid, integer) from public, anon;
grant execute on function public.approve_pos_bill(uuid, integer) to authenticated;

-- As 20270111000100_pos_back_date_and_edit.sql, with the bill's status.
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
        'status', coalesce((v ->> 'status')::integer, 0),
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

-- As 20261220000100_pos_discounts.sql, with each bill's status (1: suspended).
drop function if exists public.report_pos_bills(uuid, date, date);
create or replace function public.report_pos_bills(p_company_id uuid, p_from date, p_to date)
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

revoke all on function public.report_pos_bills(uuid, date, date) from public, anon;
grant execute on function public.report_pos_bills(uuid, date, date) to authenticated;

-- As 20261224000100_idempotent_saves.sql, with the audit note.
create or replace function public.save_voucher_once(p_company_id uuid, p_type integer, p_input jsonb, p_suspend boolean default false,
    p_request_id uuid default null)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    prev  jsonb;
    input jsonb := coalesce(p_input, '{}');
    hash_ text := md5((input - 'confirmNegativeStock')::text || '/' || p_type || '/' || coalesce(p_suspend, false)::text);
    r     jsonb;
begin
    -- What the audit log says: saved suspended, or a suspended voucher saved (approved).
    perform set_config('app.audit_note', case
        when coalesce(p_suspend, false) then 'Suspended'
        when coalesce((input ->> 'id')::integer, 0) > 0 and exists (
            select 1 from public.fl_data d where d.company_id = p_company_id and d.fhid = (input ->> 'id')::integer and d.fvchindex = p_type
              and d.fsuspendflg = 1) then 'Approved'
        else '' end, true);
    if p_request_id is null then
        return public.save_voucher(p_company_id, p_type, input, p_suspend);
    end if;
    prev := app.request_answer(p_company_id, 'voucher', p_request_id);
    if prev is not null then
        if prev ->> 'hash' = hash_ then
            return (prev -> 'result') || jsonb_build_object('repeated', true);
        end if;
        -- Saved before, then changed: an edit of the voucher it made.
        input := input || jsonb_build_object('id', (prev -> 'result' ->> 'id')::integer);
    end if;
    r := public.save_voucher(p_company_id, p_type, input, p_suspend);
    if coalesce((r ->> 'ok')::boolean, false) then
        perform app.remember_answer(p_company_id, 'voucher', p_request_id, hash_, r);
    end if;
    return r;
end
$$;
