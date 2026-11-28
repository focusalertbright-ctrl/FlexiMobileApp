-- The platform administrator's Payment Report: every plan payment companies sent, with all its details, for a period.
--
-- An approval now records the month it gave (period_start / period_end on the payment), so the report shows what each
-- payment bought. Only the platform administrator (app_private.platform_admins) gets the report; everyone else is
-- refused.

alter table app_private.payment_requests add column if not exists period_start timestamptz;
alter table app_private.payment_requests add column if not exists period_end timestamptz;

-- As 20261209000100_subscriptions.sql, and the month given is kept on the payment.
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
        update app_private.payment_requests set period_start = start_, period_end = start_ + interval '1 month' where id = p_id;
    end if;
    perform app.subscription_of(r.company_id);   -- the status, now that the request is closed
    return jsonb_build_object('ok', true);
end
$$;

-- Payments sent from p_from to p_to (dates in India), of a status ('all', 'pending', 'approved', 'rejected'), the
-- newest first: the company and how to reach it, who sent it, the plan, amount and UTR, the review and the month
-- it bought.
create or replace function public.admin_payment_report(p_from date, p_to date, p_status text default 'all')
returns table (id uuid, sent_at timestamptz, company_name text, company_gstin text, company_mobile text, company_email text,
               owner_email text, sent_by text, plan text, amount numeric, utr text, status text, reviewed_at timestamptz,
               reviewed_by text, note text, period_start timestamptz, period_end timestamptz)
language plpgsql
stable
security definer
set search_path = ''
as $$
begin
    perform app.require_platform_admin();
    return query
    select r.id, r.created_at, coalesce(c.name, '(deleted company)'),
           coalesce(nullif(btrim(d.fgstin), ''), ''), coalesce(nullif(btrim(d.fmobile), ''), nullif(btrim(d.fphone), ''), ''),
           coalesce(btrim(d.femail), ''),
           coalesce((select u.email from public.company_users cu join auth.users u on u.id = cu.user_id
                     where cu.company_id = r.company_id and cu.role = 'owner' and cu.is_active order by cu.created_at limit 1), '')::text,
           coalesce(sb.email, '')::text, p.title, r.amount, r.utr_number, r.status::text, r.reviewed_at, coalesce(rb.email, '')::text, r.note,
           r.period_start, r.period_end
    from app_private.payment_requests r
    join app_private.subscription_plans p on p.plan = r.plan_name
    left join public.companies c on c.id = r.company_id
    left join public.fl_companydetails d on d.company_id = r.company_id and d.fmasterid = 1
    left join auth.users sb on sb.id = r.submitted_by
    left join auth.users rb on rb.id = r.reviewed_by
    where (r.created_at at time zone 'Asia/Kolkata')::date between p_from and p_to
      and (p_status = 'all' or r.status::text = p_status)
    order by r.created_at desc;
end
$$;

revoke all on function public.admin_payment_report(date, date, text) from public, anon;
grant execute on function public.admin_payment_report(date, date, text) to authenticated;
