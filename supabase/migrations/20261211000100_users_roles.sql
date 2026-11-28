-- Users and roles of a company, with rights (Administrator › Users / Roles on the phone).
--
-- Rights are the desktop's and the web's: fl_role.rights is "Item,action;Item,action" (Account Master,add; Sales
-- Invoice,edit; Sales Report,view ...), fl_user.roleid gives a user a role, and app.has_right() already checks them in
-- every save. Owners and admins (company_users.role) and user 1 have every right.
--
-- Who signs in:
--   - the administrator (owner / admin): their own e-mail and password, as before;
--   - a staff user: the administrator's e-mail (it finds the company), their user name and their own password. The
--     user is a Supabase account with an address of its own that no one types (made by the staff-users Edge Function
--     with the service key); staff_sign_in_email() turns e-mail + user name into it. Staff never know the
--     administrator's password.
--   - members added by e-mail (Members) keep signing in with their e-mail; a role gives them rights.
--
-- Only owners and admins change users and roles: fl_user and fl_role get restrictive write policies (before, any
-- member could have written their own role's rights).
-- Company creation, membership and isolation are unchanged.

create table app_private.staff_logins (
    auth_user_id  uuid primary key references auth.users (id) on delete cascade,
    company_id    uuid not null references public.companies (id) on delete cascade,
    user_name     text not null,
    created_at    timestamptz not null default now()
);
create unique index staff_logins_user_name on app_private.staff_logins (company_id, lower(user_name));
alter table app_private.staff_logins enable row level security;
revoke all on app_private.staff_logins from public, anon, authenticated;

-- ---------------------------------------------------------------- who may manage

create or replace function app.can_manage_users()
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
    select coalesce(app.current_company_role() in ('owner', 'admin'), false)
$$;
revoke all on function app.can_manage_users() from public, anon;
grant execute on function app.can_manage_users() to authenticated;

create policy fl_role_manage_insert on public.fl_role as restrictive for insert to authenticated with check ((select app.can_manage_users()));
create policy fl_role_manage_update on public.fl_role as restrictive for update to authenticated using ((select app.can_manage_users()));
create policy fl_role_manage_delete on public.fl_role as restrictive for delete to authenticated using ((select app.can_manage_users()));
create policy fl_user_manage_insert on public.fl_user as restrictive for insert to authenticated with check ((select app.can_manage_users()));
create policy fl_user_manage_update on public.fl_user as restrictive for update to authenticated using ((select app.can_manage_users()));
create policy fl_user_manage_delete on public.fl_user as restrictive for delete to authenticated using ((select app.can_manage_users()));

create or replace function app.require_manage_users(p_company_id uuid)
returns uuid
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not app.can_manage_users() then
        raise exception 'Only the company''s owner or an admin manages users and roles.' using errcode = '42501';
    end if;
    return c;
end
$$;
revoke all on function app.require_manage_users(uuid) from public, anon, authenticated;

-- For the staff-users Edge Function: may the caller (their own token) manage this company's users?
create or replace function public.staff_can_manage(p_company_id uuid)
returns boolean
language plpgsql
stable
security definer
set search_path = ''
as $$
begin
    return p_company_id is not distinct from app.current_company_id() and app.can_manage_users();
end
$$;

-- ---------------------------------------------------------------- what the signed-in user may do

-- {all: true} for owners, admins and user 1; else the role's rights (none without a user), the user's name and role,
-- and whether the user is blocked.
create or replace function public.my_access(p_company_id uuid)
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    c     uuid := app.require_company(p_company_id);
    u     record;
    staff text;
begin
    select s.user_name into staff from app_private.staff_logins s where s.auth_user_id = auth.uid() and s.company_id = c;
    if app.can_manage_users() then
        return jsonb_build_object('all', true, 'blocked', false, 'role', 'Administrator', 'userName', staff);
    end if;
    select f.fmasterid, f.fname, f.block_user, r.frolename, r.rights into u
    from public.fl_user f left join public.fl_role r on r.company_id = f.company_id and r.froleid = f.roleid
    where f.company_id = c and f.auth_user_id = auth.uid();
    if u.fmasterid is null then
        return jsonb_build_object('all', false, 'blocked', false, 'role', null, 'userName', staff, 'rights', '[]'::jsonb);
    end if;
    return jsonb_build_object(
        'all', u.fmasterid = 1,
        'blocked', coalesce(u.block_user, 0) = 1,
        'name', u.fname,
        'role', nullif(btrim(coalesce(u.frolename, '')), ''),
        'userName', staff,
        'rights', coalesce((select jsonb_agg(x) from unnest(string_to_array(coalesce(u.rights, ''), ';')) x where x <> ''), '[]'::jsonb));
end
$$;

-- ---------------------------------------------------------------- roles

-- The company's roles (not the empty row 0): id, name, rights and how many users have each.
create or replace function public.company_roles(p_company_id uuid)
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    c uuid := app.require_manage_users(p_company_id);
begin
    return coalesce((
        select jsonb_agg(jsonb_build_object(
                   'id', r.froleid,
                   'name', r.frolename,
                   'rights', coalesce((select jsonb_agg(x) from unnest(string_to_array(r.rights, ';')) x where x <> ''), '[]'::jsonb),
                   'users', (select count(*) from public.fl_user u where u.company_id = c and u.roleid = r.froleid and u.fmasterid > 1))
               order by lower(r.frolename))
        from public.fl_role r where r.company_id = c and r.froleid > 0), '[]'::jsonb);
end
$$;

-- p_input: {id (0: new), name, rights: ["Sales Invoice,add", ...]}. Returns {ok, id} or {ok: false, errors}.
create or replace function public.save_role(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c      uuid := app.require_manage_users(p_company_id);
    i      jsonb := coalesce(p_input, '{}');
    id_    integer := coalesce((i ->> 'id')::integer, 0);
    name_  text := btrim(coalesce(i ->> 'name', ''));
    rights_ text;
    bad    text;
begin
    if name_ = '' then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('name', 'Enter the role''s name.'));
    end if;
    if length(name_) > 100 then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('name', 'Maximum length is 100 characters.'));
    end if;
    if exists (select 1 from public.fl_role where company_id = c and froleid > 0 and froleid <> id_ and lower(btrim(frolename)) = lower(name_)) then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('name', 'A role with this name exists.'));
    end if;
    select x into bad from jsonb_array_elements_text(coalesce(i -> 'rights', '[]')) x where x !~ '^[^,;]+,[a-z]+$' limit 1;
    if bad is not null then
        return jsonb_build_object('ok', false, 'message', 'Unknown right: ' || bad);
    end if;
    select coalesce(string_agg(distinct x, ';'), '') into rights_ from jsonb_array_elements_text(coalesce(i -> 'rights', '[]')) x;
    if id_ > 0 then
        update public.fl_role set frolename = name_, rights = rights_ where company_id = c and froleid = id_;
        if not found then
            return jsonb_build_object('ok', false, 'message', 'Role not found.');
        end if;
    else
        insert into public.fl_role (company_id, froleid, frolename, rights, restricts) values (c, null, name_, rights_, '') returning froleid into id_;
    end if;
    return jsonb_build_object('ok', true, 'id', id_);
