-- Two-step sign-in for the platform administrator (bhav2selva@gmail.com): after the password, a 6-digit code from an
-- authenticator app (Supabase Auth TOTP, enrolled from the app's Administrator › Two-step sign-in). Once a code app is
-- set up, a session signed in with the password alone (aal1) is no longer a platform administrator: every admin right
-- (opening other companies, payments, company data, numbering, e-mail and AI settings) needs the code too (aal2), so
-- a leaked password alone opens none of them. Accounts without a verified factor work as before.

create or replace function app.is_platform_admin()
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
    select exists (
        select 1 from auth.users u join app_private.platform_admins a on a.email = lower(u.email)
        where u.id = auth.uid() and u.email_confirmed_at is not null
          and (coalesce(auth.jwt() ->> 'aal', '') = 'aal2'
               or not exists (select 1 from auth.mfa_factors f where f.user_id = u.id and f.status = 'verified')))
$$;

