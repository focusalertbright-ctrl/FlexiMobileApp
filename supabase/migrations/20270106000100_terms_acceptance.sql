-- Terms of use accepted in the app (the first-launch Terms & permissions screen, mobile/lib/features/terms/): the phone
-- asks before anything else; once signed in, the acceptance is recorded here against the user, the terms' version, the
-- time and the device, as the company's record that the customer agreed (cloud usage charged at the prices then
-- published, data, permissions). Kept in app_private: no user reads or writes it except through public.accept_terms.

create table app_private.terms_acceptances (
    user_id      uuid not null references auth.users (id) on delete cascade,
    version      text not null,
    email        text not null default '',
    platform     text not null default '',
    app_version  text not null default '',
    accepted_at  timestamptz not null default now(),
    primary key (user_id, version)
);

-- The signed-in user accepts version p_version of the terms; the first acceptance of a version is the one kept.
create or replace function public.accept_terms(p_version text, p_platform text default '', p_app_version text default '')
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
begin
    if auth.uid() is null then
        raise exception 'Sign in first' using errcode = '42501';
    end if;
    if coalesce(btrim(p_version), '') = '' then
        raise exception 'Terms version missing' using errcode = '22023';
    end if;
    insert into app_private.terms_acceptances (user_id, version, email, platform, app_version)
    values (auth.uid(), left(btrim(p_version), 40),
            coalesce((select u.email from auth.users u where u.id = auth.uid()), ''),
            left(coalesce(p_platform, ''), 40), left(coalesce(p_app_version, ''), 40))
    on conflict (user_id, version) do nothing;
    return jsonb_build_object('ok', true);
end
$$;

revoke all on function public.accept_terms(text, text, text) from public, anon;
grant execute on function public.accept_terms(text, text, text) to authenticated;
