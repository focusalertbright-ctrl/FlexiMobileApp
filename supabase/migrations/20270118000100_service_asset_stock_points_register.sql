-- 1. Products of type Service or Asset never move stock, even with Update Stock ticked: their voucher lines are kept with
--    finvupdate 0 (a trigger on fl_data), so fl_stock, Stock Summary, Stock Ledger, the closing stock and the negative
--    stock check leave them out; save_voucher's stock check skips them. The type is known by its name in
--    fl_productype ("Service" / "Asset", as the template's 5 and 6). Changing a product to or from such a type re-flags
--    its saved lines (back to stock only where its voucher updated stock).
-- 2. Company data's deletes (admin_delete_*): only bhav2selva@gmail.com, not every platform administrator.
-- 3. report_pos_points: the POS loyalty register, customer-wise (earned, used, balance, bills, sales).

-- ---------------------------------------------------------------- 1. service / asset products and stock

-- A product type that keeps no stock (Service, Asset).
create or replace function app.stock_free_type(p_company uuid, p_type integer)
returns boolean
language sql
stable
set search_path = ''
as $$
    select coalesce(p_type, 0) > 0 and exists (
        select 1 from public.fl_productype t
        where t.company_id = p_company and t.fmasterid = p_type and lower(btrim(t.fname)) in ('service', 'services', 'asset', 'assets'))
$$;

-- A product of such a type.
create or replace function app.stock_free_product(p_company uuid, p_product integer)
returns boolean
language sql
stable
set search_path = ''
as $$
    select coalesce(p_product, 0) > 0 and exists (
        select 1 from public.fl_productmaster p
        where p.company_id = p_company and p.fmasterid = p_product and app.stock_free_type(p_company, p.faccountype))
$$;

-- fl_data: a service / asset line never updates stock.
create or replace function app.fl_data_stock_free()
returns trigger
language plpgsql
set search_path = ''
as $$
begin
    if new.finvupdate = 1 and coalesce(new.fprodid, 0) > 0 and app.stock_free_product(new.company_id, new.fprodid) then
        new.finvupdate := 0;
    end if;
    return new;
end
$$;
drop trigger if exists fl_data_stock_free on public.fl_data;
create trigger fl_data_stock_free before insert or update of finvupdate, fprodid on public.fl_data
    for each row execute function app.fl_data_stock_free();

-- fl_stock again for every (date, warehouse) of a product.
create or replace function app.restock_product(p_company uuid, p_product integer)
returns void
language plpgsql
set search_path = ''
as $$
declare
    k record;
begin
    for k in select distinct fdate, fwarehouse from public.fl_data where company_id = p_company and fprodid = p_product
             union select fdate, fwarehouse from public.fl_stock where company_id = p_company and fprodid = p_product loop
        perform app.update_stock(p_company, p_product, k.fdate, k.fwarehouse);
    end loop;
end
$$;

-- A product's type changed to or from Service / Asset: its saved lines follow. Back to a stock type, a line updates
-- stock again where its voucher did (another of its rows has finvupdate 1) or the voucher is a stock entry.
create or replace function app.product_type_stock()
returns trigger
language plpgsql
set search_path = ''
as $$
declare
    was_free boolean := app.stock_free_type(new.company_id, old.faccountype);
    now_free boolean := app.stock_free_type(new.company_id, new.faccountype);
    prev     text := current_setting('app.pos_bill', true);
begin
    if was_free = now_free then
        return null;
    end if;
    -- POS lines are changed only in POS (app.pos_bill_guard): this is the product's own change.
    perform set_config('app.pos_bill', 'on', true);
    if now_free then
        update public.fl_data set finvupdate = 0 where company_id = new.company_id and fprodid = new.fmasterid and finvupdate = 1;
    else
        update public.fl_data d set finvupdate = 1
        where d.company_id = new.company_id and d.fprodid = new.fmasterid and d.finvupdate = 0
          and (d.fvchindex in (201, 301, 1001)
               or exists (select 1 from public.fl_data o where o.company_id = d.company_id and o.fhid = d.fhid and o.fvchindex = d.fvchindex
                          and o.fbid <> d.fbid and o.finvupdate = 1));
    end if;
    perform set_config('app.pos_bill', coalesce(prev, 'off'), true);
    perform app.restock_product(new.company_id, new.fmasterid);
    return null;
end
$$;
drop trigger if exists fl_productmaster_type_stock on public.fl_productmaster;
create trigger fl_productmaster_type_stock after update of faccountype on public.fl_productmaster
    for each row execute function app.product_type_stock();

-- Run as the caller (RLS applies): save_voucher and the triggers call them in the caller's company.
revoke all on function app.stock_free_type(uuid, integer), app.stock_free_product(uuid, integer), app.restock_product(uuid, integer)
    from public, anon;
grant execute on function app.stock_free_type(uuid, integer), app.stock_free_product(uuid, integer), app.restock_product(uuid, integer)
    to authenticated, service_role;
revoke all on function app.fl_data_stock_free(), app.product_type_stock() from public, anon, authenticated;

-- The lines already saved: off stock, and fl_stock worked out again.
do $$
declare
    k record;
begin
    perform set_config('app.pos_bill', 'on', true);
    for k in select distinct d.company_id, d.fprodid from public.fl_data d
             where d.finvupdate = 1 and d.fprodid > 0 and app.stock_free_product(d.company_id, d.fprodid) loop
        update public.fl_data set finvupdate = 0 where company_id = k.company_id and fprodid = k.fprodid and finvupdate = 1;
        perform app.restock_product(k.company_id, k.fprodid);
    end loop;
    perform set_config('app.pos_bill', 'off', true);
end
$$;

-- save_voucher as 20261201000100_cash_bank_parties.sql; the negative stock check leaves out service / asset lines.
create or replace function public.save_voucher(p_company_id uuid, p_type integer, p_input jsonb, p_suspend boolean default false)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c          uuid := app.require_company(p_company_id);
    t          app.voucher_definitions;
    s          jsonb;
    sv         jsonb;
    cols       jsonb;
    i          jsonb := coalesce(p_input, '{}');
    errs       jsonb := '{}';
    now_       timestamp;
    today      date;
    is_edit    boolean;
    v_hid        integer;
    number     text;
    year       integer;
    fy         record;
    stored     record;
    kind       text;
    journal    boolean;
    inventory  boolean;
    v_date     date;
    v_due      date;
    party      record;
    party_id   integer;
    account_id integer;
    pos        integer;
    ship_to    integer;
    terms      integer;
    price_book integer;
    cost_center integer;
    warehouse  integer;
    currency   integer;
    update_stock boolean;
    update_finance boolean;
    order_no   text;
    order_date date;
    company_state integer;
    inter_state boolean;
    allowed_parties integer[];
    allowed_accounts integer[];
    lines      jsonb := '[]';      -- the calculated lines: {product, unit, conv, qty, tax, values, net, description, extras, account, journalAmount}
    l          jsonb;
    li         integer;
    prod       record;
    unit       record;
    tax        record;
    entries    jsonb;
    calc       jsonb;
    user_entries text[];
    footer     jsonb := '[]';
    fi         jsonb;
    raw        text;
    fval       double precision;
    footer_to_net double precision := 0;
    auto_roff  boolean;
    total      double precision := 0;
    body       double precision;
    roundoff   double precision;
    net        double precision;
    taxable    double precision := 0;
    bill_wise  boolean := false;
    journal_bill jsonb;
    bill_party integer;
    bill_side  integer;
    adjustments jsonb := '[]';
    a          jsonb;
    ob         record;
    remainder  double precision;
    keep_ref   bigint;
    line_bills jsonb := '[]';   -- Journal / Opening Balance: the other customer / supplier lines' bills {bid, account, side, amount}
    old_refs   jsonb := '{}';   -- Journal / Opening Balance edit: each account's bill number, kept
    lb         jsonb;
    lref       bigint;
    ref_type   integer;
    old_bids   integer[] := '{}';
    old_keys   jsonb := '[]';
    sent_whatsapp integer := 0;
    sent_email integer := 0;
    first_bid  integer;
    bid        integer;
    row_       jsonb;
    common     jsonb;
    key_       record;
    me         record;
    roff_account integer;
    stock_value_formula text;
    d          double precision;
    cr         double precision;
    debits     double precision := 0;
    credits    double precision := 0;
    k          text;
    extras     jsonb;
    custom     jsonb := '{}';
    cf         jsonb;
    x          text;
    available  double precision;
    needed     double precision;
begin
    select * into t from app.voucher_definitions where vindex = p_type;
    if t.vindex is null then
        return jsonb_build_object('ok', false, 'message', format('Unknown voucher type %s', p_type));
    end if;
    kind := t.kind;
    journal := kind = 'journal';
    inventory := kind = 'inventory';
    select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;
    today := now_::date;
    is_edit := coalesce((i ->> 'id')::integer, 0) > 0;

    -- Rights ("You dont have rights to save / edit this"; Suspend has its own).
    if not app.has_right(c, t.rights_item, case when is_edit then 'edit' else 'add' end) then
        return jsonb_build_object('ok', false, 'message', format('You don''t have rights to %s this %s.', case when is_edit then 'edit' else 'save' end, t.title));
    end if;

    s := public.voucher_settings(c, p_type);
    sv := s -> 'values';
    cols := s -> 'columns';
    if journal and exists (select 1 from jsonb_array_elements(s -> 'footerInputs') f where f ->> 'label' <> '' and lower(f ->> 'view') <> 'hidden') then
        return jsonb_build_object('ok', false, 'message', format('This voucher has footer boxes in Transaction Settings; footer charges do not apply to %s vouchers. Hide them to save here.', t.title));
    end if;
    -- Not handled here yet.
    if inventory and not t.stock_only and (sv ->> 'fdebitaccview' = '2' or sv ->> 'fcreditaccview' = '2')
       or inventory and (sv ->> 'fcostcenterview' = '3' or sv ->> 'fwarehouseview' = '3') then
        return jsonb_build_object('ok', false, 'message', 'Transaction Settings choose the account, cost center or warehouse on each line; save this voucher in the web app.');
    end if;
    if exists (select 1 from jsonb_array_elements(cols) col where col ->> 'preload' like '$%') then
        return jsonb_build_object('ok', false, 'message', 'Transaction Settings refresh rates from Rate Master on save ("$" preload); save this voucher in the web app.');
    end if;

    -- ---- the stored voucher / the number
    if is_edit then
        select h.hid, h.vno, d.ffinid, d.fsuspendflg into stored
        from public.fl_header h join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid and d.ffirstrowflag = 0
        where h.company_id = c and h.hid = (i ->> 'id')::integer and h.vind = p_type and d.fsuspendflg <> 2;
        if stored.hid is null then
            return jsonb_build_object('ok', false, 'message', format('%s not found. It may have been deleted.', t.title));
        end if;
        if stored.fsuspendflg = 3 then
            return jsonb_build_object('ok', false, 'message', 'Imported vouchers cannot be edited here.');
        end if;
        if exists (select 1 from public.fl_data where company_id = c and fhid = stored.hid and fvchindex = p_type
                   and (flink <> 0 or flink1 <> 0 or flink2 <> 0 or flink3 <> 0 or flink4 <> 0 or flink5 <> 0 or flink6 <> 0 or flink7 <> 0
                        or flink8 <> 0 or flink9 <> 0 or coalesce(fserialnoid, 0) <> 0)) then
            return jsonb_build_object('ok', false, 'message', 'This voucher has supply chain links or serial numbers; edit it in the web app.');
        end if;
        -- BillWiseValidation: another voucher adjusted this voucher's bill.
        select vt.fvoucherabr || ' No:' || od.fvoucherno into x
        from public.fl_billadjust b
        join public.fl_data dd on dd.company_id = b.company_id and dd.fbid = b.frefid and dd.fhid = stored.hid and dd.fvchindex = p_type
        join public.fl_billadjust o on o.company_id = b.company_id and o.fref = b.fref + 432147483648 and o.frefid <> b.frefid
        join public.fl_data od on od.company_id = o.company_id and od.fbid = o.frefid
        left join public.fl_vouchertypes vt on vt.company_id = od.company_id and vt.fvouchertype = od.fvchindex
        where b.company_id = c and b.fref < 0 limit 1;
        if x is not null then
            return jsonb_build_object('ok', false, 'message', format('This Bill No already adjusted with %s.', x));
        end if;
        if p_suspend and stored.fsuspendflg <> 1 and not app.has_right(c, t.rights_item, 'suspend') then
            return jsonb_build_object('ok', false, 'message', format('You don''t have rights to suspend this %s.', t.title));
        end if;
        year := stored.ffinid;
        number := stored.vno;
        v_hid := stored.hid;
    else
        if p_suspend and not app.has_right(c, t.rights_item, 'suspend') then
            return jsonb_build_object('ok', false, 'message', format('You don''t have rights to suspend this %s.', t.title));
        end if;
        year := coalesce(nullif((i ->> 'financialYearId')::integer, 0),
                         (select ffyear from public.fl_companydetails where company_id = c and fmasterid = 1));
        number := nullif(upper(btrim(coalesce(i ->> 'number', ''))), '');
        -- With a series the number is assigned at save time; typed only without one, or by "Allow User".
        if not (coalesce((i ->> 'userNumber')::boolean, false) and app.has_right(c, t.rights_item, 'allowusercontrol'))
           and app.next_voucher_number(c, p_type, year) is not null then
            number := null;
        elsif number is null then
            errs := app.err(errs, 'number', format('Enter the %s: no starting number is set for this voucher in FinancialYear Setting.', t.number_label));
        end if;
        if number is not null and number !~ '^[A-Za-z0-9/.-]{1,50}$' then
            errs := app.err(errs, 'number', 'Use letters, digits, ''/'', ''-'' or ''.'' only.');
        end if;
    end if;
    select fmasterid, fname, fstdate, fenddt into fy from public.fl_finacialyear where company_id = c and fmasterid = year and fmasterid <> 0;
    if fy.fmasterid is null then
        return jsonb_build_object('ok', false, 'message', 'No working financial year is set (Financial Master).');
    end if;

    -- ---- header
    v_date := coalesce((i ->> 'date')::date, today);
    v_due := coalesce((i ->> 'dueDate')::date, v_date);
    if sv ->> 'finvoicedate' = '1' and not t.fixed_opening_date then
        v_date := case when is_edit then (select fdate from public.fl_data where company_id = c and fhid = v_hid and ffirstrowflag = 0 limit 1)
                       else least(greatest(today, fy.fstdate), fy.fenddt) end;
    end if;
    order_no := btrim(coalesce(i ->> 'customerOrderNo', ''));
    order_date := coalesce((i ->> 'customerOrderDate')::date, today);
    update_stock := coalesce((i ->> 'updateStock')::boolean, true) and not t.stock_off;
    if t.fixed_opening_date then v_date := fy.fstdate - 1; end if;
    if t.stock_only or journal then v_due := v_date; end if;
    if not t.fixed_opening_date and (v_date < fy.fstdate or v_date > fy.fenddt) then
        errs := app.err(errs, 'date', format('Date must be within the financial year %s.', fy.fname));
    end if;
    if v_date > today then
        errs := app.err(errs, 'date', format('%s cannot be a future date.',
            case when t.number_label like '% No' then left(t.number_label, length(t.number_label) - 3) || ' Date' else 'Date' end));
    end if;
    if v_due < v_date then
        errs := app.err(errs, 'dueDate', 'Duedate Error: the due date cannot be before the invoice date.');
    end if;

    party_id := coalesce((i ->> 'partyId')::integer, 0);
    account_id := coalesce((i ->> 'accountId')::integer, 0);
    if t.stock_only or journal then
        party_id := 0;
        account_id := 0;
    else
        allowed_parties := app.journal_accounts(c, p_type, array(select app.account_choices(c, nullif(sv ->> 'fdebitaccdef', '')::integer, t.cash_bank_accounts_only)));
        allowed_accounts := array(select app.account_choices(c, nullif(sv ->> 'fcreditaccdef', '')::integer, kind = 'cashbank'));
        if party_id = 0 or not party_id = any (allowed_parties) then
            errs := app.err(errs, 'partyId', format('Please Select Values: %s', t.party_label));
        end if;
        if account_id = 0 or not account_id = any (allowed_accounts) then
            errs := app.err(errs, 'accountId', format('Please Select Values: %s', t.account_label));
        end if;
        if party_id <> 0 and party_id = account_id then
            errs := app.err(errs, 'accountId', format('Please change %s or %s', t.account_label, t.party_label));
        end if;
    end if;
    select fmasterid as id, fname as name, coalesce(faccountype, 0) as account_type, coalesce(ftypeoftexpayer, 0) as tax_payer,
           coalesce(fbusinesstype, 0) as business_type, coalesce(fstate, 0) as state, coalesce(fcreditlimit, 0) as credit_limit
    into party from public.fl_customermaster where company_id = c and fmasterid = party_id and fmasterid <> 0;

    pos := coalesce((i ->> 'placeOfSupplyId')::integer, 0);
    terms := coalesce((i ->> 'paymentTermsId')::integer, 0);
    price_book := coalesce((i ->> 'priceBookId')::integer, 0);
    cost_center := coalesce((i ->> 'costCenterId')::integer, 0);
    warehouse := coalesce((i ->> 'warehouseId')::integer, 0);
    currency := coalesce((i ->> 'currencyId')::integer, 0);
    if t.stock_only or journal then
        if t.stock_only then pos := 0; end if;
        terms := 0;
        if not exists (select 1 from public.fl_currency where company_id = c and currid = currency and currid <> 0) then
            currency := coalesce((select min(currid) from public.fl_currency where company_id = c and currid <> 0), 1);
        end if;
    end if;
    -- Add Shipping: one of the customer's ship-to records, or none.
    ship_to := case when t.add_shipping and coalesce((i ->> 'addShipping')::boolean, false) then coalesce((i ->> 'shipToId')::integer, 0) else 0 end;
    if t.add_shipping and coalesce((i ->> 'addShipping')::boolean, false) then
        if ship_to <= 0 then
            errs := app.err(errs, 'shipToId', 'Please select shipto');
        elsif not exists (select 1 from public.fl_shiptomaster where company_id = c and fmasterid = ship_to and fcustid = party_id and fisgrp = 0) then
            errs := app.err(errs, 'shipToId', format('Select a ship to configured for this %s in Ship To Master.', lower(t.party_label)));
        end if;
    end if;
    if not t.stock_only then
        if pos <> 0 and not exists (select 1 from public.fl_state where company_id = c and fmasterid = pos and fstatus <> 0 and fmasterid <> 0) then
            errs := app.err(errs, 'placeOfSupplyId', 'Select a valid place of supply.');
        end if;
        if terms <> 0 and not exists (select 1 from public.fl_paymentterms where company_id = c and fmasterid = terms and fmasterid <> 0) then
            errs := app.err(errs, 'paymentTermsId', 'Select a valid payment terms.');
        end if;
    end if;
    if cost_center <> 0 and not cost_center = any (array(select app.chain_records(c, 'fl_costcentermaster', nullif(sv ->> 'fcostcenterdef', '')::integer))) then
        errs := app.err(errs, 'costCenterId', 'Select a valid cost center.');
    end if;
    if warehouse <> 0 and not warehouse = any (array(select app.chain_records(c, 'fl_warehouse', nullif(sv ->> 'fwarehousedef', '')::integer))) then
        errs := app.err(errs, 'warehouseId', 'Select a valid warehouse.');
    end if;
    if price_book <> 0 and not exists (select 1 from public.fl_productpricebook where company_id = c and fmasterid = price_book) then
        errs := app.err(errs, 'priceBookId', 'Select a valid price book.');
    end if;
    if not t.stock_only and not journal then
        if not exists (select 1 from public.fl_currency where company_id = c and currid = currency and currid <> 0) then
            errs := app.err(errs, 'currencyId', 'Please Select currency');
        elsif (select abs(coalesce(fconvrate, 1) - 1) > 1e-9 and coalesce(fconvrate, 0) <> 0 from public.fl_currency where company_id = c and currid = currency) then
            errs := app.err(errs, 'currencyId', 'This currency has a conversion rate: enter vouchers in a converted currency in the desktop app for now.');
        end if;
    end if;
    if p_type = 1 then
        if order_no = '' then
            errs := app.err(errs, 'customerOrderNo', 'Enter Bill No');
        elsif exists (select 1 from public.fl_header h join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid
                      where h.company_id = c and h.fcustomerorderno = order_no and d.fdebitacc = party_id and d.fvoucherno <> coalesce(case when is_edit then number end, '')
                        and d.ffinid = year and d.fvchindex = p_type and d.fsuspendflg <> 2) then
            errs := app.err(errs, 'customerOrderNo', 'Already Bill No Exists');
        end if;
    end if;
    if length(order_no) > 100 then
        errs := app.err(errs, 'customerOrderNo', 'At most 100 characters.');
    end if;

    -- Custom header fields, checked per data type.
    for cf in select * from jsonb_array_elements(s -> 'customFields') loop
        if lower(cf ->> 'view') = 'hidden' or lower(cf ->> 'dtype') = 'image' then continue; end if;
        x := btrim(coalesce(i -> 'custom' ->> (cf ->> 'slot'), ''));
        if lower(cf ->> 'dtype') = 'combobox' and x = '0' then x := ''; end if;
        if x = '' and lower(cf ->> 'dtype') = 'date' then x := to_char(today, 'YYYY-MM-DD'); end if;
        if x = '' then
            if cf ->> 'view' ilike '%mandatory%' then
                errs := app.err(errs, 'custom.' || (cf ->> 'slot'), format('Enter %s', cf ->> 'label'));
            end if;
        elsif lower(cf ->> 'dtype') = 'number' and x !~ '^[+-]?\d+$' then
            errs := app.err(errs, 'custom.' || (cf ->> 'slot'), format('%s: enter a whole number.', cf ->> 'label'));
        elsif lower(cf ->> 'dtype') = 'decimal' and x !~ '^[+-]?(\d+\.?\d*|\.\d+)([eE][+-]?\d+)?$' then
            errs := app.err(errs, 'custom.' || (cf ->> 'slot'), format('%s: enter a number.', cf ->> 'label'));
        elsif lower(cf ->> 'dtype') in ('date', 'masked date') and x !~ '^\d{4}-\d{2}-\d{2}$' then
            errs := app.err(errs, 'custom.' || (cf ->> 'slot'), format('%s: enter a date.', cf ->> 'label'));
        elsif lower(cf ->> 'dtype') = 'combobox' and not exists (
                select 1 from public.fl_customcomboboxvoucher o where o.company_id = c and o.fvoucherindex = p_type::text
                and o.fcolumnindex = cf ->> 'slot' and o.fmasterid::text = x and coalesce(o.fview, '') <> 'Hidden' and o.fmasterid <> 0) then
            errs := app.err(errs, 'custom.' || (cf ->> 'slot'), format('%s: select one of its values.', cf ->> 'label'));
        elsif length(x) > (case when lower(cf ->> 'dtype') in ('multiline text', 'multiline') then 1000 else 100 end) then
            errs := app.err(errs, 'custom.' || (cf ->> 'slot'), format('%s: too long.', cf ->> 'label'));
        end if;
        -- As the desktop stores them: numbers / comboboxes '0' when empty, dates the 1950 marker.
        custom := custom || jsonb_build_object('fcustom' || (cf ->> 'slot'),
            case when lower(cf ->> 'dtype') in ('number', 'combobox', 'decimal') and x = '' then '0'
                 when lower(cf ->> 'dtype') in ('date', 'masked date') and x = '' then '1950-01-01'
                 else x end);
    end loop;
    -- Mandatory attachments: pictures are added in the web app for now.
    if exists (select 1 from jsonb_array_elements(s -> 'attachments') att where att ->> 'label' <> '' and lower(att ->> 'view') <> 'hidden'
               and att ->> 'view' ilike '%mandatory%') then
        errs := app.err(errs, 'attachments', 'Transaction Settings make an attachment mandatory; add the picture in the web app.');
    end if;

    if pos = 0 and party.id is not null then pos := party.state; end if;
    -- A cash or bank party (a cash sale / purchase) has no state: the company's own.
    if pos = 0 and party.id is not null and party.account_type in (4, 5) then
        pos := coalesce((select fstate from public.fl_companydetails where company_id = c and fmasterid = 1), 0);
    end if;
    if pos = 0 and inventory and not t.stock_only then
        errs := app.err(errs, 'placeOfSupplyId', 'Please select place of supply');
    end if;
    if party.id is null and not (t.stock_only or journal) then
        errs := app.err(errs, 'partyId', format('Please Select Values: %s', t.party_label));
    end if;

    -- ---- lines
    if kind = 'cashbank' then
        if price_book = 0 then price_book := coalesce((select min(fmasterid) from public.fl_productpricebook where company_id = c and fmasterid <> 0), 0); end if;
        v_due := v_date;
        update_stock := false;
        d := app.fx_round(coalesce((i ->> 'amount')::float8, 0), 2);
        if d <= 0 or d > 1e12 then
            errs := app.err(errs, 'amount', 'Enter the amount.');
        end if;
        lines := jsonb_build_array(jsonb_build_object('product', 0, 'values', jsonb_build_object('fgross', d), 'net', d,
            'extras', coalesce(i -> 'extras', '{}'), 'qty', 0, 'conv', 1, 'unit', 0, 'tax', 0));
    elsif journal then
        if price_book = 0 then price_book := coalesce((select min(fmasterid) from public.fl_productpricebook where company_id = c and fmasterid <> 0), 0); end if;
        update_stock := false;
        warehouse := 0;
        allowed_parties := app.journal_accounts(c, p_type, array(select app.account_choices(c, nullif(sv ->> 'fdebitaccdef', '')::integer, t.cash_bank_accounts_only)));
        li := 0;
        for l in select e from jsonb_array_elements(coalesce(i -> 'lines', '[]')) e
                 where coalesce((e ->> 'partyId')::integer, 0) <> 0 or coalesce((e ->> 'debit')::float8, 0) <> 0 or coalesce((e ->> 'credit')::float8, 0) <> 0 loop
            li := li + 1;
            select fmasterid as id, fname as name, coalesce(faccountype, 0) as account_type, coalesce(ftypeoftexpayer, 0) as tax_payer,
                   coalesce(fbusinesstype, 0) as business_type, coalesce(fcreditlimit, 0) as credit_limit
            into prod from public.fl_customermaster where company_id = c and fmasterid = coalesce((l ->> 'partyId')::integer, 0) and fmasterid <> 0;
            if prod.id is null or not prod.id = any (allowed_parties) then
                errs := app.err(errs, format('lines.%s.partyId', li - 1), format('Line %s: Please Select Account', li));
            end if;
            d := app.fx_round(coalesce((l ->> 'debit')::float8, 0), 2);
            cr := app.fx_round(coalesce((l ->> 'credit')::float8, 0), 2);
            if d < 0 or cr < 0 or d > 1e12 or cr > 1e12 then
                errs := app.err(errs, format('lines.%s.debit', li - 1), format('Line %s: enter a valid amount.', li));
            elsif d = 0 and cr = 0 then
                errs := app.err(errs, format('lines.%s.debit', li - 1), format('Line %s: Please Enter Debit Amount Or Credit Amount', li));
            elsif d <> 0 and cr <> 0 then
                errs := app.err(errs, format('lines.%s.debit', li - 1), format('Line %s: enter the debit or the credit, not both.', li));
            end if;
            debits := debits + d;
            credits := credits + cr;
            if prod.id is not null then
                lines := lines || jsonb_build_array(jsonb_build_object('product', 0, 'values', '{}'::jsonb, 'net', 0, 'qty', 0, 'conv', 1, 'unit', 0, 'tax', 0,
                    'extras', coalesce(l -> 'extras', '{}'), 'partyId', prod.id, 'accountType', prod.account_type, 'taxPayer', prod.tax_payer,
                    'businessType', prod.business_type, 'creditLimit', prod.credit_limit, 'journalAmount', app.fx_round(cr - d, 2)));
            end if;
        end loop;
        if li = 0 then
            errs := app.err(errs, 'lines', 'Enter at least one account with its debit or credit amount.');
        end if;
        if t.must_balance and li > 0 and abs(app.fx_round(debits - credits, 2)) >= 0.005 then
            errs := app.err(errs, 'lines', format('Debit Does Not Equal to Credit Amount (debit %s, credit %s).', to_char(debits, 'FM999999999990.00'), to_char(credits, 'FM999999999990.00')));
        end if;
        -- The other side: the balancing account, else the first row against the second row's account, the rest against the first's.
        select coalesce(jsonb_agg(e || jsonb_build_object('account',
                   case when t.balancing_account <> 0 then t.balancing_account
                        when n = 1 then coalesce((lines -> 1 ->> 'partyId')::integer, 0) else (lines -> 0 ->> 'partyId')::integer end) order by n), '[]')
        into lines from jsonb_array_elements(lines) with ordinality as x (e, n);
        if jsonb_array_length(lines) > 0 and (lines -> 0 ->> 'accountType')::integer in (7, 8, 9) and (lines -> 0 ->> 'journalAmount')::float8 <> 0
           and not t.finance_off and sv ->> 'fupdatefinance' = '1' then
            journal_bill := jsonb_build_object('account', (lines -> 0 ->> 'partyId')::integer, 'side', sign((lines -> 0 ->> 'journalAmount')::float8),
                                               'amount', abs((lines -> 0 ->> 'journalAmount')::float8));
        end if;
    else
        company_state := coalesce((select fstate from public.fl_companydetails where company_id = c and fmasterid = 1), 0);
        inter_state := pos <> 0 and company_state <> 0 and pos <> company_state;
        user_entries := array(select col ->> 'db' from jsonb_array_elements(cols) col
                              where lower(col ->> 'view') <> 'hidden' and col ->> 'db' not in ('fcgstper', 'fsgstper', 'figstper', 'fcessper', 'ftaxableper')
                                and (col ->> 'db' ~ '^f(dis|disvalue|packing|freight)per$' or col ->> 'db' ~ '^f(beforetax|tax|aftertax)per\d+$'));
        if update_stock and not p_suspend and coalesce((select fenableserialno from public.fl_inventorysettings where company_id = c limit 1), 0) = 1 then
            return jsonb_build_object('ok', false, 'message', 'Serial number tracking is on (Inventory Settings); save this voucher in the web app.');
        end if;
        li := 0;
        for l in select e from jsonb_array_elements(coalesce(i -> 'lines', '[]')) e
                 where coalesce((e ->> 'productId')::integer, 0) <> 0 or coalesce((e ->> 'quantity')::float8, 0) <> 0 or coalesce((e ->> 'rate')::float8, 0) <> 0 loop
            li := li + 1;
            select p.fmasterid as id, p.fname as name, coalesce(p.fprintname, '') as print_name, coalesce(p.ftax, 0) as tax_id,
                   coalesce(p.faccountype, 0) as product_type, coalesce(p.fproductcategory, 0) as category, coalesce(p.fvaluationmethod, 0) as valuation,
                   coalesce(p.fcounter, 0) as counter, coalesce(p.fbrand, 0) as brand, coalesce(p.fproductloc, 0) as location,
                   coalesce(p.fmedicalorrestcategory, 0) as medical, coalesce(p.fschedule, 0) as schedule, coalesce(p.fpharmcology, 0) as pharmacology,
                   coalesce(p.fformulation, 0) as formulation, coalesce(p.fmanufacturer, 0) as manufacturer, coalesce(u.funit1, 0) as base_unit, u.*
            into prod from public.fl_productmaster p left join public.fl_unitconversion u on u.company_id = p.company_id and u.fproductid = p.fmasterid
            where p.company_id = c and p.fmasterid = coalesce((l ->> 'productId')::integer, 0) and p.fmasterid <> 0 and p.fisgrp = 0;
            if prod.id is null then
                errs := app.err(errs, format('lines.%s.productId', li - 1), format('Line %s: select a product from the list.', li));
                continue;
            end if;
            if prod.valuation in (2, 3, 4) and not t.rate_from_stock_value then
                errs := app.err(errs, format('lines.%s.productId', li - 1), format('Line %s: %s uses FIFO/LIFO valuation, which cannot be saved here yet.', li, prod.name));
                continue;
            end if;
            -- The unit: funit1-3 convert 1:1, funit4-6 by their rate.
            select x.unit_id, x.conv into unit from (values (prod.funit1, 1::float8, 1), (prod.funit2, 1, 2), (prod.funit3, 1, 3),
                (prod.funit4, nullif(prod.funit4rate, 0), 4), (prod.funit5, nullif(prod.funit5rate, 0), 5), (prod.funit6, nullif(prod.funit6rate, 0), 6)) x (unit_id, conv, n)
            where x.unit_id = coalesce((l ->> 'unitId')::integer, 0) and x.unit_id <> 0 order by n limit 1;
            if unit.unit_id is null then
                errs := app.err(errs, format('lines.%s.unitId', li - 1), format('Line %s: select the unit of %s.', li, prod.name));
                continue;
            end if;
            d := coalesce((l ->> 'quantity')::float8, 0);
            if d = 0 or abs(d) > 1e9 then
                errs := app.err(errs, format('lines.%s.quantity', li - 1), format('Line %s: enter a quantity.', li));
            elsif d < 0 then
                errs := app.err(errs, format('lines.%s.quantity', li - 1), format('Line %s: the quantity cannot be negative.', li));
            end if;
            if coalesce((l ->> 'rate')::float8, 0) = 0 and not t.stock_only and not t.rate_from_stock_value
               and exists (select 1 from jsonb_array_elements(cols) col where col ->> 'db' = 'frate' and lower(col ->> 'view') = 'mandatory') then
                errs := app.err(errs, format('lines.%s.rate', li - 1), format('Line %s: enter the rate.', li));
            elsif coalesce((l ->> 'rate')::float8, 0) < 0 or coalesce((l ->> 'rate')::float8, 0) > 1e12 then
                errs := app.err(errs, format('lines.%s.rate', li - 1), format('Line %s: enter a valid rate.', li));
            end if;
            select fmasterid as id, coalesce(fcgst, 0) as cgst, coalesce(figst, 0) as igst, coalesce(fcess, 0) as cess into tax
            from public.fl_taxmaster where company_id = c and fmasterid <> 0
              and fmasterid = case when coalesce((l ->> 'taxId')::integer, 0) = 0 then prod.tax_id else (l ->> 'taxId')::integer end;
            if coalesce((l ->> 'taxId')::integer, 0) <> 0 and tax.id is null then
                errs := app.err(errs, format('lines.%s.taxId', li - 1), format('Line %s: select a valid tax.', li));
            end if;
            -- The entries the user may type, plus the tax rates (LoadSGSTCGSTIGST: CGST read into both CGST and SGST).
            select coalesce(jsonb_object_agg(e.key, abs((e.value #>> '{}')::float8)), '{}') into entries
            from jsonb_each(coalesce(l -> 'entries', '{}')) e where e.key = any (user_entries) and jsonb_typeof(e.value) = 'number';
            if tax.id is not null then
                if inter_state then
                    entries := entries || jsonb_build_object('figstper', tax.igst);
                else
                    entries := entries || jsonb_build_object('fcgstper', tax.cgst, 'fsgstper', tax.cgst);
                end if;
                if tax.cess <> 0 then entries := entries || jsonb_build_object('fcessper', tax.cess); end if;
            end if;
            calc := app.calc_line(cols, d, coalesce((l ->> 'rate')::float8, 0), entries, 2);
            x := coalesce(nullif(btrim(coalesce(l ->> 'description', '')), ''), prod.print_name);
            lines := lines || jsonb_build_array(jsonb_build_object(
                'product', prod.id, 'productName', prod.name, 'productType', prod.product_type, 'category', prod.category, 'valuation', prod.valuation,
                'counter', prod.counter, 'brand', prod.brand, 'location', prod.location, 'medical', prod.medical, 'schedule', prod.schedule,
                'pharmacology', prod.pharmacology, 'formulation', prod.formulation, 'manufacturer', prod.manufacturer, 'baseUnit', prod.base_unit,
                'unit', unit.unit_id, 'conv', unit.conv, 'qty', d, 'tax', coalesce(tax.id, 0), 'description', x,
                'extras', coalesce(l -> 'extras', '{}'), 'values', calc -> 'values', 'net', (calc ->> 'net')::float8));
        end loop;
        if li = 0 then
            errs := app.err(errs, 'lines', 'Add at least one product line.');
        end if;
        -- Maintain warehouse-wise stock: each line needs a warehouse (and without it none).
        if update_stock and not p_suspend and li > 0 then
            if coalesce((select fenablewarehousestock from public.fl_inventorysettings where company_id = c limit 1), 0) = 1 and warehouse = 0 then
                errs := app.err(errs, 'warehouseId', 'Please select Warehouse');
            elsif coalesce((select fenablewarehousestock from public.fl_inventorysettings where company_id = c limit 1), 0) <> 1 and warehouse <> 0 then
                errs := app.err(errs, 'warehouseId', 'Please unselect Warehouse');
            end if;
        end if;
    end if;

    -- Line extra fields (fextra2..15; fextra1 holds the description of product lines), by field type.
    for li in 0 .. jsonb_array_length(lines) - 1 loop
        extras := '{}';
        for fi in select col from jsonb_array_elements(cols) col
                  where col ->> 'db' ~ '^fextra\d+$' and lower(col ->> 'view') in ('normal', 'readonly', 'mandatory')
                    and not (col ->> 'db' = 'fextra1' and (inventory or (journal and p_type <> 3901))) loop
            x := btrim(coalesce(lines -> li -> 'extras' ->> (fi ->> 'db'), ''));
            if lower(fi ->> 'view') = 'mandatory' and (x = '' or lower(fi ->> 'fieldtype') in ('number', 'decimal', 'combobox') and x = '0') then
                errs := app.err(errs, format('lines.%s.%s', li, fi ->> 'db'), format('Line %s: Please Give the Values in %s', li + 1, fi ->> 'caption'));
                continue;
            end if;
            if lower(fi ->> 'fieldtype') in ('date', 'masked date') then
                if x = '' then x := '1950-01-01';
                elsif x ~ '^\d{2}[/-]\d{2}[/-]\d{4}$' then x := substr(x, 7, 4) || '-' || substr(x, 4, 2) || '-' || substr(x, 1, 2);
                elsif x !~ '^\d{4}-\d{2}-\d{2}$' then
                    errs := app.err(errs, format('lines.%s.%s', li, fi ->> 'db'), format('%s: enter a date.', fi ->> 'caption'));
                end if;
            elsif lower(fi ->> 'fieldtype') in ('number', 'combobox') then
                if x = '' then x := '0'; elsif x !~ '^[+-]?\d+$' then
                    errs := app.err(errs, format('lines.%s.%s', li, fi ->> 'db'), format('%s: enter a whole number.', fi ->> 'caption'));
                end if;
            elsif lower(fi ->> 'fieldtype') = 'decimal' then
                if x = '' then x := '0'; elsif x !~ '^[+-]?(\d+\.?\d*|\.\d+)$' then
                    errs := app.err(errs, format('lines.%s.%s', li, fi ->> 'db'), format('%s: enter a number.', fi ->> 'caption'));
                end if;
            elsif length(x) > (case when lower(fi ->> 'fieldtype') in ('multiline text', 'multiline') then 1000 else 100 end) then
                errs := app.err(errs, format('lines.%s.%s', li, fi ->> 'db'), format('%s: too long.', fi ->> 'caption'));
            end if;
            extras := extras || jsonb_build_object(fi ->> 'db', x);
        end loop;
        -- Opening Balance: the line's Bill No (the customer's / supplier's own number), the bill's reference (app.open_bills).
        if journal and t.fixed_opening_date then
            x := btrim(coalesce(lines -> li -> 'extras' ->> 'fextra1', ''));
            if length(x) > 100 then
                errs := app.err(errs, format('lines.%s.fextra1', li), 'Bill No: at most 100 characters.');
            end if;
            extras := extras || jsonb_build_object('fextra1', left(x, 100));
        end if;
        lines := jsonb_set(lines, array[li::text, 'extras'], extras);
    end loop;

    -- ---- footer inputs (FooterCalculation); an add-to-net amount without its own account posts to the voucher's account
    for fi in select f from jsonb_array_elements(s -> 'footerInputs') f where f ->> 'label' <> '' loop
        if lower(fi ->> 'view') = 'hidden' or (not (fi ->> 'special')::boolean and fi ->> 'view' in ('ReadOnly', 'ReadOnly and Mandatory')) then
            raw := case when is_edit then (select (to_jsonb(f) ->> ('fscreenper' || (fi ->> 'slot'))) from public.fl_screenfooter f
                                           where f.company_id = c and f.fscreenid = v_hid) end;
        else
            raw := i -> 'footer' ->> (fi ->> 'slot');
        end if;
        raw := replace(btrim(coalesce(raw, '')), ',', '');
        if raw <> '' and raw !~ '^[+-]?(\d+\.?\d*|\.\d+)([eE][+-]?\d+)?$' then
            errs := app.err(errs, 'footer.' || (fi ->> 'slot'), format('%s: enter a number.', fi ->> 'label'));
            continue;
        end if;
        fval := app.fx_round(coalesce(nullif(raw, '')::float8, 0), 2);
        if fi ->> 'view' in ('Mandatory', 'ReadOnly and Mandatory') and fval = 0 then
            errs := app.err(errs, 'footer.' || (fi ->> 'slot'), format('Enter %s', fi ->> 'label'));
        end if;
        d := app.footer_value(fi, fval, lines, 2);
        footer := footer || jsonb_build_array(jsonb_build_object('slot', (fi ->> 'slot')::integer, 'input', fval, 'value', d,
            'account', case when (fi ->> 'addtonet')::boolean and (fi ->> 'account')::integer = 0 then account_id else (fi ->> 'account')::integer end,
            'addtonet', (fi ->> 'addtonet')::boolean));
        if (fi ->> 'addtonet')::boolean then footer_to_net := footer_to_net + d; end if;
    end loop;

    roundoff := case when t.stock_only or journal or kind = 'cashbank' then 0 else coalesce((i ->> 'roundOff')::float8, 0) end;
    if abs(roundoff) >= 100 then
        errs := app.err(errs, 'roundOff', 'Round off must be less than 100.');
    end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    -- ---- stock check (Inventory Settings: the check is on with fdisablestockcheck 1)
    if not p_suspend and update_stock and t.sign < 0 and inventory
       and coalesce((select fdisablestockcheck from public.fl_inventorysettings where company_id = c limit 1), 0) = 1 then
        for key_ in select (e ->> 'product')::integer as product, max(e ->> 'productName') as name, sum((e ->> 'qty')::float8 * (e ->> 'conv')::float8) as qty
                    from jsonb_array_elements(lines) e where not app.stock_free_type(c, (e ->> 'productType')::integer) group by 1 loop
            select coalesce(sum(fpostqty), 0) into available from public.fl_data
            where company_id = c and fprodid = key_.product and fdate <= v_date and fwarehouse = warehouse and finvupdate = 1 and fsuspendflg = 0
              and (fvoucherno <> coalesce(case when is_edit then number end, '') or ffinid <> year or fvchindex <> p_type);
            if key_.qty > available + 1e-9 then
                x := format('You do not have enough stock for %s. You have %s stock left.', key_.name, trim(trailing '.' from to_char(available, 'FM999999999990.99')));
                if (select fmasterid from public.fl_user where company_id = c and auth_user_id = auth.uid()) is distinct from 1
                   and auth.uid() is not null and app.current_company_role() not in ('owner', 'admin')
                   and app.has_right(c, t.rights_item, 'alownegativestock') then
                    return jsonb_build_object('ok', false, 'errors', jsonb_build_object('lines', x));
                end if;
                if not coalesce((i ->> 'confirmNegativeStock')::boolean, false) then
                    return jsonb_build_object('ok', false, 'confirm', x || ' Do you want to continue?');
                end if;
            end if;
        end loop;
    end if;

    -- ---- bills: saved (not suspended) vouchers that post to accounts for a customer / supplier, and cash vouchers
    update_finance := not t.stock_only and not t.finance_off and sv ->> 'fupdatefinance' = '1';
    bill_wise := case when journal then journal_bill is not null
                      else kind = 'cashbank' or (update_finance and party.account_type in (7, 8, 9)) end;
    bill_party := coalesce((journal_bill ->> 'account')::integer, party_id);
    bill_side := coalesce((journal_bill ->> 'side')::integer, t.sign);
    if not p_suspend and bill_wise and not t.fixed_opening_date then   -- an opening balance adjusts nothing
        for a in select e from jsonb_array_elements(coalesce(i -> 'adjustments', '[]')) e where coalesce((e ->> 'amount')::float8, 0) <> 0 loop
            select * into ob from app.open_bills(c, bill_party, coalesce(v_hid, 0)) b where b.billno = (a ->> 'billNo')::bigint and sign(b.balance) = -bill_side;
            d := app.fx_round((a ->> 'amount')::float8, 2);
            if ob.billno is null then
                return jsonb_build_object('ok', false, 'errors', jsonb_build_object('adjustments', format('Bill %s is not an open bill of this %s.', a ->> 'billNo', case when journal then 'account' else lower(t.party_label) end)));
            end if;
            if d <= 0 or d > abs(ob.balance) + 0.005 then
                return jsonb_build_object('ok', false, 'errors', jsonb_build_object('adjustments', format('Invalid Bill Adjustment: %s has %s pending.', ob.voucher, to_char(abs(ob.balance), 'FM999999999990.00'))));
            end if;
            if exists (select 1 from jsonb_array_elements(adjustments) x2 where (x2 ->> 'billNo')::bigint = ob.billno) then
                return jsonb_build_object('ok', false, 'errors', jsonb_build_object('adjustments', format('%s is adjusted twice.', ob.voucher)));
            end if;
            adjustments := adjustments || jsonb_build_array(jsonb_build_object('billNo', ob.billno, 'amount', d, 'dueDate', ob.duedate));
        end loop;
    end if;

    -- ---- totals (GetBodyTotal + footers, then Roundoff: automatic = banker's rounding of the total)
    auto_roff := sv ->> 'froundoffauto' = '1' and not journal;
    select coalesce(sum(coalesce((e ->> (col ->> 'db'))::float8, 0)), 0) into total
    from jsonb_array_elements(cols) col, jsonb_array_elements(lines) l2, lateral (select l2 -> 'values' as e) z
    where (col ->> 'addtonet')::boolean;
    total := total + footer_to_net;
    if auto_roff then
        net := round(total);                                  -- double precision round(): half to even, as .NET Math.Round
        roundoff := app.fx_round(net - total, 2);
    else
        roundoff := app.fx_round(roundoff, 2);
        net := app.fx_round(total + roundoff, 2);
    end if;
    body := total - footer_to_net;
    select coalesce(sum(coalesce((l2 -> 'values' ->> 'ftaxableval')::float8, 0)), 0) into taxable from jsonb_array_elements(lines) l2;
    if (select coalesce(sum((x2 ->> 'amount')::float8), 0) from jsonb_array_elements(adjustments) x2)
       > coalesce((journal_bill ->> 'amount')::float8, net) + 0.005 then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('adjustments', 'The adjusted amount is more than the net amount.'));
    end if;
    roff_account := coalesce(nullif(case when sv ->> 'froundoffaccpost' ~ '^-?\d+$' then (sv ->> 'froundoffaccpost')::integer end, 0), account_id);
    stock_value_formula := lower(coalesce(sv ->> 'fstockvalue', ''));
    select * into me from app.manishee_user(c);
    -- Journal / Opening Balance: a customer's / supplier's balance is always a new reference (a bill to adjust later);
    -- only receipts and payments may keep what they do not adjust on account.
    ref_type := case when kind = 'cashbank' and coalesce((i ->> 'remainderOnAccount')::boolean, true) then 2 else 1 end;

    -- ================================================================ write
    -- One writer per voucher type and year (numbering), and per company for the shared ids.
    perform pg_advisory_xact_lock(hashtextextended(c::text || ':' || p_type || ':' || year, 0));

    if is_edit then
        old_bids := array(select fbid from public.fl_data where company_id = c and fhid = v_hid and fvchindex = p_type);
        select coalesce(jsonb_agg(jsonb_build_object('p', fprodid, 'd', fdate, 'w', fwarehouse)), '[]') into old_keys
        from (select distinct fprodid, fdate, fwarehouse from public.fl_data where company_id = c and fhid = v_hid and fvchindex = p_type and fprodid <> 0) z;
        -- The bill keeps its number when the party is unchanged.
        select b.fref into keep_ref from public.fl_billadjust b join public.fl_data dd on dd.company_id = b.company_id and dd.fbid = b.frefid
        where b.company_id = c and dd.fhid = v_hid and dd.fvchindex = p_type and b.faccid = bill_party and b.freftype = ref_type and b.fref < 0 limit 1;
        select coalesce(jsonb_object_agg(z.acc, z.ref), '{}') into old_refs
        from (select b.faccid::text as acc, min(b.fref) as ref from public.fl_billadjust b
              join public.fl_data dd on dd.company_id = b.company_id and dd.fbid = b.frefid
              where b.company_id = c and dd.fhid = v_hid and dd.fvchindex = p_type and b.fref < 0 and b.fref is distinct from keep_ref
              group by b.faccid) z;
        select coalesce(faddition4, 0), coalesce(faddition5, 0) into sent_whatsapp, sent_email
        from public.fl_data where company_id = c and fhid = v_hid and fvchindex = p_type and ffirstrowflag = 0 limit 1;
        update public.fl_header set fcurrency = currency, fuserid = me.user_id, frole = me.role_id, lasteditdate = today, lastedittime = now_,
               fgross = body, ftaxable = taxable, finvoicetot = t.sign * net, computername = 'Manishee Mobile', ffinid = year,
               fcustomerorderno = order_no, fcustomerorderdate = order_date
        where company_id = c and hid = v_hid;
        -- The old rows leave the stock ledger before the new rows are valued.
        update public.fl_data set fsuspendflg = 2 where company_id = c and fbid = any (old_bids);
    else
        if number is null then
            number := app.next_voucher_number(c, p_type, year);
            if number is null then
                return jsonb_build_object('ok', false, 'errors', jsonb_build_object('number',
                    format('Enter the %s: no starting number is set for this voucher in FinancialYear Setting.', t.number_label)));
            end if;
        end if;
        if exists (select 1 from public.fl_header where company_id = c and vno = number and vind = p_type and ffinid = year) then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('number', format('Already Bill No Exists: %s', number)));
        end if;
        v_hid := app.next_company_id(c, 'fl_header');
        perform app.insert_row('fl_header', jsonb_build_object('company_id', c, 'hid', v_hid, 'version', 'Manishee 1.1', 'fcurrency', currency,
            'fuserid', me.user_id, 'frole', me.role_id, 'creationdate', today, 'creationtime', now_, 'lasteditdate', today, 'lastedittime', now_,
            'vind', p_type, 'vno', number, 'fgross', body, 'ftaxable', taxable, 'finvoicetot', t.sign * net, 'computername', 'Manishee Mobile',
            'ffinid', year, 'fcustomerorderno', order_no, 'fcustomerorderdate', order_date));
    end if;

    -- Lines (new fbids above the old ones, as the desktop inserts before it deletes).
    for li in 0 .. jsonb_array_length(lines) - 1 loop
        l := lines -> li;
        bid := app.next_company_id(c, 'fl_data');
        if li = 0 then first_bid := bid; end if;
        -- Journal / Opening Balance: every customer / supplier line after the first (journal_bill) is a bill of its own.
        if journal and li > 0 and (l ->> 'accountType')::integer in (7, 8, 9)
           and coalesce((l ->> 'journalAmount')::float8, 0) <> 0 then
            line_bills := line_bills || jsonb_build_array(jsonb_build_object('bid', bid, 'account', (l ->> 'partyId')::integer,
                'side', sign((l ->> 'journalAmount')::float8), 'amount', abs((l ->> 'journalAmount')::float8)));
        end if;
        common := jsonb_build_object('company_id', c, 'fbid', bid, 'ffinid', year, 'fvchindex', p_type, 'fvoucherno', number, 'fdate', v_date, 'fduedate', v_due,
            'fshipto', ship_to, 'fstate', pos, 'fpricebookid', price_book, 'fcostcenter', cost_center, 'fwarehouse', warehouse, 'fpaymentterms', terms,
            'ffinupdate', case when update_finance then 1 else 0 end, 'finvupdate', case when update_stock then 1 else 0 end,
            'fsuspendflg', case when p_suspend then 1 else 0 end, 'fexchangrate', 1,
            'fcustomid', bid, 'fscreenid', bid, 'fcustombid', bid, 'fbatchid', bid, 'fhid', v_hid, 'fcreatedate', now_,
            'fseqid', li + 1, 'ffirstrowflag', case when li = 0 then 0 else 1 end);
        if journal then
            row_ := common || jsonb_build_object('fdebitacc', (l ->> 'partyId')::integer, 'fcreditacc', (l ->> 'account')::integer,
                'facctype', (l ->> 'accountType')::integer, 'ftaxpayer', (l ->> 'taxPayer')::integer, 'fbusinesstype', (l ->> 'businessType')::integer,
                'flimit', (l ->> 'creditLimit')::float8, 'fcreddays', trunc((l ->> 'creditLimit')::float8)::integer,
                'fdebitamount', (l ->> 'journalAmount')::float8,
                'fcreditamount', case when t.balancing_account <> 0 then -(l ->> 'journalAmount')::float8 else 0 end,
                'fprodtype', -1, 'fconv', 1, 'faddition3', 1);
        else
            row_ := common || jsonb_build_object(
                'fdebitacc', case when t.party_is_debit then party.id else account_id end, 'fcreditacc', case when t.party_is_debit then account_id else party.id end,
                'facctype', coalesce(party.account_type, -1), 'ftaxpayer', coalesce(party.tax_payer, 0), 'fbusinesstype', coalesce(party.business_type, 0),
                'flimit', coalesce(party.credit_limit, 0), 'fcreddays', trunc(coalesce(party.credit_limit, 0))::integer);
            if li = 0 then
                -- The party's side carries Sign x net, the account's side -Sign x the body total.
                row_ := row_ || jsonb_build_object(
                    'fdebitamount', case when t.party_is_debit then t.sign * net else -t.sign * body end,
                    'fcreditamount', case when t.party_is_debit then -t.sign * body else t.sign * net end);
            end if;
            if kind = 'cashbank' then
                row_ := row_ || jsonb_build_object('fprodtype', -1, 'fconv', 1, 'fgross', (l -> 'values' ->> 'fgross')::float8);
            else
                row_ := row_ || jsonb_build_object('fprodid', (l ->> 'product')::integer, 'fprodtype', (l ->> 'productType')::integer,
                    'fprodcategory', (l ->> 'category')::integer, 'fvaluationmethod', (l ->> 'valuation')::integer, 'fcounter', (l ->> 'counter')::integer,
                    'fbrand', (l ->> 'brand')::integer, 'fprodloc', (l ->> 'location')::integer, 'fmedicalcategory', (l ->> 'medical')::integer,
                    'fschedule', (l ->> 'schedule')::integer, 'fpharmacology', (l ->> 'pharmacology')::integer, 'fformulation', (l ->> 'formulation')::integer,
                    'fmanufacturer', (l ->> 'manufacturer')::integer, 'faddition3', 1, 'ftax', (l ->> 'tax')::integer,
                    'funit', (l ->> 'unit')::integer, 'fconv', (l ->> 'conv')::float8, 'fbaseunit', (l ->> 'baseUnit')::integer,
                    'fqty', (l ->> 'qty')::float8, 'fqty2', t.sign * (l ->> 'qty')::float8, 'fpostqty', t.sign * (l ->> 'qty')::float8 * (l ->> 'conv')::float8,
                    'frate', (l -> 'values' ->> 'frate')::float8, 'fgross', (l -> 'values' ->> 'fgross')::float8,
                    'fstockvalue', case when t.stock_value_from_formula and stock_value_formula <> '' then app.formula_sum(stock_value_formula, l -> 'values') else 0 end);
            end if;
        end if;
        perform app.insert_row('fl_data', row_);
        -- Screen data: the line's amounts, by column.
        perform app.insert_row('fl_screendata', jsonb_build_object('company_id', c, 'fscreenid', bid) || coalesce(l -> 'values', '{}') - 'fqty' - 'frate' - 'fgross');
        -- Extra body: fextra1 = the description of product lines; dates not given 1950-01-01, numbers 0.
        extras := jsonb_build_object('company_id', c, 'feid', bid);
        for k in select 'fextra' || g from generate_series(1, 15) g loop
            extras := extras || jsonb_build_object(k, '');
        end loop;
        for fi in select col from jsonb_array_elements(cols) col where col ->> 'db' ~ '^fextra\d+$' loop
            extras := extras || jsonb_build_object(fi ->> 'db', case when lower(fi ->> 'fieldtype') in ('date', 'masked date') then '1950-01-01'
                                                                     when lower(fi ->> 'fieldtype') in ('number', 'decimal', 'combobox') then '0' else '' end);
        end loop;
        if inventory then extras := extras || jsonb_build_object('fextra1', l ->> 'description'); end if;
        extras := extras || coalesce(l -> 'extras', '{}');
        perform app.insert_row('fl_extrabody' || p_type, extras);
        -- Weighted-average products: the stock value from the ledger (Stock Excess / Shortage: every method, then rate = value / qty).
        if not p_suspend and update_stock and t.average_cost and inventory and ((l ->> 'valuation')::integer = 1 or t.rate_from_stock_value) then
            d := abs((l ->> 'qty')::float8 * (l ->> 'conv')::float8);
            perform app.average_cost(c, (l ->> 'product')::integer, warehouse, v_date, number, p_type, year, d, bid);
            if t.rate_from_stock_value and d > 0 then
                update public.fl_data set frate = coalesce(fstockvalue, 0) / d, fgross = coalesce(fstockvalue, 0) where company_id = c and fbid = bid;
            end if;
        end if;
    end loop;

    -- Add-to-net footer amounts post on their own rows, then the round-off row (shaped alike: flag 2, no price book).
    for fi in select f from jsonb_array_elements(footer) f where (f ->> 'addtonet')::boolean and (f ->> 'value')::float8 <> 0
              union all select jsonb_build_object('account', roff_account, 'value', roundoff) where roundoff <> 0 loop
        bid := app.next_company_id(c, 'fl_data');
        row_ := jsonb_build_object('company_id', c, 'fbid', bid, 'ffinid', year, 'fvchindex', p_type, 'fvoucherno', number, 'fdate', v_date, 'fduedate', v_due,
            'fdebitacc', case when t.party_is_debit then party_id else (fi ->> 'account')::integer end,
            'fcreditacc', case when t.party_is_debit then (fi ->> 'account')::integer else party_id end,
            'fshipto', ship_to, 'facctype', coalesce(party.account_type, -1), 'ftaxpayer', coalesce(party.tax_payer, 0), 'fbusinesstype', coalesce(party.business_type, 0),
            'fstate', pos, 'flimit', coalesce(party.credit_limit, 0), 'fcreddays', trunc(coalesce(party.credit_limit, 0))::integer,
            'fpricebookid', 0, 'fcostcenter', cost_center, 'fwarehouse', warehouse, 'fpaymentterms', terms,
            'ffinupdate', case when update_finance then 1 else 0 end, 'finvupdate', case when update_stock then 1 else 0 end,
            'fsuspendflg', case when p_suspend then 1 else 0 end, 'fexchangrate', 1,
            'fcustomid', bid, 'fscreenid', bid, 'fcustombid', bid, 'fbatchid', bid, 'fhid', v_hid, 'fcreatedate', now_, 'ffirstrowflag', 2,
            'fcreditamount', -t.sign * (fi ->> 'value')::float8,
            'frate', case when kind = 'cashbank' then 0 else -t.sign * (fi ->> 'value')::float8 end);
        perform app.insert_row('fl_data', row_);
    end loop;

    if is_edit and cardinality(old_bids) > 0 then
        delete from public.fl_screendata where company_id = c and fscreenid = any (old_bids);
        execute format('delete from public.%I where company_id = $1 and feid = any ($2)', 'fl_extrabody' || p_type) using c, old_bids;
        delete from public.fl_billadjust where company_id = c and frefid = any (old_bids);
        delete from public.fl_data where company_id = c and fbid = any (old_bids);
    end if;
    if coalesce(sent_whatsapp, 0) <> 0 or coalesce(sent_email, 0) <> 0 then
        update public.fl_data set faddition4 = sent_whatsapp, faddition5 = sent_email where company_id = c and fhid = v_hid and fvchindex = p_type;
    end if;

    -- Footer: round-off slot 15, net slot 16, the named inputs 0-14.
    delete from public.fl_screenfooter where company_id = c and fscreenid = v_hid;
    row_ := jsonb_build_object('company_id', c, 'fscreenid', v_hid, 'fscreenper15', roundoff, 'fscreenvalue15', roundoff, 'fscreenaccpost15', roff_account,
                               'fscreenper16', net, 'fscreenvalue16', net);
    for fi in select f from jsonb_array_elements(footer) f where (f ->> 'slot')::integer between 0 and 14 loop
        row_ := row_ || jsonb_build_object('fscreenper' || (fi ->> 'slot'), (fi ->> 'input')::float8, 'fscreenvalue' || (fi ->> 'slot'), (fi ->> 'value')::float8,
                                           'fscreenaccpost' || (fi ->> 'slot'), (fi ->> 'account')::integer);
    end loop;
    perform app.insert_row('fl_screenfooter', row_);
    execute format('delete from public.%I where company_id = $1 and fcustomid = $2', 'fl_customheader' || p_type) using c, v_hid;
    perform app.insert_row('fl_customheader' || p_type, jsonb_build_object('company_id', c, 'fcustomid', v_hid) || custom);
    if not is_edit then
        perform app.insert_row('fl_attachheader', jsonb_build_object('company_id', c, 'fattid', v_hid));
        perform app.insert_row('fl_headerpost', jsonb_build_object('company_id', c, 'fhid', v_hid));
    end if;

    -- Bills: the part not adjusted is a new reference (or on account), then one row per adjusted bill; amounts signed.
    if not p_suspend and bill_wise then
        remainder := app.fx_round(coalesce((journal_bill ->> 'amount')::float8, net)
                                  - (select coalesce(sum((x2 ->> 'amount')::float8), 0) from jsonb_array_elements(adjustments) x2), 2);
        if abs(remainder) >= 0.005 then
            if keep_ref is null then
                select coalesce(max(fref), -432147483648) + 1 into keep_ref from public.fl_billadjust where company_id = c and fref < 0;
            end if;
            insert into public.fl_billadjust (company_id, frefid, fref, fdate_, faccid, fcostid, famount, fduedate, freftype)
            values (c, first_bid, keep_ref, v_date, bill_party, cost_center, bill_side * remainder, v_due, ref_type);
        end if;
        insert into public.fl_billadjust (company_id, frefid, fref, fdate_, faccid, fcostid, famount, fduedate, freftype)
        select c, first_bid, (x2 ->> 'billNo')::bigint, v_date, bill_party, cost_center, bill_side * (x2 ->> 'amount')::float8, (x2 ->> 'dueDate')::date, 3
        from jsonb_array_elements(adjustments) x2;
    end if;
    -- Journal / Opening Balance: the other customer / supplier lines, each its whole amount as a bill (new reference, or on account
    -- as chosen), keeping the account's bill number on edit.
    if not p_suspend and update_finance then
        for lb in select e from jsonb_array_elements(line_bills) e loop
            lref := (old_refs ->> (lb ->> 'account'))::bigint;
            old_refs := old_refs - (lb ->> 'account');
            if lref is null then
                select coalesce(max(fref), -432147483648) + 1 into lref from public.fl_billadjust where company_id = c and fref < 0;
            end if;
            insert into public.fl_billadjust (company_id, frefid, fref, fdate_, faccid, fcostid, famount, fduedate, freftype)
            values (c, (lb ->> 'bid')::integer, lref, v_date, (lb ->> 'account')::integer, cost_center,
                    (lb ->> 'side')::integer * (lb ->> 'amount')::float8, v_due, ref_type);
        end loop;
    end if;

    -- fl_stock: every (product, date, warehouse) the old or the new rows touch.
    for key_ in select distinct (e ->> 'p')::integer as p, (e ->> 'd')::date as d, (e ->> 'w')::integer as w
                from (select e from jsonb_array_elements(old_keys) e
                      union all select jsonb_build_object('p', (l2 ->> 'product')::integer, 'd', v_date, 'w', warehouse)
                      from jsonb_array_elements(lines) l2 where (l2 ->> 'product')::integer > 0) z loop
        perform app.update_stock(c, key_.p, key_.d, key_.w);
    end loop;

    return jsonb_build_object('ok', true, 'id', v_hid, 'number', number);
end
$$;

-- ---------------------------------------------------------------- 2. Company data's deletes: bhav2selva@gmail.com only

-- As 20261207000100_admin_company_data.sql, and the signed-in e-mail must be bhav2selva@gmail.com (confirmed): another
-- platform administrator may still block / unblock, but not delete a company's data.
create or replace function app.require_admin_target(p_company uuid)
returns text
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    name_ text;
    tmpl  boolean;
begin
    if not app.is_platform_admin() or not exists (
        select 1 from auth.users u where u.id = auth.uid() and lower(u.email) = 'bhav2selva@gmail.com' and u.email_confirmed_at is not null) then
        raise exception 'Only bhav2selva@gmail.com can delete company data.' using errcode = '42501';
    end if;
    select c.name, c.is_template into name_, tmpl from public.companies c where c.id = p_company;
    if name_ is null then
        raise exception 'Company not found.' using errcode = '22023';
    end if;
    if tmpl then
        raise exception 'The template company cannot be changed here.' using errcode = '42501';
    end if;
    return name_;
end
$$;
revoke all on function app.require_admin_target(uuid) from public, anon, authenticated;

-- ---------------------------------------------------------------- 3. POS points register

-- Customer-wise loyalty points: earned and used in the period, the balance as on its end, and the period's approved
-- POS bills (count, sales, last date). Customers with points in the period or a balance; not the walk-in customer.
create or replace function public.report_pos_points(p_company_id uuid, p_from date, p_to date)
returns table (customer integer, name text, mobile text, bills bigint, sales double precision, earned numeric, redeemed numeric,
               balance numeric, last_bill date)
language plpgsql
stable
set search_path = ''
as $$
declare
    c    uuid := app.require_company(p_company_id);
    walk integer;
begin
    if not (app.has_right(c, 'POS Report', 'view') or app.has_right(c, 'Pos', 'view')) then
        raise exception 'You don''t have rights to the POS Report.' using errcode = '42501';
    end if;
    select s.fwalkin into walk from public.fl_possettings s where s.company_id = c limit 1;
    return query
    with pts as (
        select p.fcustomer,
               sum(case when p.fdate between p_from and p_to then p.fearned else 0 end) as earned,
               sum(case when p.fdate between p_from and p_to then p.fredeemed else 0 end) as redeemed,
               sum(p.fearned - p.fredeemed) as balance
        from public.fl_pospoints p
        where p.company_id = c and p.fdate <= p_to
        group by p.fcustomer
    ), bl as (
        select b.party, count(*) as bills, sum(coalesce(f.fscreenvalue16, 0)) as sales, max(b.fdate) as last_bill
        from (select d.fhid, max(case when d.ffirstrowflag = 0 then d.fdebitacc end) as party, min(d.fdate) as fdate
              from public.fl_data d
              where d.company_id = c and d.fvchindex = 4101 and d.fdate between p_from and p_to and d.fsuspendflg <> 2
              group by d.fhid
              having max(d.fsuspendflg) = 0) b
        left join public.fl_screenfooter f on f.company_id = c and f.fscreenid = b.fhid
        group by b.party
    )
    select pts.fcustomer, coalesce(a.fname, '')::text, coalesce(a.fmobile, '')::text, coalesce(bl.bills, 0), coalesce(bl.sales, 0)::double precision,
           pts.earned, pts.redeemed, pts.balance, bl.last_bill
    from pts
    left join bl on bl.party = pts.fcustomer
    left join public.fl_customermaster a on a.company_id = c and a.fmasterid = pts.fcustomer
    where pts.fcustomer is distinct from walk and (pts.earned <> 0 or pts.redeemed <> 0 or pts.balance <> 0)
    order by pts.balance desc, pts.earned desc, 2;
end
$$;
revoke all on function public.report_pos_points(uuid, date, date) from public, anon;
grant execute on function public.report_pos_points(uuid, date, date) to authenticated;
