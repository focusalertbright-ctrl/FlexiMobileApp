-- Account groups are listed and edited from the app as product groups are (save_account_group with an id): name,
-- code, account type, active, and the group it sits under while it is empty. The company's built-in groups
-- (fdefaultacc <> 0: Sundry Debtors, Cash A/c, Indirect Expenses, ...) stay as they are: vouchers and the app find
-- them by id and by name.
-- account_group: a group as the app's form loads it.
-- master_group_report: Reports › Masters, every account or product under a group (and its groups below), with its
-- details.

create or replace function public.account_group(p_company_id uuid, p_id integer)
returns jsonb
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return (
        select jsonb_build_object('id', m.fmasterid, 'name', m.fname, 'code', coalesce(m.fcode, ''),
                   'parentId', greatest(m.fgrpid, 0), 'parentName', coalesce(p.fname, ''), 'accountTypeId', m.faccountype,
                   'accountTypeName', coalesce(ty.fname, ''), 'isActive', coalesce(h.fstatus, 1) <> 0,
                   'builtIn', coalesce(m.fdefaultacc, 0) <> 0 or m.fgrpid < 0,
                   'hasItems', exists (select 1 from public.fl_customermaster k where k.company_id = c and k.fgrpid = m.fmasterid and k.fmasterid <> m.fmasterid))
        from public.fl_customermaster m
        left join public.fl_customermaster p on p.company_id = c and p.fmasterid = m.fgrpid
        left join public.fl_accountype ty on ty.company_id = c and ty.fmasterid = m.faccountype
        left join public.fl_customerheader h on h.company_id = c and h.fheaderid = m.fheaderid
        where m.company_id = c and m.fmasterid = p_id and m.fisgrp = 1);
end
$$;

revoke all on function public.account_group(uuid, integer) from public, anon;
grant execute on function public.account_group(uuid, integer) to authenticated;

