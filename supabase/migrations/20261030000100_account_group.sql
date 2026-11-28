-- A new account group from the app, as the web's TreeMasterService saves one: name, code, parent group and Account
-- Type ("Select Account Type"), its family (income / expense or not) matching the parent's ("Group Type Mismatch
-- Cannot be Added"). No party details, taxpayer or business type. Groups are still edited and deleted in the web app.

-- p_input: {name, code, parentId, accountTypeId, isActive}
create or replace function public.save_account_group(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c      uuid := app.require_company(p_company_id);
    i      jsonb := coalesce(p_input, '{}');
    errs   jsonb := '{}';
    s      jsonb;
    m      jsonb;
    id_    integer;
    name_  text := btrim(coalesce(i ->> 'name', ''));
    code_  text := btrim(coalesce(i ->> 'code', ''));
    parent integer := coalesce((i ->> 'parentId')::integer, 0);
    acc    integer := coalesce((i ->> 'accountTypeId')::integer, 0);
    g      integer;
    custom jsonb;
    me     record;
    now_   timestamp;
begin
    if not app.has_right(c, 'Account Master', 'add') then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to save this Name.');
    end if;
    s := app.master_settings(c, 'fl_customermastersettings');
    m := s -> 'modes';
    if not app.mode_editable(m ->> 'fcode') then code_ := ''; end if;

    if name_ = '' then errs := app.err(errs, 'name', 'Enter Name'); end if;
    if length(name_) > 100 then errs := app.err(errs, 'name', 'At most 100 characters.'); end if;
    if length(code_) > 50 then errs := app.err(errs, 'code', 'At most 50 characters.'); end if;
    if not exists (select 1 from public.fl_customermaster where company_id = c and fmasterid = parent and fisgrp = 1) then
        errs := app.err(errs, 'parentId', 'Select Group');
    end if;
    if exists (select 1 from public.fl_customermaster where company_id = c and lower(btrim(fname)) = lower(name_)) then
        errs := app.err(errs, 'name', 'Duplicate Name Found.');
    end if;
    if code_ <> '' and exists (select 1 from public.fl_customermaster where company_id = c and lower(btrim(fcode)) = lower(code_)) then
        errs := app.err(errs, 'code', 'Duplicate Code Found.');
    end if;
    if acc = 0 or not exists (select 1 from public.fl_accountype where company_id = c and fmasterid = acc and fstatus <> 0) then
        errs := app.err(errs, 'accountTypeId', 'Select Account Type');
    end if;
    select coalesce(faccountype, 0) into g from public.fl_customermaster where company_id = c and fmasterid = parent;
    g := coalesce(g, 0);
    if acc <> 0 and g <> 0 and (acc > 12) <> (g > 12) then
        errs := app.err(errs, 'parentId', 'Group Type Mismatch Cannot be Added');
    end if;
    select x.errors, x.custom into errs, custom from app.master_custom(s, i, null, false, errs) x;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    select * into me from app.manishee_user(c);
    select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;
    id_ := app.next_company_id(c, 'fl_customermaster');
    perform app.insert_row('fl_customermaster', jsonb_build_object('company_id', c, 'fmasterid', id_, 'fheaderid', id_, 'fcustomid', id_, 'fattid', id_,
        'fname', name_, 'fcode', code_, 'fgrpid', parent, 'fprintname', '', 'fcountrycode', '', 'fmobile', '', 'fextn', '', 'falterphone', '',
        'femail', '', 'faddress', '', 'fpincode', '', 'fcity', 0, 'fstate', 0, 'fcountry', 0, 'fgstin', '', 'fpan', '', 'ftamilname', '',
        'fisgrp', 1, 'faccountype', acc, 'ftypeoftexpayer', 0, 'fbusinesstype', 0, 'fcreditlimit', 0, 'fcreditdays', 0, 'fpayterms', 0,
        'fgtype', g, 'fdefaultacc', 0, 'fdob', '1900-01-01', 'fannivarsary', '1900-01-01'));
    perform app.insert_row('fl_customerheader', jsonb_build_object('company_id', c, 'fheaderid', id_, 'fuser', me.user_id, 'fuserc', me.user_id,
        'fstatus', case when coalesce((i ->> 'isActive')::boolean, true) then 1 else 0 end, 'fcreationdt', now_::date, 'fcreationtime', now_,
        'flasteditdt', now_::date, 'flastedittime', now_));
    perform app.insert_row('fl_customermastercustom', jsonb_build_object('company_id', c, 'fcustomid', id_) || custom);
    perform app.insert_row('fl_customermasterattach', jsonb_build_object('company_id', c, 'fattid', id_));
    perform app.insert_in_sequence(c, 'fl_customermaster', id_, parent);
    return jsonb_build_object('ok', true, 'id', id_);
end
$$;

revoke all on function public.save_account_group(uuid, jsonb) from public, anon;
grant execute on function public.save_account_group(uuid, jsonb) to authenticated;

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
