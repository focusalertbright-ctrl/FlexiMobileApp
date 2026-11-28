-- Account Master and Product Master records on Supabase: the web's create / edit / delete
-- (Manishee.Services/TreeMasters/TreeMasterService.cs, Manishee.Data/TreeMasters/TreeMasterRepository.cs; the desktop's
-- InsertCustomermaster / InsertProductmaster SPs). Company-scoped, SECURITY INVOKER (RLS applies), one transaction each.
--
-- A record is its master row plus the header (status, created / edited), custom and attachment rows, all with the
-- record's id; a product also its unit conversion and Rate Master rows. Groups, moving records between groups and
-- pictures stay in the web app for now. Lists and lookups are read straight from the tables / flview_* views.

-- Master Settings: the field modes of a tree master (fl_customermastersettings / fl_productmastersettings row 0),
-- {fcode: 'Mandatory', ...} with the "...View" suffix removed, plus fsetN and the custom fields.
create or replace function app.master_settings(p_company uuid, p_table text)
returns jsonb
language plpgsql
stable
set search_path = ''
as $$
declare
    r jsonb;
begin
    execute format('select to_jsonb(s) - ''company_id'' from public.%I s where s.company_id = $1 and s.fmasterid = 0', p_table) into r using p_company;
    r := coalesce(r, '{}');
    return jsonb_build_object(
        'modes', (select coalesce(jsonb_object_agg(left(k, length(k) - 4), btrim(coalesce(r ->> k, ''))), '{}')
                  from jsonb_object_keys(r) k where k like '%view' and k not like 'fcustom%' and k not like 'fimage%'),
        'sets', (select coalesce(jsonb_object_agg(n::text, btrim(coalesce(r ->> ('fset' || n), ''))), '{}') from generate_series(1, 15) n),
        'title', btrim(coalesce(r ->> 'ftitle', '')),
        'customFields', (select coalesce(jsonb_agg(jsonb_build_object('slot', i, 'label', btrim(r ->> ('fcustom' || i || 'text')),
                                    'dtype', btrim(coalesce(r ->> ('fcustom' || i || 'dtype'), '')), 'view', btrim(coalesce(r ->> ('fcustom' || i || 'view'), '')))
                                    order by i), '[]')
                         from generate_series(1, 10) i
                         where btrim(coalesce(r ->> 'ftitle', '')) <> '' and btrim(coalesce(r ->> ('fcustom' || i || 'text'), '')) <> ''));
end
$$;

create or replace function public.master_settings(p_company_id uuid, p_master text)
returns jsonb
language sql
stable
set search_path = ''
as $$
    select app.master_settings(app.require_company(p_company_id),
        case p_master when 'account' then 'fl_customermastersettings' when 'product' then 'fl_productmastersettings'
             else 'unknown master ' || p_master end)
$$;

-- The tree order of the desktop (UpdateAccountsSequence): a new record goes straight after its group and every later
-- record moves down one.
create or replace function app.insert_in_sequence(p_company uuid, p_table text, p_id integer, p_parent integer)
returns void
language plpgsql
set search_path = ''
as $$
declare
    seq integer;
begin
    execute format('select coalesce(fseqid, 0) + 1 from public.%I where company_id = $1 and fmasterid = $2', p_table) into seq using p_company, p_parent;
    seq := coalesce(seq, 1);
    execute format($q$
        update public.%1$I m set fseqid = s.newseq
        from (select fmasterid, $3 + row_number() over (order by fseqid, fmasterid) as newseq from public.%1$I
              where company_id = $1 and fseqid >= $3 and fmasterid <> $2 and fmasterid <> 0) s
        where m.company_id = $1 and m.fmasterid = s.fmasterid $q$, p_table) using p_company, p_id, seq;
    execute format('update public.%I set fseqid = $3 where company_id = $1 and fmasterid = $2', p_table) using p_company, p_id, seq;
end
$$;

