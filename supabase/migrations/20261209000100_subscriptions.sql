-- Subscriptions and the monthly transaction quota.
--
-- Plans (a month each): a 30-day free trial with full access, then Standard ₹250 (1,000 transactions a month),
-- Professional ₹850 (3,500), Enterprise ₹1,400 (6,000) or Unlimited ₹3,500. A transaction is a voucher made (a new
-- fl_header row); editing one does not count. The count starts again on the 1st of each month (the company's date).
--
-- Read-only: once the trial is over and no paid month is running, every insert, update or delete in the company's
-- tables is refused (a statement trigger on each fl_ table, so the app, the API and every save function are covered
-- alike); reading, reports, export and print go on. Over the plan's limit, a new voucher is refused (a row trigger on
-- fl_header). The financial year's roll-over and the year switch (fl_finacialyear, fl_companydetails) stay open so the
-- years can still be looked at. The platform administrator is never stopped.
--
-- Payment: the owner pays by UPI (the QR / link in the app, to the UPI ID set by the platform administrator) and
-- submits the UTR; the subscription waits in pending_verification until the administrator approves (a month of the
-- plan starts) or rejects it. The tables live in app_private: no API role reads or writes them; the functions below
-- are the only way in, each checking the caller.
--
-- Companies that exist when this runs get 30 days from now; a company made later gets 30 days from its creation.
-- Company creation, membership and isolation are unchanged.

create type app_private.plan_type as enum ('trial', 'standard', 'professional', 'enterprise', 'unlimited');
create type app_private.subscription_status as enum ('active', 'trial_expired', 'expired', 'pending_verification', 'cancelled');
create type app_private.payment_request_status as enum ('pending', 'approved', 'rejected');

create table app_private.subscription_plans (
    plan                       app_private.plan_type primary key,
    title                      text not null,
    monthly_price              numeric(10, 2) not null,
    monthly_transaction_limit  integer not null,   -- -1: unlimited
    sort                       smallint not null
);
insert into app_private.subscription_plans (plan, title, monthly_price, monthly_transaction_limit, sort) values
    ('trial', 'Free Trial', 0, -1, 0),
    ('standard', 'Standard', 250, 1000, 1),
    ('professional', 'Professional', 850, 3500, 2),
    ('enterprise', 'Enterprise', 1400, 6000, 3),
    ('unlimited', 'Unlimited', 3500, -1, 4);

create table app_private.subscriptions (
    company_id                 uuid primary key references public.companies (id) on delete cascade,
    plan_type                  app_private.plan_type not null default 'trial',
    status                     app_private.subscription_status not null default 'active',
    trial_ends_at              timestamptz not null,
    current_period_start       timestamptz,
    current_period_end         timestamptz,
    monthly_transaction_limit  integer not null default -1,   -- -1: unlimited
    current_month_usage        integer not null default 0,
    usage_month                date not null default date_trunc('month', now())::date,   -- the month current_month_usage counts
    updated_at                 timestamptz not null default now()
);

create table app_private.payment_requests (
    id            uuid primary key default gen_random_uuid(),
    company_id    uuid not null references public.companies (id) on delete cascade,
    plan_name     app_private.plan_type not null,
    amount        numeric(10, 2) not null,
    utr_number    text not null,
    status        app_private.payment_request_status not null default 'pending',
    submitted_by  uuid references auth.users (id) on delete set null,
    reviewed_by   uuid references auth.users (id) on delete set null,
    reviewed_at   timestamptz,
    note          text not null default '',
    created_at    timestamptz not null default now()
);
create index payment_requests_company_idx on app_private.payment_requests (company_id, created_at desc);
-- A UTR is used once (a rejected one may be entered again, corrected).
create unique index payment_requests_utr_idx on app_private.payment_requests (upper(utr_number)) where status <> 'rejected';

-- Where payments go: the platform administrator's UPI ID and the name shown with it.
create table app_private.platform_settings (
    key    text primary key,
    value  text not null default ''
);
insert into app_private.platform_settings (key, value) values ('upi_id', ''), ('upi_name', 'Manishee') on conflict do nothing;

