-- Yearly billing: every plan may be paid for a year at a time, 10% off twelve months (Standard ₹2,700, Professional
-- ₹9,180, Enterprise ₹15,120, Unlimited ₹37,800). The plan's limit stays a month's limit: it starts again on the 1st
-- of each month, whether the plan is paid monthly or yearly.
--
-- The dates. Each approved payment keeps the period it bought (period_start / period_end on the payment), worked out
-- in India's time: a month or a year from its start (Jan 31 + 1 month = Feb 28; Feb 29 + 1 year = Feb 28). A period
-- starts when the trial ends, or when the last period already bought ends, else on approval: no day paid for is lost,
-- and a plan bought ahead (a renewal, an upgrade, a switch to yearly) takes over only when the one before ends. The
-- subscription (plan, limit, cycle, period) follows the payment whose period is running now (app.subscription_of).

alter table app_private.subscription_plans add column if not exists yearly_price numeric(10, 2);
update app_private.subscription_plans set yearly_price = round(monthly_price * 12 * 0.9) where yearly_price is null;
alter table app_private.subscription_plans alter column yearly_price set not null;

alter table app_private.payment_requests add column if not exists billing_cycle text not null default 'monthly';
alter table app_private.payment_requests drop constraint if exists payment_requests_billing_cycle_check;
alter table app_private.payment_requests add constraint payment_requests_billing_cycle_check check (billing_cycle in ('monthly', 'yearly'));

alter table app_private.subscriptions add column if not exists billing_cycle text not null default 'monthly';

-- The end of a period that starts at p_start: a month or a year on, in India's time.
create or replace function app.plan_period_end(p_start timestamptz, p_cycle text)
returns timestamptz
language sql
immutable
set search_path = ''
as $$
    select ((p_start at time zone 'Asia/Kolkata') + case when p_cycle = 'yearly' then interval '1 year' else interval '1 month' end)
           at time zone 'Asia/Kolkata'
$$;

-- What a plan costs for a cycle.
create or replace function app.plan_price(p app_private.subscription_plans, p_cycle text)
returns numeric
language sql
immutable
set search_path = ''
as $$
    select case when p_cycle = 'yearly' then p.yearly_price else p.monthly_price end
$$;

-- The last day paid for: the end of the last approved period (null when none).
create or replace function app.paid_until(p_company uuid)
returns timestamptz
language sql
stable
security definer
set search_path = ''
as $$
    select max(r.period_end) from app_private.payment_requests r where r.company_id = p_company and r.status = 'approved'
$$;

-- As 20261209000100_subscriptions.sql; and the plan, its limit, the cycle and the period are those of the approved
-- payment whose period is running now, else of the last one that ended (expired); a trial with only a period bought
-- ahead stays the trial.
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
    cur    app_private.payment_requests;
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
    select * into cur from app_private.payment_requests r
    where r.company_id = p_company and r.status = 'approved' and r.period_start <= now() and now() < r.period_end
    order by r.period_start desc limit 1;
    if cur.id is null then
        select * into cur from app_private.payment_requests r
        where r.company_id = p_company and r.status = 'approved' and r.period_end <= now()
        order by r.period_end desc limit 1;
    end if;
    if cur.id is not null and (s.plan_type, s.billing_cycle, s.current_period_start, s.current_period_end)
                              is distinct from (cur.plan_name, cur.billing_cycle, cur.period_start, cur.period_end) then
        update app_private.subscriptions set plan_type = cur.plan_name, billing_cycle = cur.billing_cycle,
            monthly_transaction_limit = (select p.monthly_transaction_limit from app_private.subscription_plans p where p.plan = cur.plan_name),
            current_period_start = cur.period_start, current_period_end = cur.period_end, updated_at = now()
        where company_id = p_company returning * into s;
    end if;
    next_ := app.subscription_status_now(s);
    if next_ <> s.status then
        update app_private.subscriptions set status = next_, updated_at = now() where company_id = p_company returning * into s;
    end if;
    return s;
end
$$;

-- The plans with their monthly and yearly prices and their limits, in order.
create or replace function app.subscription_plans_json()
returns jsonb
language sql
stable
security definer
set search_path = ''
as $$
    select coalesce(jsonb_agg(jsonb_build_object('plan', p.plan, 'title', p.title, 'price', p.monthly_price, 'yearlyPrice', p.yearly_price,
                                                 'limit', p.monthly_transaction_limit)
                              order by p.sort), '[]')
    from app_private.subscription_plans p where p.plan <> 'trial'
