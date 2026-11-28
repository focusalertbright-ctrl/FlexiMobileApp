-- Manishee Billing on Supabase: multi-tenant core.
--
-- One Supabase project holds every company. Each legacy company database (Manishee00001, Manishee00002, ...) becomes one
-- row of public.companies, and every Manishee table carries company_id (see 20261018000200_manishee_tables.sql).
--
-- Isolation rule: a signed-in user works in exactly one company at a time, profiles.company_id, and only while they are
-- an active member of it (company_users). app.current_company_id() returns that company or NULL; every RLS policy,
-- view and report function compares company_id with it, so a user without an active company sees nothing.
-- Switching company goes through public.switch_company(), never by writing profiles.company_id directly.

create schema if not exists app;          -- helpers used by policies (not exposed through the API)
create schema if not exists app_private;  -- data no API role may read (counters, secrets)

revoke all on schema app, app_private from public, anon, authenticated;
grant usage on schema app to authenticated, service_role;
grant usage on schema app_private to service_role;

-- ---------------------------------------------------------------- companies, profiles, membership

create table public.companies (
    id           uuid primary key default gen_random_uuid(),
    name         text not null,
    legacy_code  varchar(16) unique check (legacy_code ~ '^Manishee\d{5}$'),   -- the SQL Server database it came from
    is_template  boolean not null default false,                           -- seed rows copied into a new company
    status       smallint not null default 1,                              -- 1 active, 0 suspended
    -- Licence (replaces the per-server fl_licensedetails / TFlxy database): what the subscription allows.
    plan         text not null default 'standard',
    max_users    integer not null default 1,
    valid_until  date,
    created_by   uuid references auth.users (id) on delete set null,
    created_at   timestamptz not null default now()
);

create table public.profiles (
    id          uuid primary key references auth.users (id) on delete cascade,
    email       text,
    full_name   text not null default '',
    company_id  uuid references public.companies (id) on delete set null,   -- the active company
    created_at  timestamptz not null default now()
);

create table public.company_users (
    company_id  uuid not null references public.companies (id) on delete cascade,
    user_id     uuid not null references auth.users (id) on delete cascade,
    role        text not null default 'member' check (role in ('owner', 'admin', 'member')),
    is_active   boolean not null default true,
    created_at  timestamptz not null default now(),
    primary key (company_id, user_id)
);
create index company_users_user_idx on public.company_users (user_id);
create index profiles_company_idx on public.profiles (company_id);

-- ---------------------------------------------------------------- the current company

create or replace function app.current_company_id()
returns uuid
language sql
stable
security definer
set search_path = ''
as $$
    select p.company_id
    from public.profiles p
    join public.company_users cu on cu.company_id = p.company_id and cu.user_id = p.id and cu.is_active
    join public.companies c on c.id = p.company_id and c.status = 1
    where p.id = auth.uid()
$$;

-- Role of the signed-in user in the current company (NULL when none).
create or replace function app.current_company_role()
returns text
language sql
stable
security definer
set search_path = ''
as $$
    select cu.role from public.company_users cu
    where cu.company_id = app.current_company_id() and cu.user_id = auth.uid() and cu.is_active
$$;

-- Report functions take the company explicitly (the Flutter app passes its locked company_id) and refuse any other.
create or replace function app.require_company(p_company_id uuid)
returns uuid
language plpgsql
stable
set search_path = ''
as $$
begin
    if p_company_id is null or p_company_id is distinct from app.current_company_id() then
        raise exception 'Company % is not the signed-in user''s active company', p_company_id using errcode = '42501';
    end if;
    return p_company_id;
end
$$;

revoke all on function app.current_company_id(), app.current_company_role(), app.require_company(uuid) from public, anon;
grant execute on function app.current_company_id(), app.current_company_role(), app.require_company(uuid) to authenticated, service_role;

-- ---------------------------------------------------------------- RLS on the tenancy tables

alter table public.companies enable row level security;
alter table public.profiles enable row level security;
alter table public.company_users enable row level security;

-- A user sees the companies they belong to (the company picker) and nothing else.
create policy companies_member_select on public.companies for select to authenticated
    using (exists (select 1 from public.company_users cu where cu.company_id = companies.id and cu.user_id = (select auth.uid()) and cu.is_active));
-- Owners and admins rename the current company; creation goes through create_company().
create policy companies_admin_update on public.companies for update to authenticated
    using (id = (select app.current_company_id()) and (select app.current_company_role()) in ('owner', 'admin'))
    with check (id = (select app.current_company_id()));

create policy profiles_self_select on public.profiles for select to authenticated using (id = (select auth.uid()));
create policy profiles_self_update on public.profiles for update to authenticated
    using (id = (select auth.uid())) with check (id = (select auth.uid()));

-- Own memberships, and the member list of the current company.
create policy company_users_select on public.company_users for select to authenticated
    using (user_id = (select auth.uid()) or company_id = (select app.current_company_id()));

