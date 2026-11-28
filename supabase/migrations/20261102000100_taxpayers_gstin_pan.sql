-- Taxpayer types SEZ Developer and Unregistered, in every company and the template (new companies copy it).
-- An account of business type B2B or B2C needs no GSTIN or PAN; a GSTIN or PAN that is entered must have 15 / 10
-- characters (or HOLD), whatever the account.

insert into public.fl_taxpayer (company_id, fmasterid, fseqid, fname, fcode, fgrpid, fuser, fstatus, fcreationdt, fcreationtime, flasteditdt, flastedittime)
select t.company_id, t.top + n.k, t.top + n.k, n.name, '', 0, 1, 1, current_date, now()::timestamp, current_date, now()::timestamp
from (select company_id, max(fmasterid) as top from public.fl_taxpayer group by company_id) t
cross join (values (1, 'SEZ Developer'), (2, 'Unregistered')) n (k, name)
where not exists (select 1 from public.fl_taxpayer x where x.company_id = t.company_id and lower(btrim(x.fname)) = lower(n.name));

-- p_input: {id, name, code, parentId, printName, isActive, accountTypeId, taxpayerId, businessTypeId, gstin, pan,
--           countryCode, mobile, extension, phone, email, address, pin, cityId, stateId, countryId, creditLimit,
--           creditDays, paymentTermsId, tamilName, custom: {"1": "..."}}
-- Returns {ok: true, id} or {ok: false, errors: {field: message}} / {ok: false, message}.
create or replace function public.save_account(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c        uuid := app.require_company(p_company_id);
    i        jsonb := coalesce(p_input, '{}');
    errs     jsonb := '{}';
    id_      integer := coalesce((i ->> 'id')::integer, 0);
    stored   jsonb;
    s        jsonb;
    m        jsonb;
    name_    text := btrim(coalesce(i ->> 'name', ''));
    code_    text := btrim(coalesce(i ->> 'code', ''));
    parent   integer := coalesce((i ->> 'parentId')::integer, 0);
    acc      integer := coalesce((i ->> 'accountTypeId')::integer, 0);
    tp       integer := coalesce((i ->> 'taxpayerId')::integer, 0);
    bt       integer := coalesce((i ->> 'businessTypeId')::integer, 0);
    g        integer;
    party    boolean;
    b2bc     boolean;
    v        jsonb := '{}';
    custom   jsonb;
    me       record;
    now_     timestamp;
    k        text;
    t        text;
    rr       record;
begin
    if id_ > 0 then
        select to_jsonb(x) into stored from public.fl_customermaster x where x.company_id = c and x.fmasterid = id_ and x.fmasterid <> 0;
        if stored is null then
            return jsonb_build_object('ok', false, 'message', 'Account not found. It may have been deleted.');
        end if;
        if (stored ->> 'fisgrp')::integer = 1 then
            return jsonb_build_object('ok', false, 'message', 'Edit account groups in the web app.');
        end if;
    end if;
    if not app.has_right(c, 'Account Master', case when id_ > 0 then 'edit' else 'add' end) then
        return jsonb_build_object('ok', false, 'message', case when id_ > 0 then 'You don''t have rights to edit this Name.' else 'You don''t have rights to save this Name.' end);
    end if;
    s := app.master_settings(c, 'fl_customermastersettings');
    m := s -> 'modes';

    -- Hidden / read-only fields keep what is stored (or the default on create).
    for k, t in select * from (values ('fcode', 'code'), ('fgrpid', 'parentId'), ('fprintname', 'printName'), ('fmobile', 'mobile'),
                                      ('falterphone', 'phone'), ('femail', 'email'), ('faddress', 'address'), ('fpincode', 'pin'), ('fcity', 'cityId'),
                                      ('fstate', 'stateId'), ('fcountry', 'countryId'), ('fgstin', 'gstin'), ('fpan', 'pan'), ('ftamilname', 'tamilName'),
                                      ('faccountype', 'accountTypeId'), ('ftypeoftexpayer', 'taxpayerId'), ('fbusinesstype', 'businessTypeId'),
                                      ('fcreditlimit', 'creditLimit'), ('fcreditdays', 'creditDays'), ('fpaymentterms', 'paymentTermsId')) x loop
        if not app.mode_editable(m ->> k) and (stored is not null or k not in ('fgrpid', 'faccountype', 'ftypeoftexpayer', 'fbusinesstype')) then
            i := i || jsonb_build_object(t, stored -> (case k when 'fpaymentterms' then 'fpayterms' else k end));
        end if;
    end loop;
    if (s -> 'sets' ->> '2') <> '1' then
        i := i || jsonb_build_object('tamilName', coalesce(stored ->> 'ftamilname', ''));
    end if;
    name_ := btrim(coalesce(i ->> 'name', ''));
    code_ := btrim(coalesce(i ->> 'code', ''));
    parent := coalesce((i ->> 'parentId')::integer, 0);
    acc := coalesce((i ->> 'accountTypeId')::integer, 0);
    tp := coalesce((i ->> 'taxpayerId')::integer, 0);
    bt := coalesce((i ->> 'businessTypeId')::integer, 0);
    party := acc in (7, 8, 9);
    -- B2B / B2C: GSTIN and PAN are not required.
    b2bc := exists (select 1 from public.fl_businesstype where company_id = c and fmasterid = bt and upper(btrim(fname)) in ('B2B', 'B2C'));

    if name_ = '' then errs := app.err(errs, 'name', 'Enter Name'); end if;
    if length(name_) > 100 then errs := app.err(errs, 'name', 'At most 100 characters.'); end if;
    if length(code_) > 50 then errs := app.err(errs, 'code', 'At most 50 characters.'); end if;
    -- Mandatory fields of the settings: only for customers / suppliers.
    if party then
        for rr in select * from (values ('fcode', 'code', 'Enter Code'), ('fprintname', 'printName', 'Enter Print Description'), ('fmobile', 'mobile', 'Enter Mobile'),
                                        ('falterphone', 'phone', 'Enter Phone'), ('femail', 'email', 'Enter Email'), ('faddress', 'address', 'Enter Address'),
                                        ('fpincode', 'pin', 'Enter Pin'), ('fcity', 'cityId', 'Select City'), ('fstate', 'stateId', 'Select State'),
                                        ('fcountry', 'countryId', 'Select Country'), ('fgstin', 'gstin', 'Enter GSTIN'), ('fpan', 'pan', 'Enter PAN')) x (setting, field, msg) loop
            if app.mode_mandatory(m ->> rr.setting) and app.mode_editable(m ->> rr.setting) and coalesce(nullif(btrim(i ->> rr.field), ''), '0') = '0'
               and not (b2bc and rr.setting in ('fgstin', 'fpan')) then
                errs := app.err(errs, rr.field, rr.msg);
            end if;
        end loop;
    end if;
    -- The group: an account group of this master.
    if (stored is null or (stored ->> 'fgrpid')::integer <> parent)
       and not exists (select 1 from public.fl_customermaster where company_id = c and fmasterid = parent and fisgrp = 1) then
        errs := app.err(errs, 'parentId', 'Select Group');
    end if;
    if exists (select 1 from public.fl_customermaster where company_id = c and lower(btrim(fname)) = lower(name_) and fmasterid <> id_) then
        errs := app.err(errs, 'name', 'Duplicate Name Found.');
    end if;
    if code_ <> '' and exists (select 1 from public.fl_customermaster where company_id = c and lower(btrim(fcode)) = lower(code_) and fmasterid <> id_) then
        errs := app.err(errs, 'code', 'Duplicate Code Found.');
    end if;
    -- Lookups: an active choice, or what is stored.
    if coalesce((i ->> 'cityId')::integer, 0) <> 0 and (i ->> 'cityId')::integer is distinct from (stored ->> 'fcity')::integer
       and not exists (select 1 from public.fl_city where company_id = c and fmasterid = (i ->> 'cityId')::integer and fstatus <> 0) then
        errs := app.err(errs, 'cityId', 'Select City');
    end if;
    if coalesce((i ->> 'stateId')::integer, 0) <> 0 and (i ->> 'stateId')::integer is distinct from (stored ->> 'fstate')::integer
       and not exists (select 1 from public.fl_state where company_id = c and fmasterid = (i ->> 'stateId')::integer and fstatus <> 0) then
        errs := app.err(errs, 'stateId', 'Select State');
    end if;
    if coalesce((i ->> 'countryId')::integer, 0) <> 0 and (i ->> 'countryId')::integer is distinct from (stored ->> 'fcountry')::integer
       and not exists (select 1 from public.fl_country where company_id = c and fmasterid = (i ->> 'countryId')::integer and fstatus <> 0) then
        errs := app.err(errs, 'countryId', 'Select Country');
    end if;
    -- frm_account_master save rules.
    if acc = 0 or (acc is distinct from (stored ->> 'faccountype')::integer
                   and not exists (select 1 from public.fl_accountype where company_id = c and fmasterid = acc and fstatus <> 0)) then
        errs := app.err(errs, 'accountTypeId', 'Select Account Type');
    end if;
    select coalesce(faccountype, 0) into g from public.fl_customermaster where company_id = c and fmasterid = parent;
    g := coalesce(g, 0);
    if acc <> 0 and g <> 0 and (acc > 12) <> (g > 12) then
        errs := app.err(errs, 'parentId', 'Group Type Mismatch Cannot be Added');
    end if;
    if btrim(coalesce(i ->> 'email', '')) <> '' and btrim(i ->> 'email') !~ '^[^@\s]+@[^@\s]+\.[^@\s]+$' then
        errs := app.err(errs, 'email', 'Invalid Email');
    end if;
    if tp = 0 or (tp is distinct from (stored ->> 'ftypeoftexpayer')::integer
                  and not exists (select 1 from public.fl_taxpayer where company_id = c and fmasterid = tp and fstatus <> 0)) then
        errs := app.err(errs, 'taxpayerId', 'Select Taxpayer');
    end if;
    if bt = 0 or (bt is distinct from (stored ->> 'fbusinesstype')::integer
                  and not exists (select 1 from public.fl_businesstype where company_id = c and fmasterid = bt and fstatus <> 0)) then
        errs := app.err(errs, 'businessTypeId', 'Select Business Type');
    end if;
    if party and tp <> 10 and not b2bc and btrim(coalesce(i ->> 'gstin', '')) = '' then
        errs := app.err(errs, 'gstin', 'Enter GSTIN');
    elsif btrim(coalesce(i ->> 'gstin', '')) <> '' and length(btrim(i ->> 'gstin')) <> 15 and upper(btrim(i ->> 'gstin')) <> 'HOLD' then
        errs := app.err(errs, 'gstin', 'GSTIN must have 15 characters');
    end if;
    if party and tp = 10 and not b2bc and btrim(coalesce(i ->> 'pan', '')) = '' then
        errs := app.err(errs, 'pan', 'Enter PAN');
    elsif btrim(coalesce(i ->> 'pan', '')) <> '' and length(btrim(i ->> 'pan')) <> 10 and upper(btrim(i ->> 'pan')) <> 'HOLD' then
        errs := app.err(errs, 'pan', 'PAN must have 10 characters');
    end if;
    if party and coalesce((i ->> 'cityId')::integer, 0) = 0 then errs := app.err(errs, 'cityId', 'Select City'); end if;
    if party and coalesce((i ->> 'stateId')::integer, 0) = 0 then errs := app.err(errs, 'stateId', 'Select State'); end if;
    if party and coalesce((i ->> 'countryId')::integer, 0) = 0 then errs := app.err(errs, 'countryId', 'Select Country'); end if;
    if (btrim(coalesce(i ->> 'extension', '')) = '') <> (btrim(coalesce(i ->> 'phone', '')) = '') then
        errs := app.err(errs, 'phone', 'Extn Or Phone No Must be Enter');
    end if;
    if (btrim(coalesce(i ->> 'countryCode', '')) = '') <> (btrim(coalesce(i ->> 'mobile', '')) = '') then
        errs := app.err(errs, 'mobile', 'CountryCode Or Mobile No Must be Enter');
    end if;
    if (acc = 16) <> (g = 16) then errs := app.err(errs, 'parentId', 'Select Purchase Account Group'); end if;
    if (acc = 17) <> (g = 17) then errs := app.err(errs, 'parentId', 'Select Sales Account Group'); end if;
    if coalesce((i ->> 'paymentTermsId')::integer, 0) <> 0 and (i ->> 'paymentTermsId')::integer is distinct from (stored ->> 'fpayterms')::integer
       and not exists (select 1 from public.fl_paymentterms where company_id = c and fmasterid = (i ->> 'paymentTermsId')::integer and fmasterid <> 0) then
        errs := app.err(errs, 'paymentTermsId', 'Select Payment Terms');
    end if;
    select x.errors, x.custom into errs, custom
    from app.master_custom(s, i, (select to_jsonb(cu) from public.fl_customermastercustom cu where cu.company_id = c and cu.fcustomid = id_), party, errs) x;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    select * into me from app.manishee_user(c);
    select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;
    v := jsonb_build_object('fname', name_, 'fcode', code_, 'fgrpid', parent, 'fprintname', btrim(coalesce(i ->> 'printName', '')),
        'fcountrycode', btrim(coalesce(i ->> 'countryCode', '')), 'fmobile', btrim(coalesce(i ->> 'mobile', '')), 'fextn', btrim(coalesce(i ->> 'extension', '')),
        'falterphone', btrim(coalesce(i ->> 'phone', '')), 'femail', btrim(coalesce(i ->> 'email', '')), 'faddress', btrim(coalesce(i ->> 'address', '')),
        'fpincode', btrim(coalesce(i ->> 'pin', '')), 'fcity', coalesce((i ->> 'cityId')::integer, 0), 'fstate', coalesce((i ->> 'stateId')::integer, 0),
        'fcountry', coalesce((i ->> 'countryId')::integer, 0), 'fgstin', upper(btrim(coalesce(i ->> 'gstin', ''))), 'fpan', upper(btrim(coalesce(i ->> 'pan', ''))),
        'ftamilname', btrim(coalesce(i ->> 'tamilName', '')), 'fisgrp', 0, 'faccountype', acc, 'ftypeoftexpayer', tp, 'fbusinesstype', bt,
        'fcreditlimit', coalesce((i ->> 'creditLimit')::float8, 0), 'fcreditdays', coalesce((i ->> 'creditDays')::float8, 0),
        'fpayterms', coalesce((i ->> 'paymentTermsId')::integer, 0));
    if stored is null or (stored ->> 'fgrpid')::integer <> parent then
        v := v || jsonb_build_object('fgtype', g);
    end if;
    if stored is null then
        id_ := app.next_company_id(c, 'fl_customermaster');
        perform app.insert_row('fl_customermaster', v || jsonb_build_object('company_id', c, 'fmasterid', id_, 'fheaderid', id_, 'fcustomid', id_,
                                                                            'fattid', id_, 'fdefaultacc', 0, 'fdob', '1900-01-01', 'fannivarsary', '1900-01-01'));
        perform app.insert_row('fl_customerheader', jsonb_build_object('company_id', c, 'fheaderid', id_, 'fuser', me.user_id, 'fuserc', me.user_id,
            'fstatus', case when coalesce((i ->> 'isActive')::boolean, true) then 1 else 0 end, 'fcreationdt', now_::date, 'fcreationtime', now_,
            'flasteditdt', now_::date, 'flastedittime', now_));
        perform app.insert_row('fl_customermastercustom', jsonb_build_object('company_id', c, 'fcustomid', id_) || custom);
        perform app.insert_row('fl_customermasterattach', jsonb_build_object('company_id', c, 'fattid', id_));
        perform app.insert_in_sequence(c, 'fl_customermaster', id_, parent);
    else
        update public.fl_customermaster x set (fname, fcode, fgrpid, fprintname, fcountrycode, fmobile, fextn, falterphone, femail, faddress, fpincode,
               fcity, fstate, fcountry, fgstin, fpan, ftamilname, faccountype, ftypeoftexpayer, fbusinesstype, fcreditlimit, fcreditdays, fpayterms, fgtype) =
            (select r.fname, r.fcode, r.fgrpid, r.fprintname, r.fcountrycode, r.fmobile, r.fextn, r.falterphone, r.femail, r.faddress, r.fpincode,
                    r.fcity, r.fstate, r.fcountry, r.fgstin, r.fpan, r.ftamilname, r.faccountype, r.ftypeoftexpayer, r.fbusinesstype, r.fcreditlimit,
                    r.fcreditdays, r.fpayterms, coalesce(r.fgtype, x.fgtype)
             from jsonb_populate_record(null::public.fl_customermaster, v) r)
        where x.company_id = c and x.fmasterid = id_;
        insert into public.fl_customerheader (company_id, fheaderid, fuser, fstatus, fcreationdt, fcreationtime, flasteditdt, flastedittime, fuserc)
        values (c, id_, me.user_id, 1, '1900-01-01', '1900-01-01', '1900-01-01', '1900-01-01', me.user_id) on conflict do nothing;
        update public.fl_customerheader set fstatus = case when coalesce((i ->> 'isActive')::boolean, true) then 1 else 0 end, fuser = me.user_id,
               flasteditdt = now_::date, flastedittime = now_
        where company_id = c and fheaderid = id_;
        delete from public.fl_customermastercustom where company_id = c and fcustomid = id_;
        perform app.insert_row('fl_customermastercustom', jsonb_build_object('company_id', c, 'fcustomid', id_) || custom);
        insert into public.fl_customermasterattach (company_id, fattid, fimage1, fimage2, fimage3, fimage4, fimage5)
        values (c, id_, '', '', '', '', '') on conflict do nothing;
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
