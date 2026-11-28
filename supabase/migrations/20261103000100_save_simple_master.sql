-- Simple masters from the app, as the web's MasterServiceBase saves them. For now only the City Master (frm_city):
-- name (required, 100), code (50), state and country (active ones), active; name and code unique.

-- p_master: 'city'. p_input: {id, name, code, stateId, countryId, isActive}; id 0 creates.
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
    id_    integer := coalesce((i ->> 'id')::integer, 0);
    name_  text := btrim(coalesce(i ->> 'name', ''));
    code_  text := btrim(coalesce(i ->> 'code', ''));
    state_ integer := coalesce((i ->> 'stateId')::integer, 0);
    ctry   integer := coalesce((i ->> 'countryId')::integer, 0);
    active integer := case when coalesce((i ->> 'isActive')::boolean, true) then 1 else 0 end;
    me     record;
    now_   timestamp;
begin
    if p_master is distinct from 'city' then
        return jsonb_build_object('ok', false, 'message', 'Unknown master ' || coalesce(p_master, ''));
    end if;
    if id_ > 0 and not exists (select 1 from public.fl_city where company_id = c and fmasterid = id_) then
        return jsonb_build_object('ok', false, 'message', 'City not found. It may have been deleted.');
    end if;
    if not app.has_right(c, 'City Master', case when id_ > 0 then 'edit' else 'add' end) then
        return jsonb_build_object('ok', false, 'message', case when id_ > 0 then 'You don''t have rights to edit this Name.' else 'You don''t have rights to save this Name.' end);
    end if;

    if name_ = '' then errs := app.err(errs, 'name', 'Enter City Name'); end if;
    if length(name_) > 100 then errs := app.err(errs, 'name', 'At most 100 characters.'); end if;
    if length(code_) > 50 then errs := app.err(errs, 'code', 'At most 50 characters.'); end if;
    if name_ <> '' and exists (select 1 from public.fl_city where company_id = c and lower(btrim(fname)) = lower(name_) and fmasterid <> id_) then
        errs := app.err(errs, 'name', 'Duplicate Name Found.');
    end if;
    if code_ <> '' and exists (select 1 from public.fl_city where company_id = c and lower(btrim(fcode)) = lower(code_) and fmasterid <> id_) then
        errs := app.err(errs, 'code', 'Duplicate Code Found.');
    end if;
    if state_ = 0 or not exists (select 1 from public.fl_state where company_id = c and fmasterid = state_ and fstatus <> 0) then
        errs := app.err(errs, 'stateId', 'Select State');
    end if;
    if ctry = 0 or not exists (select 1 from public.fl_country where company_id = c and fmasterid = ctry and fstatus <> 0) then
        errs := app.err(errs, 'countryId', 'Select Country');
    end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    select * into me from app.manishee_user(c);
    select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;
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
    return jsonb_build_object('ok', true, 'id', id_);
end
$$;

revoke all on function public.save_simple_master(uuid, text, jsonb) from public, anon;
grant execute on function public.save_simple_master(uuid, text, jsonb) to authenticated;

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
