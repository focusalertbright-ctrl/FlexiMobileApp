-- save_simple_master also saves Units (frm_unitsmaster, as the web's UnitService): name (required, 100), code (50),
-- decimal points (a whole number 0 - 6, blank = 0), active; name and code unique. Cities and payment terms save as before.

-- p_master: 'city' {id, name, code, stateId, countryId, isActive}, 'paymentterms' {id, name, code, creditDays, isActive}
-- or 'unit' {id, name, code, decimalPoints, isActive}; id 0 creates.
-- Returns {ok: true, id} or {ok: false, errors: {field: message}} / {ok: false, message}.
create or replace function public.save_simple_master(p_company_id uuid, p_master text, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c      uuid := app.require_company(p_company_id);
    i      jsonb := coalesce(p_input, '{}');
    errs   jsonb := '{}';
    tbl    text := case p_master when 'city' then 'fl_city' when 'paymentterms' then 'fl_paymentterms' when 'unit' then 'fl_unitsmaster' end;
    right_ text := case p_master when 'city' then 'City Master' when 'paymentterms' then 'Payment Terms' when 'unit' then 'Unit Master' end;
    what   text := case p_master when 'city' then 'City' when 'paymentterms' then 'Payment term' when 'unit' then 'Unit' end;
    id_    integer := coalesce((i ->> 'id')::integer, 0);
    name_  text := btrim(coalesce(i ->> 'name', ''));
    code_  text := btrim(coalesce(i ->> 'code', ''));
    state_ integer := coalesce((i ->> 'stateId')::integer, 0);
    ctry   integer := coalesce((i ->> 'countryId')::integer, 0);
    days   numeric;
    places numeric;
    active integer := case when coalesce((i ->> 'isActive')::boolean, true) then 1 else 0 end;
    found_ boolean;
    me     record;
    now_   timestamp;
begin
    if tbl is null then
        return jsonb_build_object('ok', false, 'message', 'Unknown master ' || coalesce(p_master, ''));
    end if;
    if id_ > 0 then
        execute format('select exists (select 1 from public.%I where company_id = $1 and fmasterid = $2)', tbl) into found_ using c, id_;
        if not found_ then
            return jsonb_build_object('ok', false, 'message', what || ' not found. It may have been deleted.');
        end if;
    end if;
    if not app.has_right(c, right_, case when id_ > 0 then 'edit' else 'add' end) then
        return jsonb_build_object('ok', false, 'message', case when id_ > 0 then 'You don''t have rights to edit this Name.' else 'You don''t have rights to save this Name.' end);
    end if;

    if name_ = '' then errs := app.err(errs, 'name', case p_master when 'city' then 'Enter City Name' else 'Enter Name' end); end if;
    if length(name_) > 100 then errs := app.err(errs, 'name', 'At most 100 characters.'); end if;
    if length(code_) > 50 then errs := app.err(errs, 'code', 'At most 50 characters.'); end if;
    execute format('select exists (select 1 from public.%I where company_id = $1 and lower(btrim(fname)) = lower($2) and fmasterid <> $3)', tbl)
        into found_ using c, name_, id_;
    if name_ <> '' and found_ then errs := app.err(errs, 'name', 'Duplicate Name Found.'); end if;
    execute format('select exists (select 1 from public.%I where company_id = $1 and lower(btrim(fcode)) = lower($2) and fmasterid <> $3)', tbl)
        into found_ using c, code_, id_;
    if code_ <> '' and found_ then errs := app.err(errs, 'code', 'Duplicate Code Found.'); end if;
    if p_master = 'city' then
        if state_ = 0 or not exists (select 1 from public.fl_state where company_id = c and fmasterid = state_ and fstatus <> 0) then
            errs := app.err(errs, 'stateId', 'Select State');
        end if;
        if ctry = 0 or not exists (select 1 from public.fl_country where company_id = c and fmasterid = ctry and fstatus <> 0) then
            errs := app.err(errs, 'countryId', 'Select Country');
        end if;
    elsif p_master = 'paymentterms' then
        days := case when btrim(coalesce(i ->> 'creditDays', '')) ~ '^-?[0-9]+(\.[0-9]+)?$' then (i ->> 'creditDays')::numeric end;
        if days is null then
            errs := app.err(errs, 'creditDays', 'Enter Credit Days');
        elsif days <> trunc(days) or days < 0 or days > 9999 then
            errs := app.err(errs, 'creditDays', 'Credit Days must be between 0 and 9999');
        end if;
    else
        places := case when btrim(coalesce(i ->> 'decimalPoints', '')) = '' then 0
                       when btrim(i ->> 'decimalPoints') ~ '^-?[0-9]+(\.[0-9]+)?$' then (i ->> 'decimalPoints')::numeric end;
        if places is null or places <> trunc(places) or places < 0 or places > 6 then
            errs := app.err(errs, 'decimalPoints', 'Decimal Points must be a whole number from 0 to 6');
        end if;
    end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    select * into me from app.manishee_user(c);
    select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;
    if p_master = 'city' then
        if id_ = 0 then
            id_ := app.next_company_id(c, 'fl_city');
            insert into public.fl_city (company_id, fmasterid, fseqid, fname, fcode, fgrpid, fstate, fcountry, fuser, fstatus,
                                        fcreationdt, fcreationtime, flasteditdt, flastedittime)
            values (c, id_, coalesce((select max(fseqid) from public.fl_city where company_id = c), 0) + 1, name_, code_, 0, state_, ctry,
                    me.user_id, active, now_::date, now_, now_::date, now_);
        else
            update public.fl_city set fname = name_, fcode = code_, fstate = state_, fcountry = ctry, fstatus = active, fuser = me.user_id,
                   flasteditdt = now_::date, flastedittime = now_
            where company_id = c and fmasterid = id_;
        end if;
    elsif p_master = 'unit' then
        if id_ = 0 then
            id_ := app.next_company_id(c, 'fl_unitsmaster');
            insert into public.fl_unitsmaster (company_id, fmasterid, fseqid, fname, fcode, fdecimalpoints, fuser, fstatus,
                                               fcreationdt, fcreationtime, flasteditdt, flastedittime)
            values (c, id_, coalesce((select max(fseqid) from public.fl_unitsmaster where company_id = c), 0) + 1, name_, code_, places,
                    me.user_id, active, now_::date, now_, now_::date, now_);
        else
            update public.fl_unitsmaster set fname = name_, fcode = code_, fdecimalpoints = places, fstatus = active, fuser = me.user_id,
                   flasteditdt = now_::date, flastedittime = now_
            where company_id = c and fmasterid = id_;
        end if;
    else
        if id_ = 0 then
            id_ := app.next_company_id(c, 'fl_paymentterms');
            insert into public.fl_paymentterms (company_id, fmasterid, fseqid, fname, fcode, fgrpid, fcreditdays, fdiscount, ftermtype, fuser, fstatus,
                                                fcreationdt, fcreationtime, flasteditdt, flastedittime)
            values (c, id_, coalesce((select max(fseqid) from public.fl_paymentterms where company_id = c), 0) + 1, name_, code_, 0, days::integer, 0, 0,
                    me.user_id, active, now_::date, now_, now_::date, now_);
        else
            update public.fl_paymentterms set fname = name_, fcode = code_, fcreditdays = days::integer, fstatus = active, fuser = me.user_id,
                   flasteditdt = now_::date, flastedittime = now_
            where company_id = c and fmasterid = id_;
        end if;
    end if;
    return jsonb_build_object('ok', true, 'id', id_);
end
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
