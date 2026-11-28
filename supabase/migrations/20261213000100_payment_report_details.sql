-- Payment Report, more details: a payment number, who paid (their name), whom it was paid to (the payee name and UPI
-- ID in force when they paid: it may change later), and the product and app version they paid from.
--
-- submit_payment takes the app version (an optional fourth argument: an older app still calls it with three) and
-- keeps the payee with the payment.

alter table app_private.payment_requests add column if not exists payment_no bigint generated always as identity;
alter table app_private.payment_requests add column if not exists payee_name text not null default '';
alter table app_private.payment_requests add column if not exists payee_upi text not null default '';
alter table app_private.payment_requests add column if not exists product text not null default 'Flexi-Billing Lite';
alter table app_private.payment_requests add column if not exists app_version text not null default '';

drop function if exists public.submit_payment(uuid, text, text);

-- As 20261209000100_subscriptions.sql, with the app version and the payee kept on the payment.
create or replace function public.submit_payment(p_company_id uuid, p_plan text, p_utr text, p_app_version text default '')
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
    insert into app_private.payment_requests (company_id, plan_name, amount, utr_number, submitted_by, payee_name, payee_upi, app_version)
    values (c, plan_.plan, plan_.monthly_price, utr, auth.uid(),
            coalesce((select value from app_private.platform_settings where key = 'upi_name'), ''),
            coalesce((select value from app_private.platform_settings where key = 'upi_id'), ''),
            left(btrim(coalesce(p_app_version, '')), 30))
    returning id into id_;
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

revoke all on function public.submit_payment(uuid, text, text, text) from public, anon;
grant execute on function public.submit_payment(uuid, text, text, text) to authenticated;

drop function if exists public.admin_payment_report(date, date, text);

-- As 20261212000100_payment_report.sql, with the payment number, the payer's name, the payee, the product and the
-- app version.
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
           r.product, p.title, r.app_version, r.amount, r.payee_name, r.payee_upi, r.utr_number, r.status::text, r.reviewed_at,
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

revoke all on function public.admin_payment_report(date, date, text) from public, anon;
grant execute on function public.admin_payment_report(date, date, text) to authenticated;