alter table app_private.subscription_plans enable row level security;
alter table app_private.subscriptions enable row level security;
alter table app_private.payment_requests enable row level security;
alter table app_private.platform_settings enable row level security;
revoke all on app_private.subscription_plans, app_private.subscriptions, app_private.payment_requests, app_private.platform_settings
    from public, anon, authenticated;

-- The companies there are now: 30 days from today.
insert into app_private.subscriptions (company_id, trial_ends_at)
select c.id, greatest(c.created_at, now()) + interval '30 days' from public.companies c where not c.is_template
on conflict do nothing;

-- ---------------------------------------------------------------- the subscription of a company

-- The company's subscription, made on first use (a trial of 30 days from the company's creation), with its month's
-- count started again in a new month and its status brought up to date.
create or replace function app.subscription_of(p_company uuid)
returns app_private.subscriptions
language plpgsql
security definer
set search_path = ''
as $$
declare
    s      app_private.subscriptions;
    month_ date := date_trunc('month', coalesce(app.company_today(p_company), current_date))::date;
    next_  app_private.subscription_status;
begin
    select * into s from app_private.subscriptions where company_id = p_company;
    if not found then
        insert into app_private.subscriptions (company_id, trial_ends_at, usage_month)
        select c.id, c.created_at + interval '30 days', month_ from public.companies c where c.id = p_company
        on conflict (company_id) do nothing;
        select * into s from app_private.subscriptions where company_id = p_company;
    end if;
    if not found then
        return null;
    end if;
    if s.usage_month <> month_ then
        update app_private.subscriptions set current_month_usage = 0, usage_month = month_, updated_at = now()
        where company_id = p_company returning * into s;
    end if;
    next_ := app.subscription_status_now(s);
    if next_ <> s.status then
        update app_private.subscriptions set status = next_, updated_at = now() where company_id = p_company returning * into s;
    end if;
    return s;
end
$$;

-- What the status is at this moment: a trial or paid month that has run out becomes trial_expired / expired; a
-- payment waiting for the administrator keeps pending_verification.
create or replace function app.subscription_status_now(s app_private.subscriptions)
returns app_private.subscription_status
language sql
stable
set search_path = ''
as $$
    select case
        when s.status = 'cancelled' then 'cancelled'::app_private.subscription_status
        when exists (select 1 from app_private.payment_requests r where r.company_id = s.company_id and r.status = 'pending')
            then 'pending_verification'
        when s.plan_type <> 'trial' and s.current_period_end is not null and now() < s.current_period_end then 'active'
        when now() < s.trial_ends_at then 'active'
        when s.plan_type = 'trial' then 'trial_expired'
        else 'expired'
    end
$$;

-- Data may be entered while the trial runs, or a paid month runs (a renewal waiting for approval keeps it running).
create or replace function app.subscription_can_write(s app_private.subscriptions)
returns boolean
language sql
stable
set search_path = ''
as $$
    select s.status <> 'cancelled'
       and (now() < s.trial_ends_at
            or (s.plan_type <> 'trial' and s.current_period_end is not null and now() < s.current_period_end))
$$;

create or replace function app.read_only_message(s app_private.subscriptions)
returns text
language sql
stable
set search_path = ''
as $$
    select case
        when s.status = 'cancelled' then 'Your subscription has been cancelled. You are currently in Read-Only mode. Please upgrade your plan to resume data entry.'
        when s.plan_type = 'trial' then 'Your free trial has expired. You are currently in Read-Only mode. Please upgrade your plan to resume data entry.'
        else 'Your plan has expired. You are currently in Read-Only mode. Please renew your plan to resume data entry.'
    end
$$;

-- ---------------------------------------------------------------- the gates

-- Before any insert, update or delete in a company table: refused in read-only mode, with errcode MNRO1. Checked
-- once per transaction (a voucher save writes many rows).
create or replace function app.guard_company_write()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
declare
    c uuid;
    s app_private.subscriptions;
