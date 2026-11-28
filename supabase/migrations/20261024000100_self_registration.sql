-- Self registration: one e-mail, one company.
--
-- Anyone signs up with their e-mail and their company's details. When the e-mail is confirmed the company is created
-- from the template, with those details, and the e-mail is its owner. An account without a company (signed up before
-- this, or whose details were refused) registers it after signing in, through public.register_company().
--
-- An e-mail belongs to at most one company (one active membership; an owner may still add staff e-mails, each of
-- which then belongs to that company only). Every company's data stays apart in the one database by company_id, as
-- before. Platform administrators open any company for support without being a member of it.

-- ---------------------------------------------------------------- one company per e-mail

create unique index company_users_one_company on public.company_users (user_id) where is_active;
create unique index company_invites_one_company on public.company_invites (email);

-- The e-mail's company, if it has one (an active membership).
create or replace function app.user_company(p_user uuid)
returns uuid
language sql
stable
security definer
set search_path = ''
as $$ select cu.company_id from public.company_users cu where cu.user_id = p_user and cu.is_active $$;

-- An invite is accepted only by an e-mail without a company.
create or replace function app.accept_invites(p_user uuid, p_email text)
returns integer
language plpgsql
security definer
set search_path = ''
as $$
declare
    n integer := 0;
    v_invite record;
begin
    select i.company_id, i.role into v_invite from public.company_invites i
    join public.companies c on c.id = i.company_id and not c.is_template
    where i.email = lower(btrim(p_email));
    if found and app.user_company(p_user) is null then
        insert into public.company_users (company_id, user_id, role) values (v_invite.company_id, p_user, v_invite.role)
        on conflict (company_id, user_id) do update set role = excluded.role, is_active = true;
        update public.profiles set company_id = v_invite.company_id where id = p_user;
        n := 1;
    end if;
    delete from public.company_invites where email = lower(btrim(p_email));
    return n;
end
$$;

-- ---------------------------------------------------------------- registering a company

-- Letters only, upper case: 'Tamil Nadu' finds the template's 'TAMILNADU'.
create or replace function app.name_key(p text)
returns text
language sql
immutable
set search_path = ''
as $$ select upper(regexp_replace(coalesce(p, ''), '[^A-Za-z0-9]', '', 'g')) $$;

-- Creates p_user's company from the template with p_details (name, mobile, address, city, state, pincode, gstin,
-- email) and makes p_user its owner and their active company. Returns its id.
create or replace function app.register_company(p_user uuid, p_details jsonb)
returns uuid
language plpgsql
security definer
set search_path = ''
as $$
declare
    v_name     text := btrim(coalesce(p_details ->> 'name', ''));
    v_mobile   text := btrim(coalesce(p_details ->> 'mobile', ''));
    v_address  text := btrim(coalesce(p_details ->> 'address', ''));
    v_city     text := btrim(coalesce(p_details ->> 'city', ''));
    v_state    text := btrim(coalesce(p_details ->> 'state', ''));
    v_pin      text := btrim(coalesce(p_details ->> 'pincode', ''));
    v_gstin    text := upper(btrim(coalesce(p_details ->> 'gstin', '')));
    v_email    text := lower(btrim(coalesce(p_details ->> 'email', '')));
    v_template uuid;
    v_company  uuid;
    v_state_id integer;
    v_country  integer;
    v_city_id  integer;
begin
    if p_user is null then
        raise exception 'Sign in first' using errcode = '42501';
    end if;
    if app.user_company(p_user) is not null then
        raise exception 'This e-mail already has a company' using errcode = '23505';
    end if;
    if v_name = '' then raise exception 'Enter the company name' using errcode = '22023'; end if;
    if v_mobile !~ '^\+?[0-9][0-9 -]{6,14}$' then raise exception 'Enter a valid mobile number' using errcode = '22023'; end if;
    if v_address = '' then raise exception 'Enter the company address' using errcode = '22023'; end if;
    if v_city = '' then raise exception 'Enter the city' using errcode = '22023'; end if;
    if v_pin !~ '^[0-9]{6}$' then raise exception 'Enter the 6-digit PIN code' using errcode = '22023'; end if;
    if v_gstin <> '' and v_gstin !~ '^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$' then
        raise exception 'Enter a valid GSTIN (15 characters) or leave it empty' using errcode = '22023';
    end if;
    if v_email = '' then
        select lower(u.email) into v_email from auth.users u where u.id = p_user;
    end if;
    select id into v_template from public.companies where is_template order by created_at limit 1;
    if v_template is null then
        raise exception 'No template company to start from' using errcode = '55000';
    end if;
    select fmasterid, fcountry into v_state_id, v_country from public.fl_state
    where company_id = v_template and fmasterid > 0 and app.name_key(fname) = app.name_key(v_state);
    if v_state_id is null then
        raise exception 'Choose the state' using errcode = '22023';
    end if;

    insert into public.companies (name, created_by) values (v_name, p_user) returning id into v_company;
    insert into public.company_users (company_id, user_id, role) values (v_company, p_user, 'owner');
    update public.profiles set company_id = v_company where id = p_user;
    perform app.seed_company(v_template, v_company);

    select fmasterid into v_city_id from public.fl_city
    where company_id = v_company and fmasterid > 0 and app.name_key(fname) = app.name_key(v_city)
    order by (fstate = v_state_id) desc, fmasterid limit 1;
    if v_city_id is null then
        insert into public.fl_city (company_id, fseqid, fname, fcode, fgrpid, fstate, fcountry, fuser, fstatus,
                                    fcreationdt, fcreationtime, flasteditdt, flastedittime)
        values (v_company, 0, initcap(v_city), '', 0, v_state_id, v_country, 1, 1,
                current_date, localtimestamp, current_date, localtimestamp)
        returning fmasterid into v_city_id;
        update public.fl_city set fseqid = fmasterid, fcode = fmasterid::text where company_id = v_company and fmasterid = v_city_id;
    end if;

    update public.fl_companydetails
    set fname = v_name, fcompanyaddress = v_address, fcity = v_city_id, fstate = v_state_id, fcountry = v_country,
        fpin = v_pin, fgstin = v_gstin, fpan = case when v_gstin <> '' then substr(v_gstin, 3, 10) else fpan end,
        fmobile = v_mobile, femail = v_email, flasteditdt = current_date, flastedittime = localtimestamp
    where company_id = v_company;
    update public.fl_user set auth_user_id = p_user where company_id = v_company and fmasterid = 1;
    return v_company;