-- Supabase's default privileges grant ALL (TRUNCATE included, which RLS does not cover): start from nothing.
revoke all on public.companies, public.profiles, public.company_users from anon, authenticated;
grant select on public.companies, public.company_users to authenticated;
grant update (name) on public.companies to authenticated;
grant select on public.profiles to authenticated;
grant update (full_name) on public.profiles to authenticated;   -- company_id only through switch_company()

-- A profile for every new auth user.
create or replace function app.handle_new_user()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
begin
    insert into public.profiles (id, email, full_name)
    values (new.id, new.email, coalesce(new.raw_user_meta_data ->> 'full_name', ''))
    on conflict (id) do nothing;
    return new;
end
$$;
create trigger on_auth_user_created after insert on auth.users for each row execute function app.handle_new_user();

-- ---------------------------------------------------------------- per-company ids

-- The legacy integer keys (fmasterid, hid, fbid, ...) are numbered per company database, and the code relies on fixed
-- seed ids (account group 9 = Sundry Creditors, 18 = Sundry Debtors, 23 = Purchase Account, ...). Every table therefore
-- keys on (company_id, legacy id) and numbers its rows per company here: an insert without an id takes the next one,
-- an insert with an id (data migration, the desktop's MAX + 1) moves the counter past it.
create table app_private.company_sequences (
    company_id  uuid not null references public.companies (id) on delete cascade,
    table_name  text not null,
    last_value  bigint not null,
    primary key (company_id, table_name)
);

create or replace function app.assign_company_id_seq()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
declare
    col text := tg_argv[0];
    v   bigint;
begin
    if new.company_id is null then
        raise exception '%.company_id is required (no active company)', tg_table_name using errcode = '23502';
    end if;
    -- A signed-in user only numbers rows of their own company (RLS rejects the row afterwards anyway).
    if auth.uid() is not null and new.company_id is distinct from app.current_company_id() then
        raise exception 'Row of %: company % is not the active company', tg_table_name, new.company_id using errcode = '42501';
    end if;
    v := (to_jsonb(new) ->> col)::bigint;
    if v is null then
        insert into app_private.company_sequences as s (company_id, table_name, last_value)
        values (new.company_id, tg_table_name, 1)
        on conflict (company_id, table_name) do update set last_value = s.last_value + 1
        returning s.last_value into v;
        new := jsonb_populate_record(new, jsonb_build_object(col, v));
    elsif v > 0 then
        insert into app_private.company_sequences as s (company_id, table_name, last_value)
        values (new.company_id, tg_table_name, v)
        on conflict (company_id, table_name) do update set last_value = excluded.last_value
        where s.last_value < excluded.last_value;
    end if;
    return new;
end
$$;

-- ---------------------------------------------------------------- secrets

-- Passwords and API tokens of the legacy tables (fl_user.pass, fl_emailsettings.fpassword, fl_whatsapp.ftoken,
-- fl_gstconfiguration.fcol12 / fcol14, ...) are not columns of the Manishee tables: any member of the company could read
-- them there. They live here, readable only by service_role (Edge Functions that call the GST / WhatsApp / mail APIs).
-- Keys: '<table>.<column>[:<row id>]', e.g. 'fl_gstconfiguration.fcol14:1', 'fl_whatsapp.ftoken:3000'.
create table app_private.company_secrets (
    company_id  uuid not null references public.companies (id) on delete cascade,
    key         text not null,
    value       text not null,
    updated_at  timestamptz not null default now(),
    primary key (company_id, key)
);

-- Owners and admins store a secret of the current company; nobody reads it back through the API.
create or replace function public.set_company_secret(p_company_id uuid, p_key text, p_value text)
returns void
language plpgsql
security definer
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    if app.current_company_role() not in ('owner', 'admin') then
        raise exception 'Only an owner or admin stores company secrets' using errcode = '42501';
    end if;
    if coalesce(p_value, '') = '' then
        delete from app_private.company_secrets where company_id = p_company_id and key = p_key;
    else
        insert into app_private.company_secrets (company_id, key, value) values (p_company_id, p_key, p_value)
        on conflict (company_id, key) do update set value = excluded.value, updated_at = now();
    end if;
end
$$;

-- "A password is saved" (the web shows ******** for fcol12 / fcol14).
create or replace function public.company_secret_exists(p_company_id uuid, p_key text)
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
    select app.require_company(p_company_id) is not null
       and exists (select 1 from app_private.company_secrets s where s.company_id = p_company_id and s.key = p_key)
$$;

-- ---------------------------------------------------------------- registry of tenant tables

-- Every Manishee table, so new companies can be seeded and the isolation guard can check them all.
-- kind: 'setting' / 'master' rows are copied from the template company; 'transaction' / 'log' rows are not.
create table app.tenant_tables (
    table_name  text primary key,
    kind        text not null check (kind in ('setting', 'master', 'transaction', 'log'))
);
grant select on app.tenant_tables to authenticated;

-- ---------------------------------------------------------------- company lifecycle

create or replace function public.switch_company(p_company_id uuid)
returns uuid
language plpgsql
security definer
set search_path = ''
as $$
begin
    if not exists (
        select 1 from public.company_users cu join public.companies c on c.id = cu.company_id
        where cu.company_id = p_company_id and cu.user_id = auth.uid() and cu.is_active and c.status = 1) then
        raise exception 'Not a member of company %', p_company_id using errcode = '42501';
    end if;
    update public.profiles set company_id = p_company_id where id = auth.uid();
    return p_company_id;
end
$$;

-- Copies the template company's setting / master rows (account tree 0-36, voucher types, transaction settings, report
-- columns, ...: what the desktop's company-creation script inserts) into a new company.
create or replace function app.seed_company(p_template uuid, p_company uuid)
returns void
language plpgsql
security definer
set search_path = ''
as $$
declare
    t    record;
    cols text;
begin
    for t in select table_name from app.tenant_tables where kind in ('setting', 'master') order by table_name loop
        select string_agg(quote_ident(c.column_name), ', ' order by c.ordinal_position) into cols
        from information_schema.columns c
        where c.table_schema = 'public' and c.table_name = t.table_name and c.column_name <> 'company_id'
          and c.is_identity = 'NO' and c.is_generated = 'NEVER';
        execute format('insert into public.%I (company_id, %s) select $1, %s from public.%I where company_id = $2',
                       t.table_name, cols, cols, t.table_name)
        using p_company, p_template;
    end loop;
end
$$;

-- Company › New Company: the caller becomes its owner and works in it straight away.
create or replace function public.create_company(p_name text, p_legacy_code text default null)
returns uuid
language plpgsql
security definer
set search_path = ''
as $$
declare
    v_company  uuid;
    v_template uuid;
begin
    if auth.uid() is null then
        raise exception 'Sign in first' using errcode = '42501';
    end if;
    if coalesce(btrim(p_name), '') = '' then
        raise exception 'Enter the company name' using errcode = '22023';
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
    return v_company;
end
$$;

-- Owners and admins add an existing Supabase user (signed up with that e-mail) to the current company.
create or replace function public.add_company_member(p_company_id uuid, p_email text, p_role text default 'member')
returns uuid
language plpgsql
security definer
set search_path = ''
as $$
declare
    v_user uuid;
begin
    perform app.require_company(p_company_id);
    if app.current_company_role() not in ('owner', 'admin') then
        raise exception 'Only an owner or admin adds members' using errcode = '42501';
    end if;
    if p_role not in ('admin', 'member') then
        raise exception 'Role must be admin or member' using errcode = '22023';
    end if;
    select id into v_user from auth.users where lower(email) = lower(btrim(p_email));
    if v_user is null then
        raise exception 'No user signed up with %', p_email using errcode = 'P0002';
    end if;
    insert into public.company_users (company_id, user_id, role) values (p_company_id, v_user, p_role)
    on conflict (company_id, user_id) do update set role = excluded.role, is_active = true;
    return v_user;
end
$$;

revoke all on function public.switch_company(uuid), public.create_company(text, text), public.add_company_member(uuid, text, text),
    public.set_company_secret(uuid, text, text), public.company_secret_exists(uuid, text), app.seed_company(uuid, uuid),
    app.assign_company_id_seq(), app.handle_new_user() from public, anon;
grant execute on function public.switch_company(uuid), public.create_company(text, text), public.add_company_member(uuid, text, text),
    public.set_company_secret(uuid, text, text), public.company_secret_exists(uuid, text) to authenticated;

-- ---------------------------------------------------------------- files (Supabase Storage)

-- Images and attachments (company logo, user photo / signature, voucher and master attachments, e-mail files) are
-- objects in the private bucket "manishee"; the Manishee columns that held image bytes hold the object path instead.
-- Every path starts with the company id: '<company_id>/fl_attachheader/<fattid>/1.png'.
insert into storage.buckets (id, name, public) values ('manishee', 'manishee', false) on conflict (id) do nothing;

create policy manishee_files_select on storage.objects for select to authenticated
    using (bucket_id = 'manishee' and (storage.foldername(name))[1] = (select app.current_company_id())::text);
create policy manishee_files_insert on storage.objects for insert to authenticated
    with check (bucket_id = 'manishee' and (storage.foldername(name))[1] = (select app.current_company_id())::text);
create policy manishee_files_update on storage.objects for update to authenticated
    using (bucket_id = 'manishee' and (storage.foldername(name))[1] = (select app.current_company_id())::text)
    with check (bucket_id = 'manishee' and (storage.foldername(name))[1] = (select app.current_company_id())::text);
create policy manishee_files_delete on storage.objects for delete to authenticated
    using (bucket_id = 'manishee' and (storage.foldername(name))[1] = (select app.current_company_id())::text);