begin
    if auth.uid() is null or app.is_platform_admin() then
        return null;
    end if;
    c := app.current_company_id();
    if c is null or current_setting('app.write_checked', true) = c::text then
        return null;
    end if;
    s := app.subscription_of(c);
    if s.company_id is not null and not app.subscription_can_write(s) then
        raise exception '%', app.read_only_message(s) using errcode = 'MNRO1', hint = 'upgrade';
    end if;
    perform set_config('app.write_checked', c::text, true);
    return null;
end
$$;

-- A new voucher counts against the month's limit (errcode MNQ01 at the limit); the count goes up in the same
-- statement, so two saves at once cannot both take the last place.
create or replace function app.count_transaction()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
declare
    s     app_private.subscriptions;
    limit_ integer;
begin
    s := app.subscription_of(new.company_id);
    if s.company_id is null then
        return new;
    end if;
    -- The trial is unlimited; then the plan's limit.
    limit_ := case when now() < s.trial_ends_at then -1 else s.monthly_transaction_limit end;
    update app_private.subscriptions set current_month_usage = current_month_usage + 1, updated_at = now()
    where company_id = new.company_id and (limit_ < 0 or current_month_usage < limit_ or app.is_platform_admin());
    if not found then
        raise exception 'Monthly transaction limit reached (%/%). Please upgrade your plan to continue adding transactions.',
            s.current_month_usage, limit_ using errcode = 'MNQ01', hint = 'upgrade';
    end if;
    return new;
end
$$;

revoke all on function app.subscription_of(uuid), app.subscription_status_now(app_private.subscriptions),
    app.subscription_can_write(app_private.subscriptions), app.read_only_message(app_private.subscriptions),
    app.guard_company_write(), app.count_transaction() from public, anon, authenticated;

do $$
declare
    t record;
begin
    for t in
        select c.relname
        from pg_class c join pg_namespace n on n.oid = c.relnamespace
        where n.nspname = 'public' and c.relkind in ('r', 'p') and c.relname like 'fl\_%'
          and c.relname not in ('fl_finacialyear', 'fl_companydetails')
          and exists (select 1 from pg_attribute a where a.attrelid = c.oid and a.attname = 'company_id' and not a.attisdropped)
    loop
        execute format('drop trigger if exists subscription_guard on public.%I', t.relname);
        execute format('create trigger subscription_guard before insert or update or delete on public.%I for each statement execute function app.guard_company_write()',
            t.relname);
    end loop;
end
$$;

drop trigger if exists subscription_count on public.fl_header;
create trigger subscription_count before insert on public.fl_header for each row execute function app.count_transaction();

-- ---------------------------------------------------------------- the app's calls

-- The plans with their prices and limits, in order.
create or replace function app.subscription_plans_json()
returns jsonb
language sql
stable
security definer
set search_path = ''
as $$
    select coalesce(jsonb_agg(jsonb_build_object('plan', p.plan, 'title', p.title, 'price', p.monthly_price, 'limit', p.monthly_transaction_limit)
                              order by p.sort), '[]')
    from app_private.subscription_plans p where p.plan <> 'trial'
$$;

-- The company's subscription for the app: plan, status, the trial / paid month, the month's count, whether data may
-- be entered (and why not), a payment waiting or last turned down, the plans and where to pay.
create or replace function public.subscription_status(p_company_id uuid)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c       uuid := app.require_company(p_company_id);
    s       app_private.subscriptions := app.subscription_of(c);
    pending app_private.payment_requests;
    last_   app_private.payment_requests;
    admin_  boolean := app.is_platform_admin();
    can_    boolean;
    limit_  integer;
