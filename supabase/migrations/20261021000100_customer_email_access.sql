-- Customers are identified by their e-mail (one database, every customer's companies in it, company_id apart).
--
-- A customer signs in with their e-mail (Supabase Auth) and works only in companies that e-mail is a member of. A
-- company can be given to an e-mail before that person has an account: an invite, turned into membership as soon as
-- the e-mail is confirmed (never on an unconfirmed sign-up, so nobody gets a company by typing someone else's address).
-- The template company (the seed of every new company) can never be signed into.

create table public.company_invites (
    company_id  uuid not null references public.companies (id) on delete cascade,
    email       text not null check (email = lower(btrim(email)) and email like '%@%'),
    role        text not null default 'member' check (role in ('owner', 'admin', 'member')),
    invited_by  uuid references auth.users (id) on delete set null,
    created_at  timestamptz not null default now(),
    primary key (company_id, email)
);
create index company_invites_email_idx on public.company_invites (email);

alter table public.company_invites enable row level security;
-- Owners and admins see the pending invites of their current company; written only through the functions below.
create policy company_invites_admin_select on public.company_invites for select to authenticated
    using (company_id = (select app.current_company_id()) and (select app.current_company_role()) in ('owner', 'admin'));
revoke all on public.company_invites from anon, authenticated;
grant select on public.company_invites to authenticated;

-- The template is never a working company.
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
    join public.companies c on c.id = p.company_id and c.status = 1 and not c.is_template
    where p.id = auth.uid()
$$;

-- Turns a confirmed e-mail's invites into memberships; the first becomes the active company when there is none.
create or replace function app.accept_invites(p_user uuid, p_email text)
returns integer
language plpgsql
security definer
set search_path = ''
as $$
declare
    n integer;
begin
    insert into public.company_users (company_id, user_id, role)
    select i.company_id, p_user, i.role from public.company_invites i
    join public.companies c on c.id = i.company_id and not c.is_template
    where i.email = lower(btrim(p_email))
    on conflict (company_id, user_id) do update set is_active = true;
    get diagnostics n = row_count;
    update public.profiles p set company_id = (
            select i.company_id from public.company_invites i join public.companies c on c.id = i.company_id and not c.is_template
            where i.email = lower(btrim(p_email)) order by i.created_at limit 1)
    where p.id = p_user and p.company_id is null and n > 0;
    delete from public.company_invites where email = lower(btrim(p_email));
    return n;
end
$$;

-- On sign-up: the profile, and the invites when the e-mail is already confirmed (an invited user created by an admin).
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
    if new.email_confirmed_at is not null and new.email is not null then
        perform app.accept_invites(new.id, new.email);
    end if;
    return new;
end
$$;

-- When the user confirms the e-mail (or changes it to a confirmed one).
create or replace function app.handle_user_confirmed()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
begin
    if new.email_confirmed_at is not null and new.email is not null
       and (old.email_confirmed_at is null or old.email is distinct from new.email) then
        update public.profiles set email = new.email where id = new.id;
        perform app.accept_invites(new.id, new.email);
    end if;
    return new;
end
$$;
create trigger on_auth_user_confirmed after update of email_confirmed_at, email on auth.users
    for each row execute function app.handle_user_confirmed();

-- Owners and admins give the current company to an e-mail: a member at once when that e-mail has a confirmed account,
-- else an invite that waits for it. Returns {member: true} / {invited: true}.
drop function public.add_company_member(uuid, text, text);
create or replace function public.add_company_member(p_company_id uuid, p_email text, p_role text default 'member')
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    v_email text := lower(btrim(coalesce(p_email, '')));
    v_user  uuid;
begin
    perform app.require_company(p_company_id);
    if app.current_company_role() not in ('owner', 'admin') then
        raise exception 'Only an owner or admin adds members' using errcode = '42501';
    end if;
    if p_role not in ('admin', 'member') then
        raise exception 'Role must be admin or member' using errcode = '22023';
    end if;
    if v_email !~ '^[^@\s]+@[^@\s]+\.[^@\s]+$' then
        raise exception 'Enter a valid e-mail' using errcode = '22023';
    end if;
    select id into v_user from auth.users where lower(email) = v_email and email_confirmed_at is not null;
    if v_user is not null then
        insert into public.company_users (company_id, user_id, role) values (p_company_id, v_user, p_role)
        on conflict (company_id, user_id) do update set role = excluded.role, is_active = true;
        return jsonb_build_object('member', true);
    end if;
    insert into public.company_invites (company_id, email, role, invited_by) values (p_company_id, v_email, p_role, auth.uid())
    on conflict (company_id, email) do update set role = excluded.role, invited_by = excluded.invited_by;
    return jsonb_build_object('invited', true);
end
$$;

-- Owners and admins take a member out of the current company (not the last owner).
create or replace function public.remove_company_member(p_company_id uuid, p_email text)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    v_email text := lower(btrim(coalesce(p_email, '')));
    v_user  uuid;
begin
    perform app.require_company(p_company_id);
    if app.current_company_role() not in ('owner', 'admin') then
        raise exception 'Only an owner or admin removes members' using errcode = '42501';
    end if;
    delete from public.company_invites where company_id = p_company_id and email = v_email;
    select id into v_user from auth.users where lower(email) = v_email;
    if v_user is not null then
        if (select role from public.company_users where company_id = p_company_id and user_id = v_user) = 'owner'
           and (select count(*) from public.company_users where company_id = p_company_id and role = 'owner' and is_active) <= 1 then
            raise exception 'The last owner cannot be removed' using errcode = '22023';
        end if;
        update public.company_users set is_active = false where company_id = p_company_id and user_id = v_user;
    end if;
    return jsonb_build_object('ok', true);
end
$$;

-- switch_company: never into the template.
create or replace function public.switch_company(p_company_id uuid)
returns uuid
language plpgsql
security definer
set search_path = ''
as $$
begin
    if not exists (
        select 1 from public.company_users cu join public.companies c on c.id = cu.company_id
        where cu.company_id = p_company_id and cu.user_id = auth.uid() and cu.is_active and c.status = 1 and not c.is_template) then
        raise exception 'Not a member of company %', p_company_id using errcode = '42501';
    end if;
    update public.profiles set company_id = p_company_id where id = auth.uid();
    return p_company_id;
end
$$;

-- The current company's people for its owners and admins: members (by e-mail) and pending invites.
create or replace function public.company_members(p_company_id uuid)
returns table (email text, role text, active boolean, pending boolean)
language plpgsql
stable
security definer
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    if app.current_company_role() not in ('owner', 'admin') then
        raise exception 'Only an owner or admin sees the members' using errcode = '42501';
    end if;
    return query
    select u.email::text, cu.role, cu.is_active, false from public.company_users cu join auth.users u on u.id = cu.user_id
    where cu.company_id = p_company_id
    union all
    select i.email, i.role, false, true from public.company_invites i where i.company_id = p_company_id
    order by 4, 1;
end
$$;

revoke all on function app.accept_invites(uuid, text), app.handle_user_confirmed(), public.add_company_member(uuid, text, text),
    public.remove_company_member(uuid, text), public.company_members(uuid) from public, anon;
grant execute on function public.add_company_member(uuid, text, text), public.remove_company_member(uuid, text), public.company_members(uuid) to authenticated;

-- The guard: invites are a tenancy table (like companies and company_users), written only through the functions above.
create or replace function app.tenant_isolation_problems()
returns table (object text, problem text)
language sql
stable
set search_path = ''
as $$
    -- Tables: company_id NOT NULL, RLS on, a policy for each command, registered.
    with tables as (
        select c.oid, c.relname::text as name, c.relrowsecurity as rls
        from pg_class c join pg_namespace n on n.oid = c.relnamespace
        where n.nspname = 'public' and c.relkind in ('r', 'p')
          and c.relname not in ('companies', 'profiles', 'company_users', 'company_invites')
    )
    select t.name, 'no company_id column (or it allows NULL)'
    from tables t
    where not exists (select 1 from pg_attribute a where a.attrelid = t.oid and a.attname = 'company_id' and a.attnotnull and not a.attisdropped)
    union all
    select t.name, 'row level security is off' from tables t where not t.rls
    union all
    select t.name, 'no ' || cmd || ' policy on company_id'
    from tables t cross join (values ('SELECT'), ('INSERT'), ('UPDATE'), ('DELETE')) v (cmd)
    where not exists (
        select 1 from pg_policies p
        where p.schemaname = 'public' and p.tablename = t.name and p.cmd in (v.cmd, 'ALL')
          and coalesce(p.qual, p.with_check) like '%company_id%current_company_id()%')
    union all
    select t.name, 'not in app.tenant_tables' from tables t
    where not exists (select 1 from app.tenant_tables r where r.table_name = t.name)
    union all
    -- Views run with the caller's rights, so RLS applies to them.
    select c.relname::text, 'view is not security_invoker'
    from pg_class c join pg_namespace n on n.oid = c.relnamespace
    where n.nspname = 'public' and c.relkind in ('v', 'm')
      and not coalesce(c.reloptions @> array['security_invoker=true'], false)
    union all
    -- Anonymous callers get nothing.
    select c.relname::text, 'anon has ' || string_agg(p.privilege_type, ', ')
    from pg_class c join pg_namespace n on n.oid = c.relnamespace
    cross join lateral aclexplode(coalesce(c.relacl, acldefault('r', c.relowner))) p
    join pg_roles r on r.oid = p.grantee and r.rolname = 'anon'
    where n.nspname = 'public' and c.relkind in ('r', 'p', 'v', 'm')
    group by c.relname
    union all
    -- Signed-in users: TRUNCATE ignores RLS, REFERENCES / TRIGGER are not theirs to use.
    select c.relname::text, 'authenticated has ' || string_agg(p.privilege_type, ', ')
    from pg_class c join pg_namespace n on n.oid = c.relnamespace
    cross join lateral aclexplode(coalesce(c.relacl, acldefault('r', c.relowner))) p
    join pg_roles r on r.oid = p.grantee and r.rolname = 'authenticated'
    where n.nspname = 'public' and c.relkind in ('r', 'p', 'v', 'm') and p.privilege_type in ('TRUNCATE', 'REFERENCES', 'TRIGGER')
    group by c.relname
    union all
    -- Report functions run as the caller (a SECURITY DEFINER report would bypass RLS).
    select p.proname::text, 'report function is SECURITY DEFINER'
    from pg_proc p join pg_namespace n on n.oid = p.pronamespace
    where n.nspname = 'public' and p.proname like 'report\_%' and p.prosecdef
$$;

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
