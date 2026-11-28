-- Product groups are edited from the app too (save_product_group with an id): name, code, print name, product type,
-- active, and the group it sits under while it is empty (a group with products or groups in it moves in the web app).
-- product_group: a group as the app's form loads it.
-- POS Sales takes the Sales A/c setting as well (save_voucher_account_mode: header, each line or hidden).
-- The POS printer is a company setting too (fl_companysettings key posPrinter).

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
    id_    integer := coalesce((i ->> 'id')::integer, 0);
    stored record;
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
    if not app.has_right(c, 'Product Master', case when id_ = 0 then 'add' else 'edit' end) then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to save this Name.');
    end if;
    if id_ <> 0 then
        select m.fmasterid, m.fgrpid, m.fcode, m.fprintname into stored
        from public.fl_productmaster m where m.company_id = c and m.fmasterid = id_ and m.fisgrp = 1;
        if stored.fmasterid is null then
            return jsonb_build_object('ok', false, 'message', 'This group is no longer in the Product Master.');
        end if;
        -- The top group stays where it is.
        if id_ = 1 then parent := stored.fgrpid; end if;
    end if;
    s := app.master_settings(c, 'fl_productmastersettings');
    m := s -> 'modes';
    if not app.mode_editable(m ->> 'fcode') then code_ := coalesce(stored.fcode, ''); end if;
    if not app.mode_editable(m ->> 'fprintname') then print_ := coalesce(stored.fprintname, ''); end if;

    if name_ = '' then errs := app.err(errs, 'name', 'Enter Name'); end if;
    if length(name_) > 100 then errs := app.err(errs, 'name', 'At most 100 characters.'); end if;
    if length(code_) > 50 then errs := app.err(errs, 'code', 'At most 50 characters.'); end if;
    if app.mode_mandatory(m ->> 'fcode') and app.mode_editable(m ->> 'fcode') and code_ = '' then errs := app.err(errs, 'code', 'Enter Code'); end if;
    if app.mode_mandatory(m ->> 'fprintname') and app.mode_editable(m ->> 'fprintname') and print_ = '' then
        errs := app.err(errs, 'printName', 'Enter Print Description');
    end if;
    if id_ <> 1 and not exists (select 1 from public.fl_productmaster where company_id = c and fmasterid = parent and fisgrp = 1) then
        errs := app.err(errs, 'parentId', 'Select Group');
    end if;
    if id_ <> 0 and id_ <> 1 and parent <> stored.fgrpid then
        if parent = id_ then
            errs := app.err(errs, 'parentId', 'A group cannot sit under itself.');
        elsif exists (select 1 from public.fl_productmaster where company_id = c and fgrpid = id_ and fmasterid <> id_) then
            -- Its products and groups would have to move along the tree (the web app does that).
            errs := app.err(errs, 'parentId', 'This group has products or groups in it: move it in the web app.');
        end if;
    end if;
    if exists (select 1 from public.fl_productmaster where company_id = c and lower(btrim(fname)) = lower(name_) and fmasterid <> id_) then
        errs := app.err(errs, 'name', 'Duplicate Name Found.');
    end if;
    if code_ <> '' and exists (select 1 from public.fl_productmaster where company_id = c and lower(btrim(fcode)) = lower(code_) and fmasterid <> id_) then
        errs := app.err(errs, 'code', 'Duplicate Code Found.');
    end if;
    if ptype = 0 or not exists (select 1 from public.fl_productype where company_id = c and fmasterid = ptype and fstatus <> 0) then
        errs := app.err(errs, 'productTypeId', 'Select Product Type');
    end if;
    select x.errors, x.custom into errs, custom from app.master_custom(s, i,
        case when id_ <> 0 then (select to_jsonb(x2) from public.fl_productmastercustom x2 where x2.company_id = c and x2.fcustomid = id_) end, true, errs) x;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    if id_ <> 0 then
        select * into me from app.manishee_user(c);
        select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;
        update public.fl_productmaster set fname = name_, fcode = code_, fprintname = print_, faccountype = ptype, fgrpid = parent,
               fgtype = coalesce((select p.faccountype from public.fl_productmaster p where p.company_id = c and p.fmasterid = parent), fgtype)
        where company_id = c and fmasterid = id_;
        update public.fl_productheader set fstatus = case when coalesce((i ->> 'isActive')::boolean, true) then 1 else 0 end, fuser = me.user_id,
               flasteditdt = now_::date, flastedittime = now_
        where company_id = c and fheaderid = id_;
        update public.fl_productmastercustom set (fcustom1, fcustom2, fcustom3, fcustom4, fcustom5, fcustom6, fcustom7, fcustom8, fcustom9, fcustom10) =
               (custom ->> 'fcustom1', custom ->> 'fcustom2', custom ->> 'fcustom3', custom ->> 'fcustom4', custom ->> 'fcustom5',
                custom ->> 'fcustom6', custom ->> 'fcustom7', custom ->> 'fcustom8', custom ->> 'fcustom9', custom ->> 'fcustom10')
        where company_id = c and fcustomid = id_;
        if id_ <> 1 and parent <> stored.fgrpid then
            perform app.insert_in_sequence(c, 'fl_productmaster', id_, parent);
        end if;
        return jsonb_build_object('ok', true, 'id', id_);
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