begin
    select * into pending from app_private.payment_requests where company_id = c and status = 'pending' order by created_at desc limit 1;
    select * into last_ from app_private.payment_requests where company_id = c and status <> 'pending' order by coalesce(reviewed_at, created_at) desc limit 1;
    can_ := admin_ or app.subscription_can_write(s);
    limit_ := case when now() < s.trial_ends_at then -1 else s.monthly_transaction_limit end;
    return jsonb_build_object(
        'plan', s.plan_type,
        'planTitle', (select p.title from app_private.subscription_plans p where p.plan = s.plan_type),
        'status', s.status,
        'trialEndsAt', s.trial_ends_at,
        'periodStart', s.current_period_start,
        'periodEnd', s.current_period_end,
        'limit', limit_,
        'used', s.current_month_usage,
        'canWrite', can_,
        'exempt', admin_,
        'readOnlyMessage', case when can_ then null else app.read_only_message(s) end,
        'canPay', admin_ or app.current_company_role() in ('owner', 'admin'),
        'pending', case when pending.id is null then null else jsonb_build_object(
            'id', pending.id, 'plan', pending.plan_name, 'amount', pending.amount, 'utr', pending.utr_number, 'createdAt', pending.created_at) end,
        'last', case when last_.id is null then null else jsonb_build_object(
            'plan', last_.plan_name, 'amount', last_.amount, 'utr', last_.utr_number, 'status', last_.status, 'note', last_.note,
            'reviewedAt', last_.reviewed_at) end,
        'plans', app.subscription_plans_json(),
        'upiId', (select value from app_private.platform_settings where key = 'upi_id'),
        'upiName', (select value from app_private.platform_settings where key = 'upi_name')
    );
end
$$;

-- The owner (or an admin) of the company sends the UTR of a UPI payment for a plan: it waits for the platform
-- administrator, who is told by the bell. Returns {ok: true, id} or {ok: false, errors / message}.
create or replace function public.submit_payment(p_company_id uuid, p_plan text, p_utr text)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c      uuid := app.require_company(p_company_id);
    plan_  app_private.subscription_plans;
    utr    text := upper(regexp_replace(coalesce(p_utr, ''), '\s', '', 'g'));
    id_    uuid;
begin
    if not (app.is_platform_admin() or app.current_company_role() in ('owner', 'admin')) then
        return jsonb_build_object('ok', false, 'message', 'Only the company''s owner or an admin can pay for a plan.');
    end if;
    select * into plan_ from app_private.subscription_plans where plan::text = p_plan and plan <> 'trial';
    if plan_.plan is null then
        return jsonb_build_object('ok', false, 'message', 'Choose a plan.');
    end if;
    if utr !~ '^[A-Z0-9]{6,35}$' then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('utr', 'Enter the UPI transaction reference (UTR), as your payment app shows it.'));
    end if;
    if exists (select 1 from app_private.payment_requests where company_id = c and status = 'pending') then
        return jsonb_build_object('ok', false, 'message', 'A payment is already waiting for verification.');
    end if;
    if exists (select 1 from app_private.payment_requests where upper(utr_number) = utr and status <> 'rejected') then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('utr', 'This reference has already been submitted.'));
    end if;
    perform app.subscription_of(c);
    insert into app_private.payment_requests (company_id, plan_name, amount, utr_number, submitted_by)
    values (c, plan_.plan, plan_.monthly_price, utr, auth.uid()) returning id into id_;
    update app_private.subscriptions set status = 'pending_verification', updated_at = now() where company_id = c;
    begin
        insert into public.admin_notifications (kind, company_id, company_name, owner_email)
        values ('payment_request', c, coalesce((select name from public.companies where id = c), '') || ' · ' || plan_.title || ' ₹' || plan_.monthly_price,
                coalesce((select email from auth.users where id = auth.uid()), ''));
    exception when others then
        null;   -- the notice must never stop the payment
    end;
    return jsonb_build_object('ok', true, 'id', id_);
end
$$;

-- ---------------------------------------------------------------- the platform administrator

create or replace function app.require_platform_admin()
returns void
language plpgsql
stable
set search_path = ''
as $$
begin
    if not app.is_platform_admin() then
        raise exception 'Only the platform administrator can do this.' using errcode = '42501';
    end if;
end
$$;

