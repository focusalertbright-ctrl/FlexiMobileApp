-- Administrator › Accepted terms: who accepted which version of the terms of use, when, on what device, with the
-- company they work in. Platform administrator only.

create or replace function public.admin_terms_acceptances()
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
begin
    perform app.require_platform_admin();
    return coalesce((
        select jsonb_agg(jsonb_build_object(
                   'email', t.email,
                   'company', coalesce(c.name, ''),
                   'version', t.version,
                   'platform', t.platform,
                   'appVersion', t.app_version,
                   'acceptedAt', t.accepted_at)
               order by t.accepted_at desc)
        from app_private.terms_acceptances t
        left join public.company_users cu on cu.user_id = t.user_id and cu.is_active
        left join public.companies c on c.id = cu.company_id
    ), '[]'::jsonb);
end
$$;

revoke all on function public.admin_terms_acceptances() from public, anon;
grant execute on function public.admin_terms_acceptances() to authenticated;