create or replace function public.product_group(p_company_id uuid, p_id integer)
returns jsonb
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return (
        select jsonb_build_object('id', m.fmasterid, 'name', m.fname, 'code', coalesce(m.fcode, ''), 'printName', coalesce(m.fprintname, ''),
                   'parentId', m.fgrpid, 'parentName', coalesce(p.fname, ''), 'productTypeId', m.faccountype, 'productTypeName', coalesce(ty.fname, ''),
                   'isActive', coalesce(h.fstatus, 1) <> 0,
                   'hasItems', exists (select 1 from public.fl_productmaster k where k.company_id = c and k.fgrpid = m.fmasterid and k.fmasterid <> m.fmasterid))
        from public.fl_productmaster m
        left join public.fl_productmaster p on p.company_id = c and p.fmasterid = m.fgrpid and m.fmasterid <> 1
        left join public.fl_productype ty on ty.company_id = c and ty.fmasterid = m.faccountype
        left join public.fl_productheader h on h.company_id = c and h.fheaderid = m.fheaderid
        where m.company_id = c and m.fmasterid = p_id and m.fisgrp = 1);
end
$$;

revoke all on function public.product_group(uuid, integer) from public, anon;
grant execute on function public.product_group(uuid, integer) to authenticated;

create or replace function public.save_voucher_account_mode(p_company_id uuid, p_type integer, p_mode integer)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not (app.has_right(c, 'Transaction Settings', 'edit') or app.can_manage_users()) then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to change the Transaction Settings.');
    end if;
    if p_type not in (3000, 101, 1, 3101, 4101) then
        return jsonb_build_object('ok', false, 'message', 'This voucher has no Sales A/c setting.');
    end if;
    if p_mode not in (0, 1, 2) then
        return jsonb_build_object('ok', false, 'message', 'Choose Header, Each line or Hidden.');
    end if;
    update public.fl_salesinvoicetransactionsettings set fcreditaccview = p_mode where company_id = c and fvoucherindex = p_type;
    if not found then
        return jsonb_build_object('ok', false, 'message', 'This voucher has no Transaction Settings yet.');
    end if;
    return jsonb_build_object('ok', true);
end
$$;

alter table public.fl_companysettings drop constraint if exists fl_companysettings_fkey_check;
alter table public.fl_companysettings add constraint fl_companysettings_fkey_check
    check (fkey in ('quickEntries', 'language', 'estimationPaper', 'posVoice', 'posPrinter'));

create or replace function public.save_company_setting(p_company_id uuid, p_key text, p_value jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if p_key is null or p_key not in ('quickEntries', 'language', 'estimationPaper', 'posVoice', 'posPrinter') then
        return jsonb_build_object('ok', false, 'message', 'Unknown setting.');
    end if;
    insert into public.fl_companysettings (company_id, fkey, fvalue, fupdated) values (c, p_key, coalesce(p_value, 'null'::jsonb), now())
    on conflict (company_id, fkey) do update set fvalue = excluded.fvalue, fupdated = excluded.fupdated;
    return jsonb_build_object('ok', true);
end
$$;