-- p_input: {id?, name, code, parentId, accountTypeId, isActive}
create or replace function public.save_account_group(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c       uuid := app.require_company(p_company_id);
    i       jsonb := coalesce(p_input, '{}');
    errs    jsonb := '{}';
    s       jsonb;
    m       jsonb;
    id_     integer := coalesce((i ->> 'id')::integer, 0);
    s_grp   integer;
    s_code  text;
    s_found boolean := false;
    name_   text := btrim(coalesce(i ->> 'name', ''));
    code_   text := btrim(coalesce(i ->> 'code', ''));
    parent  integer := coalesce((i ->> 'parentId')::integer, 0);
    acc     integer := coalesce((i ->> 'accountTypeId')::integer, 0);
    g       integer;
    custom  jsonb;
    me      record;
    now_    timestamp;
begin
    if not app.has_right(c, 'Account Master', case when id_ = 0 then 'add' else 'edit' end) then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to save this Name.');
    end if;
    if id_ <> 0 then
        select true, m2.fgrpid, coalesce(m2.fcode, '')
        into s_found, s_grp, s_code
        from public.fl_customermaster m2 where m2.company_id = c and m2.fmasterid = id_ and m2.fisgrp = 1;
        if not coalesce(s_found, false) then
            return jsonb_build_object('ok', false, 'message', 'This group is no longer in the Account Master.');
        end if;
        if exists (select 1 from public.fl_customermaster m2 where m2.company_id = c and m2.fmasterid = id_
                   and (coalesce(m2.fdefaultacc, 0) <> 0 or m2.fgrpid < 0)) then
            return jsonb_build_object('ok', false, 'message', 'This is a built-in group: it cannot be changed.');
        end if;
    end if;
    s := app.master_settings(c, 'fl_customermastersettings');
    m := s -> 'modes';
    if not app.mode_editable(m ->> 'fcode') then code_ := coalesce(s_code, ''); end if;

    if name_ = '' then errs := app.err(errs, 'name', 'Enter Name'); end if;
    if length(name_) > 100 then errs := app.err(errs, 'name', 'At most 100 characters.'); end if;
    if length(code_) > 50 then errs := app.err(errs, 'code', 'At most 50 characters.'); end if;
    if not exists (select 1 from public.fl_customermaster where company_id = c and fmasterid = parent and fisgrp = 1) then
        errs := app.err(errs, 'parentId', 'Select Group');
    end if;
    if id_ <> 0 and parent <> s_grp then
        if parent = id_ then
            errs := app.err(errs, 'parentId', 'A group cannot sit under itself.');
        elsif exists (select 1 from public.fl_customermaster where company_id = c and fgrpid = id_ and fmasterid <> id_) then
            errs := app.err(errs, 'parentId', 'This group has accounts or groups in it: move it in the web app.');
        end if;
    end if;
    if exists (select 1 from public.fl_customermaster where company_id = c and lower(btrim(fname)) = lower(name_) and fmasterid <> id_) then
        errs := app.err(errs, 'name', 'Duplicate Name Found.');
    end if;
    if code_ <> '' and exists (select 1 from public.fl_customermaster where company_id = c and lower(btrim(fcode)) = lower(code_) and fmasterid <> id_) then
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
    -- The app's group form has no custom fields: a new group takes them blank, a stored one keeps its own.
    select x.errors, x.custom into errs, custom from app.master_custom(s, i, null, false, errs) x;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    select * into me from app.manishee_user(c);
    select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;

    if id_ <> 0 then
        update public.fl_customermaster set fname = name_, fcode = code_, faccountype = acc, fgrpid = parent,
               fgtype = case when parent <> s_grp then g else fgtype end
        where company_id = c and fmasterid = id_;
        update public.fl_customerheader set fstatus = case when coalesce((i ->> 'isActive')::boolean, true) then 1 else 0 end, fuser = me.user_id,
               flasteditdt = now_::date, flastedittime = now_
        where company_id = c and fheaderid = id_;
        if parent <> s_grp then
            perform app.insert_in_sequence(c, 'fl_customermaster', id_, parent);
        end if;
        return jsonb_build_object('ok', true, 'id', id_);
    end if;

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

-- Every account (p_kind 'account') or product ('product') under group p_group and the groups below it (0: all), in
-- group then name order, with its details. Groups themselves are not rows. Needs the master's View right.
create or replace function public.master_group_report(p_company_id uuid, p_kind text, p_group integer)
returns jsonb
language plpgsql
stable
set search_path = ''
as $$
declare
    c     uuid := app.require_company(p_company_id);
    today date;
begin
    if p_kind not in ('account', 'product') then
        return '[]'::jsonb;
    end if;
    if not app.has_right(c, case p_kind when 'account' then 'Account Master' else 'Product Master' end, 'view') then
        raise exception 'You don''t have rights to view the %.', case p_kind when 'account' then 'Account Master' else 'Product Master' end;
    end if;
    select (now() at time zone time_zone)::date into today from public.companies where id = c;

    if p_kind = 'account' then
        return coalesce((
            with recursive tree as (
                select m.fmasterid from public.fl_customermaster m
                where m.company_id = c and m.fisgrp = 1 and (coalesce(p_group, 0) = 0 or m.fmasterid = p_group)
                union
                select k.fmasterid from public.fl_customermaster k join tree t on k.fgrpid = t.fmasterid
                where k.company_id = c and k.fisgrp = 1
            )
            select jsonb_agg(jsonb_build_object(
                       'id', m.fmasterid, 'name', m.fname, 'code', coalesce(m.fcode, ''), 'group', coalesce(g.fname, ''),
                       'type', coalesce(ty.fname, ''),
                       'mobile', btrim(coalesce(nullif(btrim(m.fcountrycode), '') || ' ', '') || coalesce(m.fmobile, '')),
                       'email', coalesce(m.femail, ''), 'address', coalesce(m.faddress, ''), 'city', coalesce(ci.fname, ''),
                       'state', coalesce(st.fname, ''), 'country', coalesce(co.fname, ''), 'pin', coalesce(m.fpincode, ''),
                       'gstin', coalesce(m.fgstin, ''), 'pan', coalesce(m.fpan, ''), 'taxpayer', coalesce(tp.fname, ''),
                       'businessType', coalesce(bt.fname, ''), 'creditLimit', coalesce(m.fcreditlimit, 0), 'creditDays', coalesce(m.fcreditdays, 0),
                       'paymentTerms', coalesce(pt.fname, ''), 'active', coalesce(h.fstatus, 1) <> 0)
                   order by lower(coalesce(g.fname, '')), lower(m.fname))
            from public.fl_customermaster m
            join tree t on t.fmasterid = m.fgrpid
            left join public.fl_customerheader h on h.company_id = c and h.fheaderid = m.fheaderid
            left join public.fl_customermaster g on g.company_id = c and g.fmasterid = m.fgrpid
            left join public.fl_accountype ty on ty.company_id = c and ty.fmasterid = m.faccountype
            left join public.fl_city ci on ci.company_id = c and ci.fmasterid = m.fcity and m.fcity <> 0
            left join public.fl_state st on st.company_id = c and st.fmasterid = m.fstate and m.fstate <> 0
            left join public.fl_country co on co.company_id = c and co.fmasterid = m.fcountry and m.fcountry <> 0
            left join public.fl_taxpayer tp on tp.company_id = c and tp.fmasterid = m.ftypeoftexpayer and m.ftypeoftexpayer <> 0
            left join public.fl_businesstype bt on bt.company_id = c and bt.fmasterid = m.fbusinesstype and m.fbusinesstype <> 0
            left join public.fl_paymentterms pt on pt.company_id = c and pt.fmasterid = m.fpayterms and m.fpayterms <> 0
            where m.company_id = c and m.fisgrp = 0 and m.fmasterid <> 0), '[]'::jsonb);
    end if;

    return coalesce((
        with recursive tree as (
            select m.fmasterid from public.fl_productmaster m
            where m.company_id = c and m.fisgrp = 1 and (coalesce(p_group, 0) = 0 or m.fmasterid = p_group)
            union
            select k.fmasterid from public.fl_productmaster k join tree t on k.fgrpid = t.fmasterid
            where k.company_id = c and k.fisgrp = 1
        )
        select jsonb_agg(jsonb_build_object(
                   'id', m.fmasterid, 'name', m.fname, 'code', coalesce(m.fcode, ''), 'group', coalesce(g.fname, ''),
                   'type', coalesce(ty.fname, ''), 'category', coalesce(ca.fname, ''), 'hsn', coalesce(m.fhsncode, ''),
                   'tax', coalesce(tx.fname, ''), 'unit', coalesce(un.fname, ''), 'barcode', coalesce(m.fbarcode, ''),
                   'sellingRate', coalesce(sr.frate, 0), 'buyingRate', coalesce(br.frate, 0), 'active', coalesce(h.fstatus, 1) <> 0)
               order by lower(coalesce(g.fname, '')), lower(m.fname))
        from public.fl_productmaster m
        join tree t on t.fmasterid = m.fgrpid
        left join public.fl_productheader h on h.company_id = c and h.fheaderid = m.fheaderid
        left join public.fl_productmaster g on g.company_id = c and g.fmasterid = m.fgrpid
        left join public.fl_productype ty on ty.company_id = c and ty.fmasterid = m.faccountype
        left join public.fl_productcategory ca on ca.company_id = c and ca.fmasterid = m.fproductcategory
        left join public.fl_taxmaster tx on tx.company_id = c and tx.fmasterid = m.ftax and m.ftax <> 0
        left join public.fl_unitconversion uc on uc.company_id = c and uc.fproductid = m.fmasterid
        left join public.fl_unitsmaster un on un.company_id = c and un.fmasterid = uc.funit1
        left join lateral (
            select r.frate from public.fl_ratemaster r
            where r.company_id = c and r.fprodid = m.fmasterid and r.faccounttype = 1 and r.fpricebookid = 1 and r.faccountid = 0
              and r.fcostcenterid = 0 and r.fdate <= today
            order by r.fdate desc, r.fmasterid desc limit 1) sr on true
        left join lateral (
            select r.frate from public.fl_ratemaster r
            where r.company_id = c and r.fprodid = m.fmasterid and r.faccounttype = 2 and r.fpricebookid = 1 and r.faccountid = 0
              and r.fcostcenterid = 0 and r.fdate <= today
            order by r.fdate desc, r.fmasterid desc limit 1) br on true
        where m.company_id = c and m.fisgrp = 0 and m.fmasterid <> 0), '[]'::jsonb);
end
$$;

revoke all on function public.master_group_report(uuid, text, integer) from public, anon;
grant execute on function public.master_group_report(uuid, text, integer) to authenticated;