-- A mode is "Mandatory" / "ReadOnly and Mandatory"; editable unless Hidden / ReadOnly*.
create or replace function app.mode_mandatory(p_mode text) returns boolean language sql immutable as $$ select coalesce(p_mode, '') in ('Mandatory', 'ReadOnly and Mandatory') $$;
create or replace function app.mode_editable(p_mode text) returns boolean language sql immutable as $$ select coalesce(p_mode, '') not in ('Hidden', 'ReadOnly', 'ReadOnly and Mandatory') $$;

-- The custom fields fcustom1..10 of a master record, checked as the web checks them; stored values kept for slots the
-- settings do not show.
create or replace function app.master_custom(p_settings jsonb, p_input jsonb, p_stored jsonb, p_enforce boolean, inout errors jsonb, out custom jsonb)
language plpgsql
immutable
as $$
declare
    f jsonb;
    v text;
begin
    custom := '{}';
    for i in 1 .. 10 loop
        custom := custom || jsonb_build_object('fcustom' || i, coalesce(p_stored ->> ('fcustom' || i), ''));
    end loop;
    for f in select e from jsonb_array_elements(p_settings -> 'customFields') e loop
        if not app.mode_editable(f ->> 'view') then continue; end if;
        v := btrim(coalesce(p_input -> 'custom' ->> (f ->> 'slot'), ''));
        if v = '' and p_enforce and app.mode_mandatory(f ->> 'view') then
            errors := app.err(errors, 'custom.' || (f ->> 'slot'), case when f ->> 'dtype' = 'Combobox' then 'Select ' else 'Enter ' end || (f ->> 'label'));
        elsif v <> '' and f ->> 'dtype' = 'Number' and v !~ '^[+-]?\d+$'
           or v <> '' and f ->> 'dtype' = 'Decimal' and v !~ '^[+-]?(\d+\.?\d*|\.\d+)$'
           or v <> '' and f ->> 'dtype' in ('Date', 'Masked Date') and v !~ '^\d{4}-\d{2}-\d{2}$' then
            errors := app.err(errors, 'custom.' || (f ->> 'slot'), 'Enter a valid ' || (f ->> 'label'));
        end if;
        custom := custom || jsonb_build_object('fcustom' || (f ->> 'slot'), v);
    end loop;
end
$$;

-- ---------------------------------------------------------------- Account Master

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

    if name_ = '' then errs := app.err(errs, 'name', 'Enter Name'); end if;
    if length(name_) > 100 then errs := app.err(errs, 'name', 'At most 100 characters.'); end if;
    if length(code_) > 50 then errs := app.err(errs, 'code', 'At most 50 characters.'); end if;
    -- Mandatory fields of the settings: only for customers / suppliers.
    if party then
        for rr in select * from (values ('fcode', 'code', 'Enter Code'), ('fprintname', 'printName', 'Enter Print Description'), ('fmobile', 'mobile', 'Enter Mobile'),
                                        ('falterphone', 'phone', 'Enter Phone'), ('femail', 'email', 'Enter Email'), ('faddress', 'address', 'Enter Address'),
                                        ('fpincode', 'pin', 'Enter Pin'), ('fcity', 'cityId', 'Select City'), ('fstate', 'stateId', 'Select State'),
                                        ('fcountry', 'countryId', 'Select Country'), ('fgstin', 'gstin', 'Enter GSTIN'), ('fpan', 'pan', 'Enter PAN')) x (setting, field, msg) loop
            if app.mode_mandatory(m ->> rr.setting) and app.mode_editable(m ->> rr.setting) and coalesce(nullif(btrim(i ->> rr.field), ''), '0') = '0' then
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
    if party and tp <> 10 and btrim(coalesce(i ->> 'gstin', '')) = '' then
        errs := app.err(errs, 'gstin', 'Enter GSTIN');
    elsif party and tp <> 10 and length(btrim(i ->> 'gstin')) <> 15 and upper(btrim(i ->> 'gstin')) <> 'HOLD' then
        errs := app.err(errs, 'gstin', 'Invalid GSTIN');
    end if;
    if party and tp = 10 and btrim(coalesce(i ->> 'pan', '')) = '' then
        errs := app.err(errs, 'pan', 'Enter PAN');
    end if;
    if tp = 10 and acc = 4 and length(btrim(coalesce(i ->> 'pan', ''))) <> 10 and upper(btrim(coalesce(i ->> 'pan', ''))) <> 'HOLD' then
        errs := app.err(errs, 'pan', 'Invalid PAN');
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

