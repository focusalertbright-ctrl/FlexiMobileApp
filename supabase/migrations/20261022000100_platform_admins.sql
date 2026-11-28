-- Platform administrators: all rights.
--
-- A platform administrator is a confirmed e-mail on app_private.platform_admins (added here or by the database owner;
-- nobody adds themselves through the API). Only they create companies; they may open every company (not the template)
-- and act there as an owner - every right, members included. Creating a company, they become one of its owners and may
-- name the customer's e-mail: that customer becomes an owner too - at once with a confirmed account, else when they
-- sign up and confirm it (company_invites). Everyone else only works in companies given to their e-mail.

create table app_private.platform_admins (
    email      text primary key check (email = lower(btrim(email)) and email like '%@%'),
    created_at timestamptz not null default now()
);

insert into app_private.platform_admins (email) values ('bhav2selva@gmail.com') on conflict do nothing;

-- The signed-in user is a platform administrator (by their confirmed e-mail).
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

-- The active company: a member's, or for a platform administrator any company (not the template).
create or replace function app.current_company_id()
returns uuid
language sql
stable
security definer
set search_path = ''
as $$
    select p.company_id
    from public.profiles p
    join public.companies c on c.id = p.company_id and c.status = 1 and not c.is_template
    where p.id = auth.uid()
      and (exists (select 1 from public.company_users cu where cu.company_id = p.company_id and cu.user_id = p.id and cu.is_active)
           or app.is_platform_admin())
$$;

-- A platform administrator is an owner wherever they work.
create or replace function app.current_company_role()
returns text
language sql
stable
security definer
set search_path = ''
as $$
    select case when app.is_platform_admin() and app.current_company_id() is not null then 'owner'
                else (select cu.role from public.company_users cu
                      where cu.company_id = app.current_company_id() and cu.user_id = auth.uid() and cu.is_active) end
$$;

create or replace function public.switch_company(p_company_id uuid)
returns uuid
language plpgsql
security definer
set search_path = ''
as $$
begin
    if not exists (
        select 1 from public.companies c
        where c.id = p_company_id and c.status = 1 and not c.is_template
          and (app.is_platform_admin()
               or exists (select 1 from public.company_users cu where cu.company_id = c.id and cu.user_id = auth.uid() and cu.is_active))) then
        raise exception 'Not a member of company %', p_company_id using errcode = '42501';
    end if;
    update public.profiles set company_id = p_company_id where id = auth.uid();
    return p_company_id;
end
$$;

-- Platform administrators see every company (the template excepted) in the company list.
create policy companies_platform_admin_select on public.companies for select to authenticated
    using (not is_template and (select app.is_platform_admin()));

-- For the app: show "New company" or not.
create or replace function public.can_create_company()
returns boolean
language sql
stable
set search_path = ''
as $$ select app.is_platform_admin() $$;

drop function public.create_company(text, text);

-- Company › New Company (platform administrators only): the caller becomes an owner and works in it straight away; with
-- p_owner_email, that customer is made an owner as well (or invited until their e-mail is confirmed).
create or replace function public.create_company(p_name text, p_owner_email text default null, p_legacy_code text default null)
returns uuid
language plpgsql
security definer
set search_path = ''
as $$
declare
    v_company  uuid;
    v_template uuid;
    v_email    text := nullif(lower(btrim(coalesce(p_owner_email, ''))), '');
    v_owner    uuid;
begin
    if auth.uid() is null then
        raise exception 'Sign in first' using errcode = '42501';
    end if;
    if not app.is_platform_admin() then
        raise exception 'Only the platform administrator creates companies. Ask them to add your e-mail to a company.' using errcode = '42501';
    end if;
    if coalesce(btrim(p_name), '') = '' then
        raise exception 'Enter the company name' using errcode = '22023';
    end if;
    if v_email is not null and v_email !~ '^[^@\s]+@[^@\s]+\.[^@\s]+$' then
        raise exception 'Enter a valid owner e-mail' using errcode = '22023';
    end if;
    insert into public.companies (name, legacy_code, created_by) values (btrim(p_name), p_legacy_code, auth.uid())
    returning id into v_company;
    insert into public.company_users (company_id, user_id, role) values (v_company, auth.uid(), 'owner');
    update public.profiles set company_id = v_company where id = auth.uid();
    select id into v_template from public.companies where is_template order by created_at limit 1;
    if v_template is not null then
        perform app.seed_company(v_template, v_company);
        update public.fl_companydetails set fname = btrim(p_name) where company_id = v_company;
        update public.fl_user set auth_user_id = auth.uid() where company_id = v_company and fmasterid = 1;
    end if;
    if v_email is not null then
        select id into v_owner from auth.users where lower(email) = v_email and email_confirmed_at is not null;
        if v_owner is not null then
            insert into public.company_users (company_id, user_id, role) values (v_company, v_owner, 'owner')
            on conflict (company_id, user_id) do update set role = 'owner', is_active = true;
            update public.profiles set company_id = v_company where id = v_owner and company_id is null;
        else
            insert into public.company_invites (company_id, email, role, invited_by) values (v_company, v_email, 'owner', auth.uid())
            on conflict (company_id, email) do update set role = 'owner';
        end if;
    end if;
    return v_company;
end
$$;

revoke all on function app.is_platform_admin(), public.can_create_company(), public.create_company(text, text, text) from public, anon;
grant execute on function app.is_platform_admin() to authenticated, service_role;
grant execute on function public.can_create_company(), public.create_company(text, text, text) to authenticated;

-- The isolation guard after every migration.
do $$
declare
    problems text;
begin
    select string_agg(object || ': ' || problem, E'\n') into problems from app.tenant_isolation_problems();
    if problems is not null then
        raise exception E'Company isolation check failed:\n%', problems;
    end if;
end
$$;