-- Payments waiting ('pending'), or every one ('all'), the newest first.
create or replace function public.admin_payment_requests(p_status text default 'pending')
returns table (id uuid, company_id uuid, company_name text, plan text, plan_title text, amount numeric, utr text, status text,
               submitted_by text, created_at timestamptz, reviewed_at timestamptz, note text)
language plpgsql
security definer
set search_path = ''
as $$
begin
    perform app.require_platform_admin();
    return query
    select r.id, r.company_id, coalesce(c.name, ''), r.plan_name::text, p.title, r.amount, r.utr_number, r.status::text,
           coalesce(u.email, '')::text, r.created_at, r.reviewed_at, r.note
    from app_private.payment_requests r
    join app_private.subscription_plans p on p.plan = r.plan_name
    left join public.companies c on c.id = r.company_id
    left join auth.users u on u.id = r.submitted_by
    where p_status = 'all' or r.status::text = p_status
    order by r.created_at desc
    limit 200;
end
$$;

-- Approve: a month of the plan starts (after the trial or a paid month still running, so no day is lost) and its
-- limit applies. Reject: the request is closed with the note and the company is back where it was.
create or replace function public.admin_review_payment(p_id uuid, p_approve boolean, p_note text default '')
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    r      app_private.payment_requests;
    s      app_private.subscriptions;
    plan_  app_private.subscription_plans;
    start_ timestamptz;
begin
    perform app.require_platform_admin();
    select * into r from app_private.payment_requests where id = p_id for update;
    if r.id is null then
        return jsonb_build_object('ok', false, 'message', 'Payment not found.');
    end if;
    if r.status <> 'pending' then
        return jsonb_build_object('ok', false, 'message', 'This payment has already been ' || r.status || '.');
    end if;
    update app_private.payment_requests set status = case when p_approve then 'approved' else 'rejected' end::app_private.payment_request_status,
        reviewed_by = auth.uid(), reviewed_at = now(), note = btrim(coalesce(p_note, ''))
    where id = p_id;
    s := app.subscription_of(r.company_id);
    if p_approve then
        select * into plan_ from app_private.subscription_plans where plan = r.plan_name;
        start_ := greatest(now(), s.trial_ends_at,
                           case when s.plan_type <> 'trial' and s.current_period_end > now() then s.current_period_end end);
        update app_private.subscriptions set plan_type = plan_.plan, monthly_transaction_limit = plan_.monthly_transaction_limit,
            current_period_start = start_, current_period_end = start_ + interval '1 month', updated_at = now()
        where company_id = r.company_id;
    end if;
    perform app.subscription_of(r.company_id);   -- the status, now that the request is closed
    return jsonb_build_object('ok', true);
end
$$;

-- Where payments go: the UPI ID (name@bank) and the payee name the payment apps show.
create or replace function public.admin_set_payment_details(p_upi_id text, p_upi_name text)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    upi  text := lower(btrim(coalesce(p_upi_id, '')));
    name_ text := btrim(coalesce(p_upi_name, ''));
begin
    perform app.require_platform_admin();
    if length(upi) > 255 or upi !~ '^[a-z0-9._-]{2,}@[a-z][a-z0-9.-]{1,63}$' then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('upiId', 'Enter a UPI ID like name@bank.'));
    end if;
    if name_ = '' then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('upiName', 'Enter the name payers see.'));
    end if;
    insert into app_private.platform_settings (key, value) values ('upi_id', upi), ('upi_name', name_)
    on conflict (key) do update set value = excluded.value;
    return jsonb_build_object('ok', true);
end
$$;

revoke all on function app.subscription_plans_json(), app.require_platform_admin(), public.subscription_status(uuid), public.submit_payment(uuid, text, text),
    public.admin_payment_requests(text), public.admin_review_payment(uuid, boolean, text), public.admin_set_payment_details(text, text)
    from public, anon;
grant execute on function public.subscription_status(uuid), public.submit_payment(uuid, text, text), public.admin_payment_requests(text),
    public.admin_review_payment(uuid, boolean, text), public.admin_set_payment_details(text, text) to authenticated;