-- ---------------------------------------------------------------- Product Master

-- p_input: {id, name, code, parentId, printName, isActive, productTypeId, categoryId, valuationMethodId, hsnCode,
--           warehouseId, costCenterId, reorderLevel, barcode, barcode2, rateType, priceBookId, rateDate, baseUnitId,
--           purchaseUnitId, saleUnitId, conversionUnitIds: [u, u, u], conversionValues: [x, x, x],
--           sellingRates: [r, r1, r2], buyingRates: [r, r1, r2], custom: {...}}
create or replace function public.save_product(p_company_id uuid, p_input jsonb)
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
    name_    text;
    code_    text;
    parent   integer;
    barcode  text := btrim(coalesce(i ->> 'barcode', ''));
    barcode2 text := btrim(coalesce(i ->> 'barcode2', ''));
    ptype    integer := coalesce((i ->> 'productTypeId')::integer, 0);
    cat      integer := coalesce((i ->> 'categoryId')::integer, 0);
    val      integer := coalesce((i ->> 'valuationMethodId')::integer, 0);
    book     integer := coalesce((i ->> 'priceBookId')::integer, 0);
    rate_date date := (i ->> 'rateDate')::date;
    u1       integer := coalesce((i ->> 'baseUnitId')::integer, 0);
    u2       integer := coalesce((i ->> 'purchaseUnitId')::integer, 0);
    u3       integer := coalesce((i ->> 'saleUnitId')::integer, 0);
    cu       integer[];
    cv       double precision[];
    sell     double precision[];
    buy      double precision[];
    cur      record;
    sales_tax integer;
    purchase_tax integer;
    kind     integer;
    rates    double precision[];
    rid      integer;
    custom   jsonb;
    me       record;
    now_     timestamp;
    v        jsonb;
    k        text;
    t        text;
