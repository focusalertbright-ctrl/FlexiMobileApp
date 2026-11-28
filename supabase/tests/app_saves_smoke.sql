-- Smoke test of every master and voucher the mobile app can add, in every customer company, as that company's owner,
-- on the linked database in one transaction that is rolled back (nothing is kept):
--     npx -y supabase@2.119.0 db query --linked -f supabase/tests/app_saves_smoke.sql
-- Masters are new records built as the app's "new" forms build them; vouchers are the company's latest voucher of each
-- type the app enters, saved again as a new one (no adjustments). Each row: company, step, result. "ok" saved,
-- "refused: ..." is the server's own message to the user (a validation, a plan limit, a read-only company whose trial
-- or plan has ended), "ERROR: ..." is a fault.
-- The last row counts the ERRORs (0 to pass).

begin;

create temp table t_out (n serial, company text, step text, result text);
grant all on t_out to authenticated;
grant all on sequence t_out_n_seq to authenticated;

create function pg_temp.res(r jsonb) returns text language sql as $f$
  select case when coalesce(r ->> 'ok', 'false') = 'true' then 'ok' else 'refused: ' || coalesce(r ->> 'message', (r -> 'errors')::text, r::text) end
$f$;
grant execute on all functions in schema pg_temp to authenticated;

do $d$
declare
  co record;
  c uuid;
  tag text := 'ZZ Smoke ' || floor(random() * 1e6)::text;
  r jsonb;
  inp jsonb;
  v record;
  step text;
  grp int; ptype int; acgrp int; unit int; tax int; city record;