$$;

-- As 20261209000100_subscriptions.sql, with the cycle, the day paid until and a period bought ahead.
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
    ahead   app_private.payment_requests;
    admin_  boolean := app.is_platform_admin();
    can_    boolean;
    limit_  integer;
begin
    select * into pending from app_private.payment_requests where company_id = c and status = 'pending' order by created_at desc limit 1;
    select * into last_ from app_private.payment_requests where company_id = c and status <> 'pending' order by coalesce(reviewed_at, created_at) desc limit 1;
    select * into ahead from app_private.payment_requests where company_id = c and status = 'approved' and period_start > now() order by period_start limit 1;
    can_ := admin_ or app.subscription_can_write(s);
    limit_ := case when now() < s.trial_ends_at then -1 else s.monthly_transaction_limit end;
    return jsonb_build_object(
        'plan', s.plan_type,
        'planTitle', (select p.title from app_private.subscription_plans p where p.plan = s.plan_type),
        'cycle', s.billing_cycle,
        'status', s.status,
        'trialEndsAt', s.trial_ends_at,
        'periodStart', s.current_period_start,
        'periodEnd', s.current_period_end,
        'paidUntil', app.paid_until(c),
        'limit', limit_,
        'used', s.current_month_usage,
        'canWrite', can_,
        'exempt', admin_,
        'readOnlyMessage', case when can_ then null else app.read_only_message(s) end,
        'canPay', admin_ or app.current_company_role() in ('owner', 'admin'),
        'pending', case when pending.id is null then null else jsonb_build_object(
            'id', pending.id, 'plan', pending.plan_name, 'cycle', pending.billing_cycle, 'amount', pending.amount, 'utr', pending.utr_number,
            'createdAt', pending.created_at) end,
        'last', case when last_.id is null then null else jsonb_build_object(
            'plan', last_.plan_name, 'cycle', last_.billing_cycle, 'amount', last_.amount, 'utr', last_.utr_number, 'status', last_.status,
            'note', last_.note, 'reviewedAt', last_.reviewed_at) end,
        'next', case when ahead.id is null then null else jsonb_build_object(
            'plan', ahead.plan_name, 'planTitle', (select p.title from app_private.subscription_plans p where p.plan = ahead.plan_name),
            'cycle', ahead.billing_cycle, 'start', ahead.period_start, 'end', ahead.period_end) end,
        'plans', app.subscription_plans_json(),
        'upiId', (select value from app_private.platform_settings where key = 'upi_id'),
        'upiName', (select value from app_private.platform_settings where key = 'upi_name')
    );
end
$$;

drop function if exists public.submit_payment(uuid, text, text, text);

-- As 20261213000100_payment_report_details.sql, with the billing cycle (monthly unless given: an older app sends none)
-- and its price.
create or replace function public.submit_payment(p_company_id uuid, p_plan text, p_utr text, p_app_version text default '', p_cycle text default 'monthly')
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c      uuid := app.require_company(p_company_id);
    plan_  app_private.subscription_plans;
    utr    text := upper(regexp_replace(coalesce(p_utr, ''), '\s', '', 'g'));
    cycle_ text := coalesce(nullif(btrim(p_cycle), ''), 'monthly');
    id_    uuid;