begin
    if id_ > 0 then
        select to_jsonb(x) into stored from public.fl_productmaster x where x.company_id = c and x.fmasterid = id_ and x.fmasterid <> 0;
        if stored is null then
            return jsonb_build_object('ok', false, 'message', 'Product not found. It may have been deleted.');
        end if;
        if (stored ->> 'fisgrp')::integer = 1 then
            return jsonb_build_object('ok', false, 'message', 'Edit product groups in the web app.');
        end if;
    end if;
    if not app.has_right(c, 'Product Master', case when id_ > 0 then 'edit' else 'add' end) then
        return jsonb_build_object('ok', false, 'message', case when id_ > 0 then 'You don''t have rights to edit this Name.' else 'You don''t have rights to save this Name.' end);
    end if;
    s := app.master_settings(c, 'fl_productmastersettings');
    m := s -> 'modes';
    for k, t in select * from (values ('fcode', 'code'), ('fgrpid', 'parentId'), ('fprintname', 'printName')) x loop
        if not app.mode_editable(m ->> k) and (stored is not null or k <> 'fgrpid') then
            i := i || jsonb_build_object(t, stored -> k);
        end if;
    end loop;
    if stored is not null and not app.mode_editable(m ->> 'faccountype') then
        ptype := (stored ->> 'faccountype')::integer;
    end if;
    name_ := btrim(coalesce(i ->> 'name', ''));
    code_ := btrim(coalesce(i ->> 'code', ''));
    parent := coalesce((i ->> 'parentId')::integer, 0);
    cu := array[coalesce((i -> 'conversionUnitIds' ->> 0)::integer, 0), coalesce((i -> 'conversionUnitIds' ->> 1)::integer, 0), coalesce((i -> 'conversionUnitIds' ->> 2)::integer, 0)];
    cv := array[(i -> 'conversionValues' ->> 0)::float8, (i -> 'conversionValues' ->> 1)::float8, (i -> 'conversionValues' ->> 2)::float8];
    sell := array[coalesce((i -> 'sellingRates' ->> 0)::float8, 0), coalesce((i -> 'sellingRates' ->> 1)::float8, 0), coalesce((i -> 'sellingRates' ->> 2)::float8, 0)];
    buy := array[coalesce((i -> 'buyingRates' ->> 0)::float8, 0), coalesce((i -> 'buyingRates' ->> 1)::float8, 0), coalesce((i -> 'buyingRates' ->> 2)::float8, 0)];

    if name_ = '' then errs := app.err(errs, 'name', 'Enter Name'); end if;
    if length(name_) > 100 then errs := app.err(errs, 'name', 'At most 100 characters.'); end if;
    if length(code_) > 50 then errs := app.err(errs, 'code', 'At most 50 characters.'); end if;
    if length(btrim(coalesce(i ->> 'hsnCode', ''))) > 50 then errs := app.err(errs, 'hsnCode', 'At most 50 characters.'); end if;
    if length(barcode) > 70 or length(barcode2) > 70 then errs := app.err(errs, 'barcode', 'At most 70 characters.'); end if;
    if app.mode_mandatory(m ->> 'fcode') and app.mode_editable(m ->> 'fcode') and code_ = '' then errs := app.err(errs, 'code', 'Enter Code'); end if;
    if app.mode_mandatory(m ->> 'fprintname') and app.mode_editable(m ->> 'fprintname') and btrim(coalesce(i ->> 'printName', '')) = '' then
        errs := app.err(errs, 'printName', 'Enter Print Description');
    end if;
    if (stored is null or (stored ->> 'fgrpid')::integer <> parent)
       and not exists (select 1 from public.fl_productmaster where company_id = c and fmasterid = parent and fisgrp = 1) then
        errs := app.err(errs, 'parentId', 'Select Group');
    end if;
    if exists (select 1 from public.fl_productmaster where company_id = c and lower(btrim(fname)) = lower(name_) and fmasterid <> id_) then
        errs := app.err(errs, 'name', 'Duplicate Name Found.');
    end if;
    if code_ <> '' and exists (select 1 from public.fl_productmaster where company_id = c and lower(btrim(fcode)) = lower(code_) and fmasterid <> id_) then
        errs := app.err(errs, 'code', 'Duplicate Code Found.');
    end if;
    -- Barcodes: required by the settings (fset3 / fset4), distinct, not another product's.
    if (s -> 'sets' ->> '3') = '1' and barcode = '' then errs := app.err(errs, 'barcode', 'Enter barcode'); end if;
    if (s -> 'sets' ->> '4') = '1' and barcode2 = '' then errs := app.err(errs, 'barcode2', 'Enter barcode1'); end if;
    if barcode <> '' and barcode = barcode2 then errs := app.err(errs, 'barcode2', 'Duplicate barcode1 Found.'); end if;
    if barcode <> '' and exists (select 1 from public.fl_productmaster where company_id = c and fbarcode = barcode and fmasterid <> id_) then
        errs := app.err(errs, 'barcode', 'Duplicate barcode Found.');
    end if;
    if barcode2 <> '' and exists (select 1 from public.fl_productmaster where company_id = c and fbarcode2 = barcode2 and fmasterid <> id_) then
        errs := app.err(errs, 'barcode2', 'Duplicate barcode1 Found.');
    end if;
    if ptype = 0 or (ptype is distinct from (stored ->> 'faccountype')::integer
                     and not exists (select 1 from public.fl_productype where company_id = c and fmasterid = ptype and fstatus <> 0)) then
        errs := app.err(errs, 'productTypeId', 'Select Product Type');
    end if;
    if cat = 0 or (cat is distinct from (stored ->> 'fproductcategory')::integer
                   and not exists (select 1 from public.fl_productcategory where company_id = c and fmasterid = cat and fstatus <> 0)) then
        errs := app.err(errs, 'categoryId', 'Select Product Category');
    end if;
    if val = 0 or (val is distinct from (stored ->> 'fvaluationmethod')::integer
                   and not exists (select 1 from public.fl_productvaluationmethod where company_id = c and fmasterid = val and fstatus <> 0)) then
        errs := app.err(errs, 'valuationMethodId', 'Select Valuation Method');
    end if;
    if rate_date is null then errs := app.err(errs, 'rateDate', 'Enter Effect From Date'); end if;
    if book = 0 or not exists (select 1 from public.fl_productpricebook where company_id = c and fmasterid = book and fmasterid <> 0) then
        errs := app.err(errs, 'priceBookId', 'Select PriceBook');
    end if;
    if u1 = 0 or not exists (select 1 from public.fl_unitsmaster where company_id = c and fmasterid = u1 and fmasterid <> 0) then
        errs := app.err(errs, 'baseUnitId', 'Select Base Unit');
    end if;
    if u2 <> 0 and not exists (select 1 from public.fl_unitsmaster where company_id = c and fmasterid = u2 and fmasterid <> 0) then
        errs := app.err(errs, 'purchaseUnitId', 'Select Purchase Unit');
    end if;
    if u3 <> 0 and not exists (select 1 from public.fl_unitsmaster where company_id = c and fmasterid = u3 and fmasterid <> 0) then
        errs := app.err(errs, 'saleUnitId', 'Select Sale Unit');
    end if;
    for n in 1 .. 3 loop
        if cu[n] <> 0 and not exists (select 1 from public.fl_unitsmaster where company_id = c and fmasterid = cu[n] and fmasterid <> 0) then
            errs := app.err(errs, format('conversionUnitIds.%s', n - 1), format('Select Conversion Unit%s', n));
        elsif cu[n] <> 0 and (cv[n] is null or cv[n] <= 0) then
            errs := app.err(errs, format('conversionValues.%s', n - 1), format('Enter Conversion Unit Value%s (greater than 0) for Conversion Unit%s', n, n));
        elsif cu[n] = 0 and coalesce(cv[n], 0) <> 0 then
            errs := app.err(errs, format('conversionUnitIds.%s', n - 1), format('Select Conversion Unit%s For Conversion Unit Value%s', n, n));
        end if;
    end loop;
    if coalesce((i ->> 'warehouseId')::integer, 0) <> 0 and (i ->> 'warehouseId')::integer is distinct from (stored ->> 'fwarehouse')::integer
       and not exists (select 1 from public.fl_warehouse where company_id = c and fmasterid = (i ->> 'warehouseId')::integer and fisgrp = 0) then
        errs := app.err(errs, 'warehouseId', 'Select Warehouse');
    end if;
    if coalesce((i ->> 'costCenterId')::integer, 0) <> 0 and (i ->> 'costCenterId')::integer is distinct from (stored ->> 'fcostcenter')::integer
       and not exists (select 1 from public.fl_costcentermaster where company_id = c and fmasterid = (i ->> 'costCenterId')::integer and fisgrp = 0) then
        errs := app.err(errs, 'costCenterId', 'Select Cost Center');
    end if;
    if exists (select 1 from unnest(sell || buy) r where r < 0) then
        errs := app.err(errs, 'sellingRates', 'Rates cannot be negative');
    end if;
    select x.errors, x.custom into errs, custom
    from app.master_custom(s, i, (select to_jsonb(cu2) from public.fl_productmastercustom cu2 where cu2.company_id = c and cu2.fcustomid = id_), true, errs) x;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    -- Sales / Purchase Tax come from the rate rows in force (Rate Master); the product form does not set them.
    select (select fsalestax from public.fl_ratemaster r where r.company_id = c and r.fprodid = id_ and r.fpricebookid = book and r.faccountid = 0
              and r.fcostcenterid = 0 and r.faccounttype = 2 and r.fdate <= rate_date order by r.fdate desc, r.fmasterid desc limit 1) as buy_sales,
           (select fpurchasetax from public.fl_ratemaster r where r.company_id = c and r.fprodid = id_ and r.fpricebookid = book and r.faccountid = 0
              and r.fcostcenterid = 0 and r.faccounttype = 2 and r.fdate <= rate_date order by r.fdate desc, r.fmasterid desc limit 1) as buy_purchase,
           (select fsalestax from public.fl_ratemaster r where r.company_id = c and r.fprodid = id_ and r.fpricebookid = book and r.faccountid = 0
              and r.fcostcenterid = 0 and r.faccounttype = 1 and r.fdate <= rate_date order by r.fdate desc, r.fmasterid desc limit 1) as sell_sales,
           (select fpurchasetax from public.fl_ratemaster r where r.company_id = c and r.fprodid = id_ and r.fpricebookid = book and r.faccountid = 0
              and r.fcostcenterid = 0 and r.faccounttype = 1 and r.fdate <= rate_date order by r.fdate desc, r.fmasterid desc limit 1) as sell_purchase
    into cur;
    sales_tax := coalesce(cur.buy_sales, cur.sell_sales, (stored ->> 'ftax')::integer, 0);
    purchase_tax := coalesce(cur.buy_purchase, cur.sell_purchase, (stored ->> 'ftaxpurchase')::integer, 0);

    select * into me from app.manishee_user(c);
    select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;
    v := jsonb_build_object('fname', name_, 'fcode', code_, 'fgrpid', parent, 'fprintname', btrim(coalesce(i ->> 'printName', '')), 'fisgrp', 0,
        'faccountype', ptype, 'fproductcategory', cat, 'fvaluationmethod', val, 'fhsncode', btrim(coalesce(i ->> 'hsnCode', '')),
        'ftax', sales_tax, 'ftaxpurchase', purchase_tax, 'fwarehouse', coalesce((i ->> 'warehouseId')::integer, 0),
        'fcostcenter', coalesce((i ->> 'costCenterId')::integer, 0), 'froorder', coalesce((i ->> 'reorderLevel')::float8, 0),
        'fbarcode', barcode, 'fbarcode2', barcode2, 'fratetype', coalesce((i ->> 'rateType')::integer, 0));
    if stored is null or (stored ->> 'fgrpid')::integer <> parent then
        v := v || jsonb_build_object('fgtype', coalesce((select faccountype from public.fl_productmaster where company_id = c and fmasterid = parent), 0));
    end if;
    if stored is null then
        id_ := app.next_company_id(c, 'fl_productmaster');
        perform app.insert_row('fl_productmaster', v || jsonb_build_object('company_id', c, 'fmasterid', id_, 'fheaderid', id_, 'fcustomid', id_,
                                                                           'fattid', id_, 'fdefaultacc', 0, 'fpricebookid', 0));
        perform app.insert_row('fl_productheader', jsonb_build_object('company_id', c, 'fheaderid', id_, 'fuser', me.user_id, 'fuserc', me.user_id,
            'fstatus', case when coalesce((i ->> 'isActive')::boolean, true) then 1 else 0 end, 'fcreationdt', now_::date, 'fcreationtime', now_,
            'flasteditdt', now_::date, 'flastedittime', now_));
        perform app.insert_row('fl_productmastercustom', jsonb_build_object('company_id', c, 'fcustomid', id_) || custom);
        perform app.insert_row('fl_productmasterattach', jsonb_build_object('company_id', c, 'fattid', id_));
        perform app.insert_in_sequence(c, 'fl_productmaster', id_, parent);
    else
        update public.fl_productmaster x set (fname, fcode, fgrpid, fprintname, faccountype, fproductcategory, fvaluationmethod, fhsncode, ftax, ftaxpurchase,
               fwarehouse, fcostcenter, froorder, fbarcode, fbarcode2, fratetype, fgtype) =
            (select r.fname, r.fcode, r.fgrpid, r.fprintname, r.faccountype, r.fproductcategory, r.fvaluationmethod, r.fhsncode, r.ftax, r.ftaxpurchase,
                    r.fwarehouse, r.fcostcenter, r.froorder, r.fbarcode, r.fbarcode2, r.fratetype, coalesce(r.fgtype, x.fgtype)
             from jsonb_populate_record(null::public.fl_productmaster, v) r)
        where x.company_id = c and x.fmasterid = id_;
        insert into public.fl_productheader (company_id, fheaderid, fuser, fstatus, fcreationdt, fcreationtime, flasteditdt, flastedittime, fuserc)
        values (c, id_, me.user_id, 1, '1900-01-01', '1900-01-01', '1900-01-01', '1900-01-01', me.user_id) on conflict do nothing;
        update public.fl_productheader set fstatus = case when coalesce((i ->> 'isActive')::boolean, true) then 1 else 0 end, fuser = me.user_id,
               flasteditdt = now_::date, flastedittime = now_
        where company_id = c and fheaderid = id_;
        delete from public.fl_productmastercustom where company_id = c and fcustomid = id_;
        perform app.insert_row('fl_productmastercustom', jsonb_build_object('company_id', c, 'fcustomid', id_) || custom);
        insert into public.fl_productmasterattach (company_id, fattid, fimage1, fimage2, fimage3, fimage4, fimage5)
        values (c, id_, '', '', '', '', '') on conflict do nothing;
    end if;

    -- Units: base, purchase, sale (1:1) and three conversion units with their rate.
    insert into public.fl_unitconversion (company_id, fproductid, funit1, funit2, funit3, funit4, funit4rate, funit4decimal, funit5, funit5rate, funit5decimal,
                                          funit6, funit6rate, funit6decimal)
    values (c, id_, u1, u2, u3, cu[1], case when cu[1] = 0 then 0 else cv[1] end, 2, cu[2], case when cu[2] = 0 then 0 else cv[2] end, 2,
            cu[3], case when cu[3] = 0 then 0 else cv[3] end, 2)
    on conflict (company_id, fproductid) do update set funit1 = excluded.funit1, funit2 = excluded.funit2, funit3 = excluded.funit3,
        funit4 = excluded.funit4, funit4rate = excluded.funit4rate, funit5 = excluded.funit5, funit5rate = excluded.funit5rate,
        funit6 = excluded.funit6, funit6rate = excluded.funit6rate;

    -- Rates (Rate Master, the overall row of the price book and date): written only when they differ from those in force.
    for kind in 1 .. 2 loop
        rates := case when kind = 1 then sell else buy end;
        if exists (select 1 from public.fl_ratemaster r where r.company_id = c and r.fprodid = id_ and r.fpricebookid = book and r.faccountid = 0
                     and r.fcostcenterid = 0 and r.faccounttype = kind and r.fdate <= rate_date
                     and r.fmasterid = (select x.fmasterid from public.fl_ratemaster x where x.company_id = c and x.fprodid = id_ and x.fpricebookid = book
                                        and x.faccountid = 0 and x.fcostcenterid = 0 and x.faccounttype = kind and x.fdate <= rate_date
                                        order by x.fdate desc, x.fmasterid desc limit 1)
                     and r.frate = rates[1] and r.frate1 = rates[2] and r.frate2 = rates[3] and r.fsalestax = sales_tax and r.fpurchasetax = purchase_tax) then
            continue;
        end if;
        select fmasterid into rid from public.fl_ratemaster where company_id = c and fprodid = id_ and faccounttype = kind and fdate = rate_date
          and fpricebookid = book and faccountid = 0 and fcostcenterid = 0 order by fmasterid limit 1;
        if rid is not null then
            update public.fl_ratemaster set frate = rates[1], frate1 = rates[2], frate2 = rates[3], fsalestax = sales_tax, fpurchasetax = purchase_tax
            where company_id = c and fmasterid = rid;
        else
            perform app.insert_row('fl_ratemaster', jsonb_build_object('company_id', c, 'fmasterid', app.next_company_id(c, 'fl_ratemaster'),
                'fprodid', id_, 'fpricebookid', book, 'faccountid', 0, 'faccounttype', kind, 'fcostcenterid', 0, 'fdate', rate_date,
                'frate', rates[1], 'frate1', rates[2], 'frate2', rates[3], 'fsalestax', sales_tax, 'fpurchasetax', purchase_tax));
        end if;
    end loop;
    return jsonb_build_object('ok', true, 'id', id_);