end
$$;

-- For the app: the signed-in user registers their company (the "Register your company" form).
create or replace function public.register_company(p_details jsonb)
returns uuid
language plpgsql
security definer
set search_path = ''
as $$
begin
    if not exists (select 1 from auth.users where id = auth.uid() and email_confirmed_at is not null) then
        raise exception 'Confirm your e-mail first' using errcode = '42501';
    end if;
    return app.register_company(auth.uid(), p_details);
end
$$;

-- The company details given at sign-up (user metadata "company"), once the e-mail is confirmed. A refused registration
-- never blocks the confirmation: the user then registers from the app, the form filled from the same details.
create or replace function app.register_signup_company(p_user uuid, p_meta jsonb)
returns void
language plpgsql
security definer
set search_path = ''
as $$
begin
    if jsonb_typeof(p_meta -> 'company') = 'object' and app.user_company(p_user) is null then
        perform app.register_company(p_user, p_meta -> 'company');
    end if;
exception when others then
    raise warning 'Company of user % not registered at confirmation: %', p_user, sqlerrm;
end
$$;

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
        perform app.register_signup_company(new.id, new.raw_user_meta_data);
    end if;
    return new;
end
$$;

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
        perform app.register_signup_company(new.id, new.raw_user_meta_data);
    end if;
    return new;
end
$$;

-- ---------------------------------------------------------------- members: only e-mails without a company

create or replace function public.add_company_member(p_company_id uuid, p_email text, p_role text default 'member')
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    v_email text := lower(btrim(coalesce(p_email, '')));
    v_user  uuid;
    v_other uuid;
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
    select id into v_user from auth.users where lower(email) = v_email;
    v_other := app.user_company(v_user);
    if v_other is not null and v_other <> p_company_id then
        raise exception 'That e-mail already belongs to another company' using errcode = '23505';
    end if;
    if exists (select 1 from public.company_invites where email = v_email and company_id <> p_company_id) then
        raise exception 'That e-mail is already invited to another company' using errcode = '23505';
    end if;
    if v_user is not null and exists (select 1 from auth.users where id = v_user and email_confirmed_at is not null) then
        insert into public.company_users (company_id, user_id, role) values (p_company_id, v_user, p_role)
        on conflict (company_id, user_id) do update set role = excluded.role, is_active = true;
        update public.profiles set company_id = p_company_id where id = v_user;
        return jsonb_build_object('member', true);
    end if;
    insert into public.company_invites (company_id, email, role, invited_by) values (p_company_id, v_email, p_role, auth.uid())
    on conflict (company_id, email) do update set role = excluded.role, invited_by = excluded.invited_by;
    return jsonb_build_object('invited', true);
end
$$;

-- ---------------------------------------------------------------- platform administrators

-- Company › New Company stays for platform administrators (a company for a customer's e-mail). They open every
-- company anyway, so they are no longer made a member of it: their own e-mail keeps its one company.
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
        raise exception 'Only the platform administrator creates companies for others. Sign up with your company instead.' using errcode = '42501';
    end if;
    if coalesce(btrim(p_name), '') = '' then
        raise exception 'Enter the company name' using errcode = '22023';
    end if;
    if v_email is not null and v_email !~ '^[^@\s]+@[^@\s]+\.[^@\s]+$' then
        raise exception 'Enter a valid owner e-mail' using errcode = '22023';
    end if;
    if v_email is not null then
        select id into v_owner from auth.users where lower(email) = v_email;
        if app.user_company(v_owner) is not null or exists (select 1 from public.company_invites where email = v_email) then
            raise exception 'That e-mail already belongs to a company' using errcode = '23505';
        end if;
    end if;
    insert into public.companies (name, legacy_code, created_by) values (btrim(p_name), p_legacy_code, auth.uid())
    returning id into v_company;
    update public.profiles set company_id = v_company where id = auth.uid();
    select id into v_template from public.companies where is_template order by created_at limit 1;
    if v_template is not null then
        perform app.seed_company(v_template, v_company);
        update public.fl_companydetails set fname = btrim(p_name) where company_id = v_company;
    end if;
    if v_email is not null then
        if v_owner is not null and exists (select 1 from auth.users where id = v_owner and email_confirmed_at is not null) then
            insert into public.company_users (company_id, user_id, role) values (v_company, v_owner, 'owner');
            update public.profiles set company_id = v_company where id = v_owner;
            update public.fl_user set auth_user_id = v_owner where company_id = v_company and fmasterid = 1;
        else
            insert into public.company_invites (company_id, email, role, invited_by) values (v_company, v_email, 'owner', auth.uid());
        end if;
    end if;
    return v_company;
end
$$;

revoke all on function app.user_company(uuid), app.name_key(text), app.register_company(uuid, jsonb),
    app.register_signup_company(uuid, jsonb), public.register_company(jsonb) from public, anon, authenticated;
grant execute on function public.register_company(jsonb) to authenticated;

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