begin
    if not (app.is_platform_admin() or app.current_company_role() in ('owner', 'admin')) then
        return jsonb_build_object('ok', false, 'message', 'Only the company''s owner or an admin can pay for a plan.');
    end if;
    select * into plan_ from app_private.subscription_plans where plan::text = p_plan and plan <> 'trial';
    if plan_.plan is null then
        return jsonb_build_object('ok', false, 'message', 'Choose a plan.');
    end if;
    if cycle_ not in ('monthly', 'yearly') then
        return jsonb_build_object('ok', false, 'message', 'Choose monthly or yearly billing.');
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
    insert into app_private.payment_requests (company_id, plan_name, billing_cycle, amount, utr_number, submitted_by, payee_name, payee_upi, app_version)
    values (c, plan_.plan, cycle_, app.plan_price(plan_, cycle_), utr, auth.uid(),
            coalesce((select value from app_private.platform_settings where key = 'upi_name'), ''),
            coalesce((select value from app_private.platform_settings where key = 'upi_id'), ''),
            left(btrim(coalesce(p_app_version, '')), 30))
    returning id into id_;
    update app_private.subscriptions set status = 'pending_verification', updated_at = now() where company_id = c;
    begin
        insert into public.admin_notifications (kind, company_id, company_name, owner_email)
        values ('payment_request', c, coalesce((select name from public.companies where id = c), '') || ' · ' || plan_.title
                    || case when cycle_ = 'yearly' then ' (Yearly)' else ' (Monthly)' end || ' ₹' || app.plan_price(plan_, cycle_),
                coalesce((select email from auth.users where id = auth.uid()), ''));
    exception when others then
        null;   -- the notice must never stop the payment
    end;
    return jsonb_build_object('ok', true, 'id', id_);
end
$$;

revoke all on function public.submit_payment(uuid, text, text, text, text) from public, anon;
grant execute on function public.submit_payment(uuid, text, text, text, text) to authenticated;

-- Approve: the payment's period (a month or a year) starts when the trial or the last period bought ends, else now;
-- the subscription takes it up when it starts. Reject: the request is closed with the note.
create or replace function public.admin_review_payment(p_id uuid, p_approve boolean, p_note text default '')
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    r      app_private.payment_requests;
    s      app_private.subscriptions;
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
    s := app.subscription_of(r.company_id);
    if p_approve then
        start_ := greatest(now(), s.trial_ends_at, app.paid_until(r.company_id));
        update app_private.payment_requests set status = 'approved', reviewed_by = auth.uid(), reviewed_at = now(), note = btrim(coalesce(p_note, '')),
            period_start = start_, period_end = app.plan_period_end(start_, r.billing_cycle)
        where id = p_id;
    else
        update app_private.payment_requests set status = 'rejected', reviewed_by = auth.uid(), reviewed_at = now(), note = btrim(coalesce(p_note, ''))
        where id = p_id;
    end if;
    perform app.subscription_of(r.company_id);   -- the plan and status, now that the request is closed
    return jsonb_build_object('ok', true);
end
$$;

revoke all on function app.plan_period_end(timestamptz, text), app.plan_price(app_private.subscription_plans, text), app.paid_until(uuid)
    from public, anon, authenticated;

-- As 20261209000100_subscriptions.sql, the plan title with its billing cycle.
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
    select r.id, r.company_id, coalesce(c.name, ''), r.plan_name::text, p.title || case when r.billing_cycle = 'yearly' then ' (Yearly)' else ' (Monthly)' end, r.amount, r.utr_number, r.status::text,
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

-- As 20261213000100_payment_report_details.sql, the plan with its billing cycle.
create or replace function public.admin_payment_report(p_from date, p_to date, p_status text default 'all')
returns table (id uuid, payment_no bigint, sent_at timestamptz, company_name text, payer_name text, payer_email text, company_gstin text,
               company_mobile text, company_email text, owner_email text, product text, plan text, app_version text, amount numeric,
               payee_name text, payee_upi text, utr text, status text, reviewed_at timestamptz, reviewed_by text, note text,
               period_start timestamptz, period_end timestamptz)
language plpgsql
stable
security definer
set search_path = ''
as $$
begin
    perform app.require_platform_admin();
    return query
    select r.id, r.payment_no, r.created_at, coalesce(c.name, '(deleted company)'),
           coalesce(nullif(btrim(pr.full_name), ''), c.name, ''), coalesce(sb.email, '')::text,
           coalesce(nullif(btrim(d.fgstin), ''), ''), coalesce(nullif(btrim(d.fmobile), ''), nullif(btrim(d.fphone), ''), ''),
           coalesce(btrim(d.femail), ''),
           coalesce((select u.email from public.company_users cu join auth.users u on u.id = cu.user_id
                     where cu.company_id = r.company_id and cu.role = 'owner' and cu.is_active order by cu.created_at limit 1), '')::text,
           r.product, p.title || case when r.billing_cycle = 'yearly' then ' (Yearly)' else ' (Monthly)' end, r.app_version, r.amount, r.payee_name, r.payee_upi, r.utr_number, r.status::text, r.reviewed_at,
           coalesce(rb.email, '')::text, r.note, r.period_start, r.period_end
    from app_private.payment_requests r
    join app_private.subscription_plans p on p.plan = r.plan_name
    left join public.companies c on c.id = r.company_id
    left join public.fl_companydetails d on d.company_id = r.company_id and d.fmasterid = 1
    left join auth.users sb on sb.id = r.submitted_by
    left join public.profiles pr on pr.id = r.submitted_by
    left join auth.users rb on rb.id = r.reviewed_by
    where (r.created_at at time zone 'Asia/Kolkata')::date between p_from and p_to
      and (p_status = 'all' or r.status::text = p_status)
    order by r.created_at desc;
