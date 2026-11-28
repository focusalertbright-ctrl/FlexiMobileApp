-- The platform administrator signs in with the password alone again, at the user's request: the e-mail code of
-- 20261227000100_admin_email_code.sql (and the authenticator code before it) is gone. app.is_platform_admin is
-- back to 20261022000100_platform_admins.sql's.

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
$$;

drop function if exists public.admin_email_code_required();