end
$$;

-- ---------------------------------------------------------------- delete a record

-- btn_delete: not a default / top-level record, and not one any voucher, bill or rate uses ("Unable To Delete, There are
-- some transactions tagged in." - the foreign keys refuse it).
create or replace function public.delete_master(p_company_id uuid, p_master text, p_id integer)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c     uuid := app.require_company(p_company_id);
    tbl   text := case p_master when 'account' then 'fl_customermaster' when 'product' then 'fl_productmaster' end;
    pre   text := case p_master when 'account' then 'fl_customer' when 'product' then 'fl_product' end;
    r     record;
begin
    if tbl is null then
        return jsonb_build_object('ok', false, 'message', 'Unknown master ' || coalesce(p_master, ''));
    end if;
    execute format('select fmasterid, fisgrp, fgrpid, coalesce(fdefaultacc, 0) as fdefaultacc from public.%I where company_id = $1 and fmasterid = $2 and fmasterid <> 0', tbl)
        into r using c, p_id;
    if r.fmasterid is null then
        return jsonb_build_object('ok', false, 'message', 'Not found. It may have been deleted.');
    end if;
    if r.fisgrp = 1 then
        return jsonb_build_object('ok', false, 'message', 'Delete groups in the web app.');
    end if;
    if not app.has_right(c, case p_master when 'account' then 'Account Master' else 'Product Master' end, 'delete') then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to delete this Name.');
    end if;
    if r.fdefaultacc <> 0 or r.fgrpid < 0 then
        return jsonb_build_object('ok', false, 'message', 'Default Account Cannot be Delete');
    end if;
    if p_master = 'account' and exists (select 1 from public.fl_data where company_id = c and (fdebitacc = p_id or fcreditacc = p_id))
       or p_master = 'product' and exists (select 1 from public.fl_data where company_id = c and fprodid = p_id) then
        return jsonb_build_object('ok', false, 'message', 'Unable To Delete, There are some transactions tagged in.');
    end if;
    begin
        if p_master = 'product' then
            delete from public.fl_ratemaster where company_id = c and fprodid = p_id;
            delete from public.fl_unitconversion where company_id = c and fproductid = p_id;
        end if;
        execute format('delete from public.%I where company_id = $1 and fcustomid = $2', pre || 'mastercustom') using c, p_id;
        execute format('delete from public.%I where company_id = $1 and fattid = $2', pre || 'masterattach') using c, p_id;
        execute format('delete from public.%I where company_id = $1 and fmasterid = $2', tbl) using c, p_id;
        execute format('delete from public.%I where company_id = $1 and fheaderid = $2', pre || 'header') using c, p_id;
        set constraints all immediate;
    exception when foreign_key_violation then
        return jsonb_build_object('ok', false, 'message', 'Unable To Delete, There are some transactions tagged in.');
    end;
    return jsonb_build_object('ok', true);
end
$$;

revoke all on function app.master_settings(uuid, text), app.insert_in_sequence(uuid, text, integer, integer), app.mode_mandatory(text),
    app.mode_editable(text), app.master_custom(jsonb, jsonb, jsonb, boolean, jsonb) from public, anon;
grant execute on function app.master_settings(uuid, text), app.insert_in_sequence(uuid, text, integer, integer), app.mode_mandatory(text),
    app.mode_editable(text), app.master_custom(jsonb, jsonb, jsonb, boolean, jsonb) to authenticated, service_role;
revoke all on function public.master_settings(uuid, text), public.save_account(uuid, jsonb), public.save_product(uuid, jsonb),
    public.delete_master(uuid, text, integer) from public, anon;
grant execute on function public.master_settings(uuid, text), public.save_account(uuid, jsonb), public.save_product(uuid, jsonb),
    public.delete_master(uuid, text, integer) to authenticated;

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