begin
  for co in
    select cu.company_id, cu.user_id, c2.name
    from public.company_users cu join public.companies c2 on c2.id = cu.company_id
    where cu.role = 'owner' and cu.is_active and not c2.is_template and c2.status = 1
    order by c2.created_at
  loop
    c := co.company_id;
    update public.profiles set company_id = c where id = co.user_id;
    perform set_config('request.jwt.claims', json_build_object('sub', co.user_id, 'role', 'authenticated')::text, true);
    execute 'set local role authenticated';

    -- Product group, as ProductRepository.newGroup: under group 1, product type Finished Good (else the first type).
    begin
      step := 'product group';
      select fmasterid into ptype from public.fl_productype where company_id = c and fstatus <> 0 and fmasterid <> 0
        order by (lower(fname) = 'finished good') desc, fmasterid limit 1;
      r := public.save_product_group(c, jsonb_build_object('name', tag || ' grp', 'code', '', 'printName', '', 'parentId', 1,
             'productTypeId', ptype, 'isActive', true));
      insert into t_out (company, step, result) values (co.name, step, pg_temp.res(r));
      grp := coalesce((r ->> 'id')::int, 1);
    exception when others then insert into t_out (company, step, result) values (co.name, step, case when sqlerrm like '%Read-Only mode%' then 'refused: ' else 'ERROR: ' end || sqlerrm); grp := 1;
    end;

    -- Product in that group.
    begin
      step := 'product';
      select fmasterid into unit from public.fl_unitsmaster where company_id = c and fmasterid <> 0 order by (fmasterid = 22) desc, fmasterid limit 1;
      select fmasterid into tax from public.fl_taxmaster where company_id = c and fmasterid <> 0 order by fmasterid limit 1;
      r := public.save_product(c, jsonb_build_object('id', 0, 'name', tag || ' item', 'code', '', 'parentId', grp, 'printName', '', 'isActive', true,
             'productTypeId', ptype, 'categoryId', 1, 'valuationMethodId', 1, 'hsnCode', '', 'taxId', tax, 'barcode', '', 'priceBookId',
             coalesce((select min(fmasterid) from public.fl_productpricebook where company_id = c and fmasterid <> 0), 0),
             'rateDate', current_date, 'baseUnitId', unit, 'purchaseUnitId', 1, 'saleUnitId', 1, 'conversionUnitIds', '[0,0,0]'::jsonb,
             'conversionValues', '[null,null,null]'::jsonb, 'sellingRates', '[10,0,0]'::jsonb, 'buyingRates', '[8,0,0]'::jsonb,
             'barcode2', '', 'warehouseId', 0, 'costCenterId', 0, 'reorderLevel', 0, 'rateType', 0, 'custom', '{}'::jsonb));
      insert into t_out (company, step, result) values (co.name, step, pg_temp.res(r));
    exception when others then insert into t_out (company, step, result) values (co.name, step, case when sqlerrm like '%Read-Only mode%' then 'refused: ' else 'ERROR: ' end || sqlerrm);
    end;

    -- Account group under a customer group; then a customer under it, with an existing customer's city.
    begin
      step := 'account group';
      r := null;
      select fmasterid into acgrp from public.fl_customermaster where company_id = c and fisgrp = 1 and faccountype = 7 order by fmasterid limit 1;
      r := public.save_account_group(c, jsonb_build_object('name', tag || ' accgrp', 'parentId', acgrp, 'accountTypeId', 7, 'isActive', true));
      insert into t_out (company, step, result) values (co.name, step, pg_temp.res(r));
      acgrp := coalesce((r ->> 'id')::int, acgrp);
    exception when others then insert into t_out (company, step, result) values (co.name, step, case when sqlerrm like '%Read-Only mode%' then 'refused: ' else 'ERROR: ' end || sqlerrm);
    end;
    -- The group edited as the app's group form saves it (loaded with account_group); a built-in group is refused.
    begin
      step := 'account group edit';
      if (r ->> 'ok') = 'true' then
        r := public.account_group(c, acgrp);
        r := public.save_account_group(c, jsonb_build_object('id', acgrp, 'name', tag || ' accgrp2', 'code', r ->> 'code',
               'parentId', (r ->> 'parentId')::int, 'accountTypeId', (r ->> 'accountTypeId')::int, 'isActive', true));
        insert into t_out (company, step, result) values (co.name, step, pg_temp.res(r));
      end if;
      step := 'built-in group refused';
      r := public.save_account_group(c, jsonb_build_object('id', 18, 'name', 'SUNDRY DEBTORS', 'parentId', 13, 'accountTypeId', 7, 'isActive', true));
      insert into t_out (company, step, result) values (co.name, step,
        case when r ->> 'message' like '%built-in%' then 'ok' else 'ERROR: not refused: ' || r::text end);
    exception when others then insert into t_out (company, step, result) values (co.name, step, case when sqlerrm like '%Read-Only mode%' then 'refused: ' else 'ERROR: ' end || sqlerrm);
    end;
    -- Reports › Masters, as the app asks for them.
    begin
      step := 'account list report';
      insert into t_out (company, step, result) values (co.name, step, 'ok: ' ||
        jsonb_array_length(public.master_group_report(c, 'account', 0, array[4, 5, 7, 8, 9, 13, 14, 15, 16, 17, 18], array[21, 22])) || ' accounts');
      step := 'product list report';
      insert into t_out (company, step, result) values (co.name, step, 'ok: ' || jsonb_array_length(public.master_group_report(c, 'product', 0)) || ' products');
    exception when others then insert into t_out (company, step, result) values (co.name, step, case when sqlerrm like '%Read-Only mode%' then 'refused: ' else 'ERROR: ' end || sqlerrm);
    end;
    begin
      step := 'account (customer)';
      select ci.fmasterid, ci.fstate, ci.fcountry into city from public.fl_city ci where ci.company_id = c and ci.fmasterid <> 0 and ci.fstate <> 0 order by ci.fmasterid limit 1;
      r := public.save_account(c, jsonb_build_object('id', 0, 'name', tag || ' cust', 'code', '', 'parentId', acgrp, 'printName', '', 'isActive', true,
             'accountTypeId', 7, 'taxpayerId', 1, 'businessTypeId', 1, 'gstin', '', 'pan', '', 'countryCode', '+91', 'mobile', '9000000001', 'extension', '',
             'phone', '', 'email', '', 'address', '', 'pin', '', 'cityId', coalesce(city.fmasterid, 0), 'stateId', coalesce(city.fstate, 0),
             'countryId', coalesce(city.fcountry, 0), 'creditLimit', 0, 'creditDays', 0, 'paymentTermsId', 0));
      insert into t_out (company, step, result) values (co.name, step, pg_temp.res(r));
    exception when others then insert into t_out (company, step, result) values (co.name, step, case when sqlerrm like '%Read-Only mode%' then 'refused: ' else 'ERROR: ' end || sqlerrm);
    end;

    -- City, payment terms, unit, bank.
    begin
      step := 'city';
      r := public.save_simple_master(c, 'city', jsonb_build_object('id', 0, 'name', tag || ' city', 'code', '', 'stateId', coalesce(city.fstate, 0),
             'countryId', coalesce(city.fcountry, 0), 'isActive', true));
      insert into t_out (company, step, result) values (co.name, step, pg_temp.res(r));
    exception when others then insert into t_out (company, step, result) values (co.name, step, case when sqlerrm like '%Read-Only mode%' then 'refused: ' else 'ERROR: ' end || sqlerrm);
    end;
    begin
      step := 'payment terms';
      r := public.save_simple_master(c, 'paymentterms', jsonb_build_object('id', 0, 'name', tag || ' terms', 'code', '', 'creditDays', '15', 'isActive', true));
      insert into t_out (company, step, result) values (co.name, step, pg_temp.res(r));
    exception when others then insert into t_out (company, step, result) values (co.name, step, case when sqlerrm like '%Read-Only mode%' then 'refused: ' else 'ERROR: ' end || sqlerrm);
    end;
    begin
      step := 'unit';
      r := public.save_simple_master(c, 'unit', jsonb_build_object('id', 0, 'name', left(tag, 12) || 'u', 'code', '', 'decimalPoints', '2', 'isActive', true));
      insert into t_out (company, step, result) values (co.name, step, pg_temp.res(r));
    exception when others then insert into t_out (company, step, result) values (co.name, step, case when sqlerrm like '%Read-Only mode%' then 'refused: ' else 'ERROR: ' end || sqlerrm);
    end;
    begin
      step := 'bank';
      r := public.save_bank_master(c, jsonb_build_object('id', 0, 'name', tag || ' bank', 'accountNo', '123456789', 'ifsc', 'SBIN0000001',
             'bankName', 'Test Bank', 'branch', 'Main', 'address', '', 'printOnInvoice', false));
      insert into t_out (company, step, result) values (co.name, step, pg_temp.res(r));
    exception when others then insert into t_out (company, step, result) values (co.name, step, case when sqlerrm like '%Read-Only mode%' then 'refused: ' else 'ERROR: ' end || sqlerrm);
    end;

    -- Each voucher type the app enters: the latest one saved again as new.
    for v in
      select distinct on (h.vind) h.vind, h.hid from public.fl_header h
      where h.company_id = c and h.vind in (3000, 1, 101, 3101, 3201, 3401, 701, 3701, 3801, 3901, 4201, 201, 301, 1001, 901, 4001)
      order by h.vind, h.hid desc
    loop
      begin
        step := 'voucher ' || v.vind;
        inp := public.voucher_input(c, v.vind, v.hid) -> 'input';
        if inp is null then
          insert into t_out (company, step, result) values (co.name, step, 'skipped: voucher_input gave nothing');
        else
          inp := (inp - 'id' - 'number') || jsonb_build_object('adjustments', '[]'::jsonb, 'customerOrderNo', left(tag, 20), 'remainderOnAccount', true, 'confirmNegativeStock', true);
          r := public.save_voucher_once(c, v.vind, inp, false, gen_random_uuid());
          insert into t_out (company, step, result) values (co.name, step, pg_temp.res(r));
        end if;
      exception when others then insert into t_out (company, step, result) values (co.name, step, case when sqlerrm like '%Read-Only mode%' then 'refused: ' else 'ERROR: ' end || sqlerrm);
      end;
    end loop;

    execute 'reset role';
  end loop;
end $d$;

select n, company, step, result from t_out
union all
select 999999, 'ERRORs', (count(*) filter (where result like 'ERROR%'))::text, '' from t_out
order by 1;

rollback;
