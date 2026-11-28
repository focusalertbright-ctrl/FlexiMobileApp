-- Plans on or off for every company (Administrator › Payments › Plans switch), set by the platform administrator; on to
-- start. Off hides the plans in the app (Plans & billing, Choose plan / Upgrade / Renew); the trial, the read-only lock
-- and the monthly limit still apply, as the platform administrator chose.

insert into app_private.platform_settings (key, value) values ('plans_enabled', 'true')
on conflict (key) do nothing;

-- Whether companies are offered the plans. p_company_id is only there for the app's company-scoped call.
create or replace function public.plans_enabled(p_company_id uuid default null)
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
    select coalesce((select s.value <> 'false' from app_private.platform_settings s where s.key = 'plans_enabled'), true)
$$;

-- Administrator › Payments › Plans: offer the plans to every company, or hide them.
create or replace function public.admin_set_plans_enabled(p_enabled boolean)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
begin
    perform app.require_platform_admin();
    insert into app_private.platform_settings (key, value) values ('plans_enabled', case when coalesce(p_enabled, true) then 'true' else 'false' end)
    on conflict (key) do update set value = excluded.value;
    return jsonb_build_object('ok', true);
end
$$;

revoke all on function public.plans_enabled(uuid), public.admin_set_plans_enabled(boolean) from public, anon;
grant execute on function public.plans_enabled(uuid), public.admin_set_plans_enabled(boolean) to authenticated;