end
$$;

create or replace function public.delete_role(p_company_id uuid, p_id integer)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c uuid := app.require_manage_users(p_company_id);
begin
    if p_id <= 0 then
        return jsonb_build_object('ok', false, 'message', 'Role not found.');
    end if;
    if exists (select 1 from public.fl_user where company_id = c and roleid = p_id and fmasterid > 1) then
        return jsonb_build_object('ok', false, 'message', 'Users have this role. Give them another role first.');
    end if;
    delete from public.fl_role where company_id = c and froleid = p_id;
    return jsonb_build_object('ok', true);
end
$$;

-- ---------------------------------------------------------------- users

-- Everyone who signs in to the company (owners, admins, e-mail members, staff user names) and e-mails invited but not
-- yet signed up, with each one's user, role and blocked flag.
create or replace function public.company_user_list(p_company_id uuid)
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    c uuid := app.require_manage_users(p_company_id);
begin
    return coalesce((
        select jsonb_agg(x order by x ->> 'sort', lower(coalesce(x ->> 'userName', x ->> 'email', '')))
        from (
            select jsonb_build_object(
                       'authUserId', cu.user_id,
                       'email', case when s.auth_user_id is null then au.email end,
                       'userName', s.user_name,
                       'name', coalesce(nullif(f.fname, ''), nullif(p.full_name, ''), s.user_name, au.email),
                       'access', cu.role,
                       'staff', s.auth_user_id is not null,
                       'userId', f.fmasterid,
                       'roleId', nullif(f.roleid, 0),
                       'roleName', nullif(btrim(coalesce(r.frolename, '')), ''),
                       'blocked', coalesce(f.block_user, 0) = 1,
                       'pending', false,
                       'you', cu.user_id = auth.uid(),
                       'sort', case cu.role when 'owner' then '0' when 'admin' then '1' else '2' end) as x
            from public.company_users cu
            join auth.users au on au.id = cu.user_id
            left join public.profiles p on p.id = cu.user_id
            left join app_private.staff_logins s on s.auth_user_id = cu.user_id and s.company_id = c
            left join public.fl_user f on f.company_id = c and f.auth_user_id = cu.user_id
            left join public.fl_role r on r.company_id = c and r.froleid = f.roleid
            where cu.company_id = c and cu.is_active
            union all
            select jsonb_build_object('email', i.email, 'name', i.email, 'access', i.role, 'staff', false, 'blocked', false, 'pending', true,
                                      'you', false, 'sort', '3')
            from public.company_invites i where i.company_id = c
        ) t), '[]'::jsonb);
