-- Administrator › Companies: every company (not the template) in one list, with its owner, users, plan, trial and
-- month's count; and changing a company's trial end date. Platform administrator only.

create or replace function public.admin_companies()
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
begin
    perform app.require_platform_admin();
    return coalesce((
        select jsonb_agg(jsonb_build_object(
                   'id', c.id,
                   'name', c.name,
                   'code', coalesce(c.legacy_code, ''),
                   'createdAt', c.created_at,
                   'blocked', c.status <> 1,
                   'ownerEmail', coalesce((
                       select string_agg(u.email, ', ' order by u.email)
                       from public.company_users cu join auth.users u on u.id = cu.user_id
                       where cu.company_id = c.id and cu.is_active and cu.role = 'owner'), ''),
                   'users', (select count(*) from public.company_users cu where cu.company_id = c.id and cu.is_active),
                   'plan', s.plan_type,
                   'planTitle', (select p.title from app_private.subscription_plans p where p.plan = s.plan_type),
                   'status', s.status,
                   'trialEndsAt', s.trial_ends_at,
                   'periodEnd', s.current_period_end,
                   'paidUntil', app.paid_until(c.id),
                   'canWrite', app.subscription_can_write(s),
                   'used', s.current_month_usage)
               order by lower(c.name))
        from public.companies c
        -- Made on first use and brought up to date, as the company itself sees it.
        cross join lateral app.subscription_of(c.id) s
        where not c.is_template
    ), '[]'::jsonb);
end
$$;

-- The trial runs to the end of p_date, India's time. A date already past ends the trial now (read-only unless a paid
-- period runs). Periods already paid for keep their dates.
create or replace function public.admin_set_trial_end(p_company_id uuid, p_date date)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    name_ text;
    tmpl  boolean;
    s     app_private.subscriptions;
begin
    perform app.require_platform_admin();
    if p_date is null then
        return jsonb_build_object('ok', false, 'message', 'Pick a date.');
    end if;
    select c.name, c.is_template into name_, tmpl from public.companies c where c.id = p_company_id;
    if name_ is null then
        return jsonb_build_object('ok', false, 'message', 'Company not found.');
    end if;
    if tmpl then
        return jsonb_build_object('ok', false, 'message', 'The template company has no trial.');
    end if;
    perform app.subscription_of(p_company_id);
    update app_private.subscriptions
    set trial_ends_at = ((p_date + 1)::timestamp at time zone 'Asia/Kolkata') - interval '1 second', updated_at = now()
    where company_id = p_company_id;
    s := app.subscription_of(p_company_id);
    return jsonb_build_object('ok', true, 'name', name_, 'trialEndsAt', s.trial_ends_at, 'status', s.status);
end
$$;

revoke all on function public.admin_companies(), public.admin_set_trial_end(uuid, date) from public, anon;
grant execute on function public.admin_companies(), public.admin_set_trial_end(uuid, date) to authenticated;
