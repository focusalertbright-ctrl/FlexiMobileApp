-- Sign-up asks only the company name; the rest of the company's details are asked when its owner first signs in
-- (the app's Company details form, a trimmed Edit Company), and may be changed there later.
--
-- app.register_company: only the name is required now. The other details are checked when given; a company registered
-- with its name only keeps the template's state and has no address, mobile, city or PIN code until the form is saved.
-- Company creation, membership and isolation are unchanged.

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
    if v_mobile <> '' and v_mobile !~ '^\+?[0-9][0-9 -]{6,14}$' then raise exception 'Enter a valid mobile number' using errcode = '22023'; end if;
    if v_pin <> '' and v_pin !~ '^[0-9]{6}$' then raise exception 'Enter the 6-digit PIN code' using errcode = '22023'; end if;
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
    if v_state <> '' then
        select fmasterid, fcountry into v_state_id, v_country from public.fl_state
        where company_id = v_template and fmasterid > 0 and app.name_key(fname) = app.name_key(v_state);
        if v_state_id is null then
            raise exception 'Choose the state' using errcode = '22023';
        end if;
    end if;

    insert into public.companies (name, created_by) values (v_name, p_user) returning id into v_company;
    insert into public.company_users (company_id, user_id, role) values (v_company, p_user, 'owner');
    update public.profiles set company_id = v_company where id = p_user;
    perform app.seed_company(v_template, v_company);

    if v_state_id is null then
        select fstate, fcountry into v_state_id, v_country from public.fl_companydetails where company_id = v_company and fmasterid = 1;
    end if;
    if v_city <> '' then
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
    end if;

    update public.fl_companydetails
    set fname = v_name, fcompanyaddress = v_address, fcity = coalesce(v_city_id, 0), fstate = v_state_id, fcountry = v_country,
        fpin = v_pin, fgstin = v_gstin, fpan = case when v_gstin <> '' then substr(v_gstin, 3, 10) else fpan end,
        fmobile = v_mobile, femail = v_email, flasteditdt = current_date, flastedittime = localtimestamp
    where company_id = v_company;
    update public.fl_user set auth_user_id = p_user where company_id = v_company and fmasterid = 1;
    return v_company;
end
$$;

-- The app's Company details form (owners and admins): fl_companydetails row 1 and the company's name.
-- p_details: {name, mobile, email, address, city, state, pincode, gstin, pan}; the city is found by name in the state,
-- or added to the City Master. Returns {ok: true} or {ok: false, errors: {field: message}} / {ok: false, message}.
create or replace function public.save_company_details(p_company_id uuid, p_details jsonb)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c          uuid := app.require_company(p_company_id);
    d          jsonb := coalesce(p_details, '{}');
    v_name     text := btrim(coalesce(d ->> 'name', ''));
    v_mobile   text := btrim(coalesce(d ->> 'mobile', ''));
    v_email    text := lower(btrim(coalesce(d ->> 'email', '')));
    v_address  text := btrim(coalesce(d ->> 'address', ''));
    v_city     text := btrim(coalesce(d ->> 'city', ''));
    v_state    text := btrim(coalesce(d ->> 'state', ''));
    v_pin      text := btrim(coalesce(d ->> 'pincode', ''));
    v_gstin    text := upper(btrim(coalesce(d ->> 'gstin', '')));
    v_pan      text := upper(btrim(coalesce(d ->> 'pan', '')));
    errs       jsonb := '{}';
    v_state_id integer;
    v_country  integer;
    v_city_id  integer;
    me         record;
    now_       timestamp;
begin
    if app.current_company_role() not in ('owner', 'admin') then
        return jsonb_build_object('ok', false, 'message', 'Only an owner or admin changes the company details.');
    end if;
    if v_name = '' then errs := app.err(errs, 'name', 'Enter the company name'); end if;
    if length(v_name) > 500 then errs := app.err(errs, 'name', 'At most 500 characters.'); end if;
    if v_mobile !~ '^\+?[0-9][0-9 -]{6,14}$' then errs := app.err(errs, 'mobile', 'Enter a valid mobile number'); end if;
    if v_email !~ '^[^@\s]+@[^@\s]+\.[^@\s]+$' then errs := app.err(errs, 'email', 'Enter a valid e-mail'); end if;
    if v_address = '' then errs := app.err(errs, 'address', 'Enter the company address'); end if;
    if v_city = '' then errs := app.err(errs, 'city', 'Enter the city'); end if;
    if v_pin !~ '^[0-9]{6}$' then errs := app.err(errs, 'pincode', 'Enter the 6-digit PIN code'); end if;
    if v_gstin <> '' and v_gstin !~ '^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$' then
        errs := app.err(errs, 'gstin', 'Enter a valid 15-character GSTIN or leave it empty');
    end if;
    if v_pan = '' and v_gstin <> '' then v_pan := substr(v_gstin, 3, 10); end if;
    if v_pan <> '' and v_pan !~ '^[A-Z]{5}[0-9]{4}[A-Z]$' then errs := app.err(errs, 'pan', 'Enter a valid 10-character PAN or leave it empty'); end if;
    select fmasterid, fcountry into v_state_id, v_country from public.fl_state
    where company_id = c and fmasterid > 0 and app.name_key(fname) = app.name_key(v_state);
    if v_state_id is null then errs := app.err(errs, 'state', 'Choose the state'); end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    select * into me from app.manishee_user(c);
    select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;
    select fmasterid into v_city_id from public.fl_city
    where company_id = c and fmasterid > 0 and app.name_key(fname) = app.name_key(v_city)
    order by (fstate = v_state_id) desc, fmasterid limit 1;
    if v_city_id is null then
        v_city_id := app.next_company_id(c, 'fl_city');
        insert into public.fl_city (company_id, fmasterid, fseqid, fname, fcode, fgrpid, fstate, fcountry, fuser, fstatus,
                                    fcreationdt, fcreationtime, flasteditdt, flastedittime)
        values (c, v_city_id, coalesce((select max(fseqid) from public.fl_city where company_id = c), 0) + 1, initcap(v_city),
                v_city_id::text, 0, v_state_id, v_country, me.user_id, 1, now_::date, now_, now_::date, now_);
    end if;

    update public.fl_companydetails
    set fname = v_name, fcompanyaddress = v_address, fcity = v_city_id, fstate = v_state_id, fcountry = v_country, fpin = v_pin,
        fgstin = v_gstin, fpan = v_pan, fmobile = v_mobile, femail = v_email, fuser = me.user_id,
        flasteditdt = now_::date, flastedittime = now_
    where company_id = c and fmasterid = 1;
    update public.companies set name = v_name where id = c;
    return jsonb_build_object('ok', true);
end
$$;

revoke all on function public.save_company_details(uuid, jsonb) from public, anon;
grant execute on function public.save_company_details(uuid, jsonb) to authenticated;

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
