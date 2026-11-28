-- The platform administrator (bhav2selva@gmail.com) signs in with the password and then a code sent to the e-mail
-- (replaces the authenticator-app code of 20261226000100_admin_two_step.sql). A session gets the platform
-- administrator's rights only once the e-mail code was given: its JWT's amr lists 'otp' (Supabase Auth's
-- verifyOtp, type email). The password alone, a magic link or a password-reset link open none of them. Every other
-- account signs in as before.

create or replace function app.is_platform_admin()
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
    select exists (
        select 1 from auth.users u join app_private.platform_admins a on a.email = lower(u.email)
        where u.id = auth.uid() and u.email_confirmed_at is not null)
       and exists (select 1 from jsonb_array_elements(coalesce(auth.jwt() -> 'amr', '[]'::jsonb)) m where m ->> 'method' = 'otp')
$$;

-- The app's question after the password: a platform administrator who has not yet given the e-mail code.
create or replace function public.admin_email_code_required()
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
    select exists (
        select 1 from auth.users u join app_private.platform_admins a on a.email = lower(u.email)
        where u.id = auth.uid() and u.email_confirmed_at is not null)
       and not app.is_platform_admin()
$$;

revoke all on function public.admin_email_code_required() from public, anon;
grant execute on function public.admin_email_code_required() to authenticated;