end
$$;

-- The user an e-mail member or staff user signs in as (made when missing), with their name, role and blocked flag.
-- p_input: {authUserId, name, roleId, blocked}. Owners and admins have every right: nothing to set for them.
create or replace function public.save_company_user(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c       uuid := app.require_manage_users(p_company_id);
    i       jsonb := coalesce(p_input, '{}');
    who     uuid := nullif(i ->> 'authUserId', '')::uuid;
    name_   text := btrim(coalesce(i ->> 'name', ''));
    role_   integer := coalesce((i ->> 'roleId')::integer, 0);
    blocked boolean := coalesce((i ->> 'blocked')::boolean, false);
    access_ text;
    id_     integer;
begin
    select cu.role into access_ from public.company_users cu where cu.company_id = c and cu.user_id = who and cu.is_active;
    if access_ is null then
        return jsonb_build_object('ok', false, 'message', 'User not found.');
    end if;
    if access_ in ('owner', 'admin') then
        return jsonb_build_object('ok', false, 'message', 'Owners and admins have every right.');
    end if;
    if name_ = '' then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('name', 'Enter the name.'));
    end if;
    if length(name_) > 70 then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('name', 'Maximum length is 70 characters.'));
    end if;
    if role_ <= 0 or not exists (select 1 from public.fl_role where company_id = c and froleid = role_) then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('roleId', 'Choose a role.'));
    end if;
    select fmasterid into id_ from public.fl_user where company_id = c and auth_user_id = who;
    if id_ is null then
        insert into public.fl_user (company_id, fmasterid, fname, empid, email, mobile, phone, block_user, fcostcenter, photo, signatures, roleid,
                                    fwarehouse, auth_user_id)
        values (c, null, name_, 0, coalesce((select email from auth.users where id = who and not exists (
                    select 1 from app_private.staff_logins s where s.auth_user_id = who)), ''),
                '', '', case when blocked then 1 else 0 end, 0, '', '', role_, 0, who)
        returning fmasterid into id_;
    else
        update public.fl_user set fname = name_, roleid = role_, block_user = case when blocked then 1 else 0 end
        where company_id = c and fmasterid = id_;
    end if;
    return jsonb_build_object('ok', true, 'id', id_);
end
$$;

-- ---------------------------------------------------------------- staff user names (the staff-users Edge Function)

