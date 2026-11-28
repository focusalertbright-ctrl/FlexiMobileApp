-- Product Master from the app: a Tax box. save_product takes an optional taxId (fl_taxmaster), the product's sales and
-- purchase tax (ftax, ftaxpurchase and its Rate Master rows); without it the tax stays as before (the rate rows in force).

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
    tax_     integer := (i ->> 'taxId')::integer;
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
    if tax_ is not null and tax_ <> 0 and not exists (select 1 from public.fl_taxmaster where company_id = c and fmasterid = tax_) then
        errs := app.err(errs, 'taxId', 'Select Tax');
    end if;
    if exists (select 1 from unnest(sell || buy) r where r < 0) then
        errs := app.err(errs, 'sellingRates', 'Rates cannot be negative');
    end if;
    select x.errors, x.custom into errs, custom
    from app.master_custom(s, i, (select to_jsonb(cu2) from public.fl_productmastercustom cu2 where cu2.company_id = c and cu2.fcustomid = id_), true, errs) x;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    -- Sales / Purchase Tax: the app's Tax (taxId, both), else the rate rows in force (Rate Master), else as stored.
    select (select fsalestax from public.fl_ratemaster r where r.company_id = c and r.fprodid = id_ and r.fpricebookid = book and r.faccountid = 0
              and r.fcostcenterid = 0 and r.faccounttype = 2 and r.fdate <= rate_date order by r.fdate desc, r.fmasterid desc limit 1) as buy_sales,
           (select fpurchasetax from public.fl_ratemaster r where r.company_id = c and r.fprodid = id_ and r.fpricebookid = book and r.faccountid = 0
              and r.fcostcenterid = 0 and r.faccounttype = 2 and r.fdate <= rate_date order by r.fdate desc, r.fmasterid desc limit 1) as buy_purchase,
           (select fsalestax from public.fl_ratemaster r where r.company_id = c and r.fprodid = id_ and r.fpricebookid = book and r.faccountid = 0
              and r.fcostcenterid = 0 and r.faccounttype = 1 and r.fdate <= rate_date order by r.fdate desc, r.fmasterid desc limit 1) as sell_sales,
           (select fpurchasetax from public.fl_ratemaster r where r.company_id = c and r.fprodid = id_ and r.fpricebookid = book and r.faccountid = 0
              and r.fcostcenterid = 0 and r.faccounttype = 1 and r.fdate <= rate_date order by r.fdate desc, r.fmasterid desc limit 1) as sell_purchase
    into cur;
    sales_tax := coalesce(tax_, cur.buy_sales, cur.sell_sales, (stored ->> 'ftax')::integer, 0);
    purchase_tax := coalesce(tax_, cur.buy_purchase, cur.sell_purchase, (stored ->> 'ftaxpurchase')::integer, 0);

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

-- The isolation guard after every migration.
do $$
declare
    problems text;
begin
    select string_agg(object || ': ' || problem, E'
') into problems from app.tenant_isolation_problems();
    if problems is not null then
        raise exception E'Company isolation check failed:
%', problems;
    end if;
end
$$;
