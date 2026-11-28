-- A new product group from the app, as the web's TreeMasterService saves one: name, code, parent group, print name and
-- Product Type ("Select Product Type"), the default category and valuation method (ProductDefaults 1 / 1), units
-- 22 / 22 / 22 ("Nos", the desktop's hidden group units; the first unit when 22 is gone) and no rates.
-- Groups are still edited and deleted in the web app.

-- p_input: {name, code, parentId, printName, isActive, productTypeId, custom: {...}}
create or replace function public.save_product_group(p_company_id uuid, p_input jsonb)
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
    print_ text := btrim(coalesce(i ->> 'printName', ''));
    parent integer := coalesce((i ->> 'parentId')::integer, 0);
    ptype  integer := coalesce((i ->> 'productTypeId')::integer, 0);
    unit   integer;
    custom jsonb;
    me     record;
    now_   timestamp;
begin
    if not app.has_right(c, 'Product Master', 'add') then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to save this Name.');
    end if;
    s := app.master_settings(c, 'fl_productmastersettings');
    m := s -> 'modes';
    if not app.mode_editable(m ->> 'fcode') then code_ := ''; end if;
    if not app.mode_editable(m ->> 'fprintname') then print_ := ''; end if;

    if name_ = '' then errs := app.err(errs, 'name', 'Enter Name'); end if;
    if length(name_) > 100 then errs := app.err(errs, 'name', 'At most 100 characters.'); end if;
    if length(code_) > 50 then errs := app.err(errs, 'code', 'At most 50 characters.'); end if;
    if app.mode_mandatory(m ->> 'fcode') and app.mode_editable(m ->> 'fcode') and code_ = '' then errs := app.err(errs, 'code', 'Enter Code'); end if;
    if app.mode_mandatory(m ->> 'fprintname') and app.mode_editable(m ->> 'fprintname') and print_ = '' then
        errs := app.err(errs, 'printName', 'Enter Print Description');
    end if;
    if not exists (select 1 from public.fl_productmaster where company_id = c and fmasterid = parent and fisgrp = 1) then
        errs := app.err(errs, 'parentId', 'Select Group');
    end if;
    if exists (select 1 from public.fl_productmaster where company_id = c and lower(btrim(fname)) = lower(name_)) then
        errs := app.err(errs, 'name', 'Duplicate Name Found.');
    end if;
    if code_ <> '' and exists (select 1 from public.fl_productmaster where company_id = c and lower(btrim(fcode)) = lower(code_)) then
        errs := app.err(errs, 'code', 'Duplicate Code Found.');
    end if;
    if ptype = 0 or not exists (select 1 from public.fl_productype where company_id = c and fmasterid = ptype and fstatus <> 0) then
        errs := app.err(errs, 'productTypeId', 'Select Product Type');
    end if;
    select x.errors, x.custom into errs, custom from app.master_custom(s, i, null, true, errs) x;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    select coalesce((select fmasterid from public.fl_unitsmaster where company_id = c and fmasterid = 22),
                    (select fmasterid from public.fl_unitsmaster where company_id = c and fmasterid <> 0 order by fmasterid limit 1), 0)
    into unit;
    select * into me from app.manishee_user(c);
    select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;
    id_ := app.next_company_id(c, 'fl_productmaster');
    perform app.insert_row('fl_productmaster', jsonb_build_object('company_id', c, 'fmasterid', id_, 'fheaderid', id_, 'fcustomid', id_, 'fattid', id_,
        'fname', name_, 'fcode', code_, 'fgrpid', parent, 'fprintname', print_, 'fisgrp', 1, 'faccountype', ptype, 'fproductcategory', 1,
        'fvaluationmethod', 1, 'fhsncode', '', 'ftax', 0, 'ftaxpurchase', 0, 'fwarehouse', 0, 'fcostcenter', 0, 'froorder', 0, 'fbarcode', '',
        'fbarcode2', '', 'fratetype', 0, 'fdefaultacc', 0, 'fpricebookid', 0,
        'fgtype', coalesce((select faccountype from public.fl_productmaster where company_id = c and fmasterid = parent), 0)));
    perform app.insert_row('fl_productheader', jsonb_build_object('company_id', c, 'fheaderid', id_, 'fuser', me.user_id, 'fuserc', me.user_id,
        'fstatus', case when coalesce((i ->> 'isActive')::boolean, true) then 1 else 0 end, 'fcreationdt', now_::date, 'fcreationtime', now_,
        'flasteditdt', now_::date, 'flastedittime', now_));
    perform app.insert_row('fl_productmastercustom', jsonb_build_object('company_id', c, 'fcustomid', id_) || custom);
    perform app.insert_row('fl_productmasterattach', jsonb_build_object('company_id', c, 'fattid', id_));
    perform app.insert_in_sequence(c, 'fl_productmaster', id_, parent);
    insert into public.fl_unitconversion (company_id, fproductid, funit1, funit2, funit3, funit4, funit4rate, funit4decimal, funit5, funit5rate, funit5decimal,
                                          funit6, funit6rate, funit6decimal)
    values (c, id_, unit, unit, unit, 0, 0, 2, 0, 0, 2, 0, 0, 2);
    return jsonb_build_object('ok', true, 'id', id_);
end
$$;

revoke all on function public.save_product_group(uuid, jsonb) from public, anon;
grant execute on function public.save_product_group(uuid, jsonb) to authenticated;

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