-- After the Edge Function has made the Supabase account: the account joins the company as a member under its user
-- name, with a user of the role. Service role only; raises (the function then deletes the account) when the name
-- is taken.
create or replace function public.staff_attach(p_company_id uuid, p_auth_user uuid, p_user_name text, p_name text, p_role integer)
returns integer
language plpgsql
security definer
set search_path = ''
as $$
declare
    id_ integer;
begin
    if exists (select 1 from app_private.staff_logins where company_id = p_company_id and lower(user_name) = lower(p_user_name)) then
        raise exception 'This user name is taken.' using errcode = '23505';
    end if;
    if not exists (select 1 from public.fl_role where company_id = p_company_id and froleid = p_role and froleid > 0) then
        raise exception 'Choose a role.' using errcode = '22023';
    end if;
    insert into app_private.staff_logins (auth_user_id, company_id, user_name) values (p_auth_user, p_company_id, lower(p_user_name));
    insert into public.company_users (company_id, user_id, role) values (p_company_id, p_auth_user, 'member');
    update public.profiles set company_id = p_company_id, full_name = p_name where id = p_auth_user;
    insert into public.fl_user (company_id, fmasterid, fname, empid, email, mobile, phone, block_user, fcostcenter, photo, signatures, roleid,
                                fwarehouse, auth_user_id)
    values (p_company_id, null, p_name, 0, '', '', '', 0, 0, '', '', p_role, 0, p_auth_user)
    returning fmasterid into id_;
    return id_;
end
$$;

-- Is this account a staff user name of the company? (The Edge Function changes passwords and deletes only those.)
create or replace function public.staff_of_company(p_company_id uuid, p_auth_user uuid)
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
    select exists (select 1 from app_private.staff_logins where company_id = p_company_id and auth_user_id = p_auth_user)
$$;

-- Staff sign-in: the administrator's e-mail and the user name give the address the staff account signs in with. The
-- answer is the same shape whether or not the company or user exists (or is blocked), so nothing is revealed: a
-- wrong one just fails the password check.
create or replace function public.staff_sign_in_email(p_admin_email text, p_user_name text)
returns text
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    admin_ text := lower(btrim(coalesce(p_admin_email, '')));
    name_  text := lower(btrim(coalesce(p_user_name, '')));
    found_ text;
begin
    select au.email into found_
    from auth.users a
    join public.company_users cu on cu.user_id = a.id and cu.is_active and cu.role in ('owner', 'admin')
    join public.companies co on co.id = cu.company_id and co.status = 1
    join app_private.staff_logins s on s.company_id = cu.company_id and lower(s.user_name) = name_
    join public.company_users su on su.company_id = s.company_id and su.user_id = s.auth_user_id and su.is_active
    join auth.users au on au.id = s.auth_user_id
    left join public.fl_user f on f.company_id = s.company_id and f.auth_user_id = s.auth_user_id
    where lower(a.email) = admin_ and coalesce(f.block_user, 0) = 0
    limit 1;
    return coalesce(found_, 'nouser.' || md5(admin_ || '/' || name_) || '@staff.flexi-billing.app');
end
$$;

revoke all on function public.staff_can_manage(uuid), public.my_access(uuid), public.company_roles(uuid), public.save_role(uuid, jsonb),
    public.delete_role(uuid, integer), public.company_user_list(uuid), public.save_company_user(uuid, jsonb),
    public.staff_attach(uuid, uuid, text, text, integer), public.staff_of_company(uuid, uuid), public.staff_sign_in_email(text, text)
    from public, anon, authenticated;
grant execute on function public.staff_can_manage(uuid), public.my_access(uuid), public.company_roles(uuid), public.save_role(uuid, jsonb),
    public.delete_role(uuid, integer), public.company_user_list(uuid), public.save_company_user(uuid, jsonb) to authenticated;
grant execute on function public.staff_sign_in_email(text, text) to anon, authenticated;
grant execute on function public.staff_attach(uuid, uuid, text, text, integer), public.staff_of_company(uuid, uuid) to service_role;