end
$$;

-- As 20261214000100_admin_mail.sql, the plan with its billing cycle.
create or replace function public.admin_mail_job(p_notification bigint, p_secret text, p_test boolean default false)
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    n    public.admin_notifications;
    pay  record;
    comp record;
    base jsonb;
begin
    if not p_test and (p_secret is null or p_secret <> app.platform_setting('mail_hook_secret')) then
        return jsonb_build_object('send', false, 'why', 'bad secret');
    end if;
    base := jsonb_build_object(
        'to', app.platform_setting('mail_to'), 'from', app.platform_setting('mail_from'),
        'host', app.platform_setting('smtp_host'), 'port', app.platform_setting('smtp_port'), 'password', app.mail_password());
    if base ->> 'from' = '' or base ->> 'password' = '' or base ->> 'to' = '' then
        return jsonb_build_object('send', false, 'why', 'not set up');
    end if;
    if p_test then
        return base || jsonb_build_object('send', true, 'kind', 'test');
    end if;
    select * into n from public.admin_notifications where id = p_notification;
    if n.id is null then
        return jsonb_build_object('send', false, 'why', 'no notice');
    end if;
    if (n.kind = 'company_signup' and app.platform_setting('mail_on_signup') <> 'true')
       or (n.kind = 'payment_request' and app.platform_setting('mail_on_payment') <> 'true') then
        return jsonb_build_object('send', false, 'why', 'switched off');
    end if;
    select c.name, c.created_at, coalesce(d.fmobile, '') as mobile, coalesce(d.femail, '') as email, coalesce(d.fgstin, '') as gstin,
           coalesce(d.fcompanyaddress, '') as address,
           coalesce((select u.email from public.company_users cu join auth.users u on u.id = cu.user_id
                     where cu.company_id = c.id and cu.role = 'owner' order by cu.created_at limit 1), n.owner_email) as owner
    into comp
    from public.companies c left join public.fl_companydetails d on d.company_id = c.id and d.fmasterid = 1
    where c.id = n.company_id;
    base := base || jsonb_build_object('send', true, 'kind', n.kind, 'at', n.created_at,
        'company', jsonb_build_object('name', coalesce(comp.name, n.company_name), 'owner', coalesce(comp.owner, n.owner_email),
                                      'mobile', comp.mobile, 'email', comp.email, 'gstin', comp.gstin, 'address', comp.address));
    if n.kind = 'payment_request' then
        select r.payment_no, r.created_at, p.title || case when r.billing_cycle = 'yearly' then ' (Yearly)' else ' (Monthly)' end as plan, r.amount, r.utr_number, r.payee_name, r.payee_upi, r.product, r.app_version,
               coalesce(nullif(btrim(pr.full_name), ''), '') as payer, coalesce(u.email, '') as payer_email
        into pay
        from app_private.payment_requests r
        join app_private.subscription_plans p on p.plan = r.plan_name
        left join auth.users u on u.id = r.submitted_by
        left join public.profiles pr on pr.id = r.submitted_by
        where r.company_id = n.company_id
        order by r.created_at desc limit 1;
        base := base || jsonb_build_object('payment', jsonb_build_object(
            'no', pay.payment_no, 'at', pay.created_at, 'plan', pay.plan, 'amount', pay.amount, 'utr', pay.utr_number, 'payer', pay.payer,
            'payerEmail', pay.payer_email, 'payeeName', pay.payee_name, 'payeeUpi', pay.payee_upi, 'product', pay.product, 'appVersion', pay.app_version));
    end if;
    return base;
end
$$;
