-- Point of Sale (voucher type 4101, the desktop's "Pos"): a quick sale to a customer (or the walk-in customer), its
-- payment by Cash / UPI / Card / Others, loyalty points, POS Settings and the POS reports (Sales › POS on the phone).
--
-- The bill is a sale like a Sales Invoice: POS takes the Sales Invoice's line columns and tax formulas (its own were
-- never set up) and its own footer: Discount and Points Redeemed take off the net (Value, "-"), Cash, UPI, Card,
-- Others, Paid, Change and Points Earned are kept on the bill. Rates are entered with the tax in (POS Settings); the
-- phone works the rate without tax from the product's tax, so the bill's taxes are the usual ones.
--
-- Payments: save_pos_bill saves the bill, then one Receipt per payment mode to the account of that mode (POS
-- Settings), adjusted against the bill: the customer's balance is what was not paid. Change given back comes out of
-- the cash. Only the bill counts in the month's transactions (the receipts do not), and a cashier with POS rights may
-- make them. Points: earned on the net (1 point per "points per" rupees) for a customer other than the walk-in one,
-- redeemed at "point value" rupees each.
--
-- Customers: a mobile number belongs to one customer (a new or changed mobile that another customer has is refused).

-- ---------------------------------------------------------------- the voucher type

insert into app.voucher_definitions
select 4101, 'POS Sales', 'Pos', party_label, account_label, 'Bill No', order_no_label, party_is_debit, sign, average_cost, stock_value_from_formula,
       kind, add_shipping, stock_only, fixed_opening_date, rate_from_stock_value, finance_off, stock_off, must_balance, balancing_account,
       cash_bank_accounts_only
from app.voucher_definitions where vindex = 3000
on conflict (vindex) do update set title = excluded.title, rights_item = excluded.rights_item, number_label = excluded.number_label;

-- Every company gets POS's voucher type (from the template where it lacks one), the Sales Invoice's transaction
-- settings (POS titled), and the POS footer.
do $$
declare
    comp record;
    cols text;
    tmpl uuid := (select id from public.companies where is_template order by created_at limit 1);
begin
    -- Voucher type rows.
    select string_agg(quote_ident(column_name), ', ' order by ordinal_position) into cols
    from information_schema.columns where table_schema = 'public' and table_name = 'fl_vouchertypes' and column_name <> 'company_id'
      and is_identity = 'NO' and is_generated = 'NEVER';
    for comp in select c.id from public.companies c
                where not exists (select 1 from public.fl_vouchertypes v where v.company_id = c.id and v.fvouchertype = 4101) loop
        execute format('insert into public.fl_vouchertypes (company_id, %s) select $1, %s from public.fl_vouchertypes where company_id = $2 and fvouchertype = 4101',
                       cols, cols) using comp.id, tmpl;
    end loop;

    -- Transaction settings: the Sales Invoice's.
    select string_agg(quote_ident(column_name), ', ' order by ordinal_position) into cols
    from information_schema.columns where table_schema = 'public' and table_name = 'fl_salesinvoicetransactionsettings'
      and column_name not in ('company_id', 'fvoucherindex', 'ftitle') and is_identity = 'NO' and is_generated = 'NEVER';
    for comp in select c.id from public.companies c
                where exists (select 1 from public.fl_salesinvoicetransactionsettings s where s.company_id = c.id and s.fvoucherindex = 3000) loop
        delete from public.fl_salesinvoicetransactionsettings where company_id = comp.id and fvoucherindex = 4101;
        execute format('insert into public.fl_salesinvoicetransactionsettings (company_id, fvoucherindex, ftitle, %s) '
                       'select $1, 4101, ''POS'', %s from public.fl_salesinvoicetransactionsettings where company_id = $1 and fvoucherindex = 3000',
                       cols, cols) using comp.id;
    end loop;

    -- Footer: the Sales Invoice's, then the POS slots.
    select string_agg(quote_ident(column_name), ', ' order by ordinal_position) into cols
    from information_schema.columns where table_schema = 'public' and table_name = 'fl_salesinvoicefootersettings'
      and column_name not in ('company_id', 'fvoucherindex') and is_identity = 'NO' and is_generated = 'NEVER';
    for comp in select c.id from public.companies c
                where exists (select 1 from public.fl_salesinvoicefootersettings s where s.company_id = c.id and s.fvoucherindex = 3000) loop
        delete from public.fl_salesinvoicefootersettings where company_id = comp.id and fvoucherindex = 4101;
        execute format('insert into public.fl_salesinvoicefootersettings (company_id, fvoucherindex, %s) '
                       'select $1, 4101, %s from public.fl_salesinvoicefootersettings where company_id = $1 and fvoucherindex = 3000',
                       cols, cols) using comp.id;
    end loop;
end
$$;

-- The POS footer (slots 1-15): what each holds, whether it changes the net.
do $$
declare
    slot record;
begin
    for slot in select * from (values
        (1, 'Discount', 'Yes', '-'),
        (2, 'Points Redeemed', 'Yes', '-'),
        (3, 'Cash', 'No', ''),
        (4, 'UPI', 'No', ''),
        (5, 'Card', 'No', ''),
        (6, 'Others', 'No', ''),
        (7, 'Paid', 'No', ''),
        (8, 'Change', 'No', ''),
        (9, 'Points Earned', 'No', '')) s (n, label, addtonet, formula)
    loop
        execute format('update public.fl_salesinvoicefootersettings set finput%1$stext = $1, finput%1$sdtype = ''Decimal'', finput%1$sview = ''Normal'', '
                       'faddtonet%1$s = $2, fformula%1$s = $3, fformulatype%1$s = ''Value'', faccountposting%1$s = ''0'', froff%1$s = '''', fpreload%1$s = '''' '
                       'where fvoucherindex = 4101', slot.n)
        using slot.label, slot.addtonet, slot.formula;
    end loop;
    for slot in select generate_series(10, 15) n loop
        execute format('update public.fl_salesinvoicefootersettings set finput%1$stext = '''', finput%1$sview = ''Hidden'', faddtonet%1$s = ''No'', '
                       'fformula%1$s = '''', faccountposting%1$s = ''0'' where fvoucherindex = 4101', slot.n);
    end loop;
end
$$;

-- Numbering: PS-<year>-0001 for a company without POS numbering in its working year.
insert into public.fl_financialyearsetting (company_id, fmasterid, fvno, fvind, ffinid, fprefix, fsuffix, billwiseadjustment)
select d.company_id, coalesce((select max(fmasterid) from public.fl_financialyearsetting s where s.company_id = d.company_id), 0) + 1,
       'PS-' || app.fy_tag(d.company_id, d.ffyear) || '-0001', 4101, d.ffyear, 'PS-' || app.fy_tag(d.company_id, d.ffyear) || '-', '', -1
from public.fl_companydetails d
where d.fmasterid = 1 and d.ffyear > 0 and app.fy_tag(d.company_id, d.ffyear) is not null
  and not exists (select 1 from public.fl_financialyearsetting s where s.company_id = d.company_id and s.fvind = 4101 and s.ffinid = d.ffyear);

-- ---------------------------------------------------------------- tables

-- POS's custom header and extra body (save_voucher writes fl_customheader<type> / fl_extrabody<type>): as the Sales
-- Invoice's, with per-company ids, row security, the read-only guard and a place in the tenant tables.
create table if not exists public.fl_customheader4101 (like public.fl_customheader3000 including defaults including constraints);
create table if not exists public.fl_extrabody4101 (like public.fl_extrabody3000 including defaults including constraints);
alter table public.fl_customheader4101 drop constraint if exists fl_customheader4101_pkey;
alter table public.fl_customheader4101 add constraint fl_customheader4101_pkey primary key (company_id, fcustomid);
alter table public.fl_extrabody4101 drop constraint if exists fl_extrabody4101_pkey;
alter table public.fl_extrabody4101 add constraint fl_extrabody4101_pkey primary key (company_id, feid);
alter table public.fl_customheader4101 alter column company_id set default app.current_company_id();
alter table public.fl_extrabody4101 alter column company_id set default app.current_company_id();
alter table public.fl_customheader4101 add constraint fl_customheader4101_company_fkey foreign key (company_id) references public.companies (id) on delete cascade;
alter table public.fl_extrabody4101 add constraint fl_extrabody4101_company_fkey foreign key (company_id) references public.companies (id) on delete cascade;
create trigger fl_customheader4101_id before insert on public.fl_customheader4101 for each row execute function app.assign_company_id_seq('fcustomid');
create trigger fl_extrabody4101_id before insert on public.fl_extrabody4101 for each row execute function app.assign_company_id_seq('feid');

create table public.fl_possettings (
    company_id   uuid not null default app.current_company_id() references public.companies (id) on delete cascade,
    fmasterid    integer not null default 1,
    fwalkin      integer not null default 0,        -- the walk-in customer (made when first needed)
    fcashacc     integer not null default 0,        -- where each payment mode is received
    fupiacc      integer not null default 0,
    fcardacc     integer not null default 0,
    fotheracc    integer not null default 0,
    fpointsper   numeric(12, 2) not null default 100,   -- rupees of net for 1 point (0: no points)
    fpointvalue  numeric(12, 2) not null default 1,     -- rupees a point is worth when redeemed
    fredeem      boolean not null default true,
    fincltax     boolean not null default true,        -- rates entered with the tax in
    constraint fl_possettings_pkey primary key (company_id, fmasterid)
);

create table public.fl_pospayment (
    company_id  uuid not null default app.current_company_id() references public.companies (id) on delete cascade,
    fmasterid   integer not null,
    fhid        integer not null,          -- the POS bill
    fdate       date not null,
    fmode       text not null check (fmode in ('cash', 'upi', 'card', 'other')),
    famount     numeric(14, 2) not null,   -- received, after the change given back
    faccount    integer not null,
    freceipt    integer not null default 0, -- the Receipt made for it
    fref        text not null default '',
    fcustomer   integer not null,
    fuser       integer not null default 0,
    fcreated    timestamptz not null default now(),
    constraint fl_pospayment_pkey primary key (company_id, fmasterid)
);
create index fl_pospayment_hid_idx on public.fl_pospayment (company_id, fhid);
create index fl_pospayment_date_idx on public.fl_pospayment (company_id, fdate);
create trigger fl_pospayment_id before insert on public.fl_pospayment for each row execute function app.assign_company_id_seq('fmasterid');

create table public.fl_pospoints (
    company_id  uuid not null default app.current_company_id() references public.companies (id) on delete cascade,
    fmasterid   integer not null,
    fhid        integer not null,
    fcustomer   integer not null,
    fdate       date not null,
    fearned     numeric(12, 2) not null default 0,
    fredeemed   numeric(12, 2) not null default 0,
    constraint fl_pospoints_pkey primary key (company_id, fmasterid)
);
create index fl_pospoints_customer_idx on public.fl_pospoints (company_id, fcustomer);
create trigger fl_pospoints_id before insert on public.fl_pospoints for each row execute function app.assign_company_id_seq('fmasterid');

do $$
declare
    t text;
begin
    foreach t in array array['fl_possettings', 'fl_pospayment', 'fl_pospoints', 'fl_customheader4101', 'fl_extrabody4101'] loop
        execute format('alter table public.%I enable row level security', t);
        execute format('revoke all on public.%I from anon, authenticated', t);
        execute format('grant select, insert, update, delete on public.%I to authenticated', t);
        execute format('create policy %I on public.%I for select to authenticated using (company_id = (select app.current_company_id()))', t || '_select', t);
        execute format('create policy %I on public.%I for insert to authenticated with check (company_id = (select app.current_company_id()))', t || '_insert', t);
        execute format('create policy %I on public.%I for update to authenticated using (company_id = (select app.current_company_id())) with check (company_id = (select app.current_company_id()))', t || '_update', t);
        execute format('create policy %I on public.%I for delete to authenticated using (company_id = (select app.current_company_id()))', t || '_delete', t);
        execute format('create trigger subscription_guard before insert or update or delete on public.%I for each statement execute function app.guard_company_write()', t);
    end loop;
end
$$;
insert into app.tenant_tables (table_name, kind) values ('fl_possettings', 'setting'), ('fl_pospayment', 'transaction'), ('fl_pospoints', 'transaction'),
    ('fl_customheader4101', 'transaction'), ('fl_extrabody4101', 'transaction')
on conflict do nothing;
-- Their zero-value templates for app.insert_row (save_voucher).
select app.refresh_zero_rows();

-- Every company (and the template, which new companies copy) with its settings: payments to its Cash account.
insert into public.fl_possettings (company_id, fmasterid, fcashacc)
select c.id, 1, coalesce((select a.fmasterid from public.fl_customermaster a where a.company_id = c.id and lower(btrim(a.fname)) = 'cash' and a.fisgrp = 0
                          order by a.fmasterid limit 1), 0)
from public.companies c
on conflict do nothing;

-- ---------------------------------------------------------------- a mobile number belongs to one customer

create or replace function app.mobile_key(p text)
returns text
language sql
immutable
set search_path = ''
as $$
    select case when length(regexp_replace(coalesce(p, ''), '\D', '', 'g')) >= 10 then right(regexp_replace(p, '\D', '', 'g'), 10) end
$$;

create or replace function app.unique_customer_mobile()
returns trigger
language plpgsql
set search_path = ''
as $$
declare
    other text;
begin
    if new.fisgrp = 1 or new.faccountype <> 7 or app.mobile_key(new.fmobile) is null then
        return new;
    end if;
    if tg_op = 'UPDATE' and app.mobile_key(new.fmobile) is not distinct from app.mobile_key(old.fmobile) then
        return new;
    end if;
    select a.fname into other from public.fl_customermaster a
    where a.company_id = new.company_id and a.fmasterid <> new.fmasterid and a.fisgrp = 0 and a.faccountype = 7
      and app.mobile_key(a.fmobile) = app.mobile_key(new.fmobile)
    limit 1;
    if other is not null then
        raise exception 'Mobile % already belongs to the customer %.', new.fmobile, other using errcode = '23505';
    end if;
    return new;
end
$$;
drop trigger if exists fl_customermaster_unique_mobile on public.fl_customermaster;
create trigger fl_customermaster_unique_mobile before insert or update on public.fl_customermaster
    for each row execute function app.unique_customer_mobile();

-- ---------------------------------------------------------------- rights and the month's count for POS receipts

-- As before; and while a POS bill is being saved (app.pos_receipts on, set only by save_pos_bill) its Receipts need
-- no Receipt right of their own.
create or replace function app.has_right(p_company uuid, p_module text, p_action text)
returns boolean
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    u record;
begin
    if auth.uid() is null then
        return true;   -- service role / migrations
    end if;
    if p_company is distinct from app.current_company_id() then
        return false;
    end if;
    if app.current_company_role() in ('owner', 'admin') then
        return true;
    end if;
    if p_module = 'Receipt' and p_action in ('add', 'allowusercontrol', 'delete') and current_setting('app.pos_receipts', true) = 'on' then
        return app.has_right(p_company, 'Pos', case when p_action = 'delete' then 'delete' else 'add' end);
    end if;
    -- POS adds customers (and the walk-in one) for a cashier with the POS Add right (app.pos_customer, set by them).
    if p_module = 'Account Master' and p_action = 'add' and current_setting('app.pos_customer', true) = 'on' then
        return app.has_right(p_company, 'Pos', 'add');
    end if;
    select f.fmasterid, f.block_user, r.rights into u
    from public.fl_user f left join public.fl_role r on r.company_id = f.company_id and r.froleid = f.roleid
    where f.company_id = p_company and f.auth_user_id = auth.uid();
    if u.fmasterid is null or coalesce(u.block_user, 0) = 1 then
        return false;
    end if;
    return u.fmasterid = 1 or (p_module || ',' || p_action) = any (string_to_array(coalesce(u.rights, ''), ';'));
end
$$;

-- As 20261209000100_subscriptions.sql; a POS bill's Receipts do not count (app.pos_receipts on).
create or replace function app.count_transaction()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
declare
    s     app_private.subscriptions;
    limit_ integer;
begin
    if current_setting('app.pos_receipts', true) = 'on' then
        return new;
    end if;
    s := app.subscription_of(new.company_id);
    if s.company_id is null then
        return new;
    end if;
    limit_ := case when now() < s.trial_ends_at then -1 else s.monthly_transaction_limit end;
    update app_private.subscriptions set current_month_usage = current_month_usage + 1, updated_at = now()
    where company_id = new.company_id and (limit_ < 0 or current_month_usage < limit_ or app.is_platform_admin());
    if not found then
        raise exception 'Monthly transaction limit reached (%/%). Please upgrade your plan to continue adding transactions.',
            s.current_month_usage, limit_ using errcode = 'MNQ01', hint = 'upgrade';
    end if;
    return new;
end
$$;

-- ---------------------------------------------------------------- customers

-- A customer's points: earned less redeemed.
create or replace function app.pos_points(p_company uuid, p_customer integer)
returns numeric
language sql
stable
set search_path = ''
as $$
    select coalesce(sum(fearned - fredeemed), 0) from public.fl_pospoints where company_id = p_company and fcustomer = p_customer
$$;

-- Customers (Sundry Debtors, not groups) by mobile, name or code: id, name, mobile and points.
create or replace function public.pos_customers(p_company_id uuid, p_query text default '', p_limit integer default 30)
returns table (id integer, name text, mobile text, points numeric)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
    q text := btrim(coalesce(p_query, ''));
    digits text := regexp_replace(q, '\D', '', 'g');
begin
    return query
    select a.fmasterid, a.fname::text, a.fmobile::text, app.pos_points(c, a.fmasterid)
    from public.fl_customermaster a
    where a.company_id = c and a.fisgrp = 0 and a.faccountype = 7 and a.fmasterid <> 0
      and (q = '' or a.fname ilike '%' || q || '%' or a.fcode ilike '%' || q || '%'
           or (length(digits) >= 3 and regexp_replace(a.fmobile, '\D', '', 'g') like '%' || digits || '%'))
    order by (length(digits) >= 3 and app.mobile_key(a.fmobile) = app.mobile_key(digits)) desc, a.fname
    limit greatest(1, least(coalesce(p_limit, 30), 100));
end
$$;

-- A new customer under Sundry Debtors (B2C, Unregistered, the company's city / state / country), unless the mobile
-- has one already. Returns {ok, id, name} or {ok: false, errors: {name / mobile}}.
create or replace function public.pos_create_customer(p_company_id uuid, p_name text, p_mobile text, p_email text default '')
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c      uuid := app.require_company(p_company_id);
    name_  text := btrim(coalesce(p_name, ''));
    mobile text := regexp_replace(coalesce(p_mobile, ''), '[^0-9+]', '', 'g');
    key_   text := app.mobile_key(p_mobile);
    d      record;
    taken  text;
    r      jsonb;
begin
    if name_ = '' then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('name', 'Enter the customer''s name.'));
    end if;
    if key_ is null then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('mobile', 'Enter a 10-digit mobile number.'));
    end if;
    select a.fname into taken from public.fl_customermaster a
    where a.company_id = c and a.fisgrp = 0 and a.faccountype = 7 and app.mobile_key(a.fmobile) = key_ limit 1;
    if taken is not null then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('mobile', 'This mobile belongs to ' || taken || '.'));
    end if;
    -- Two customers may share a name: the second one's carries its mobile.
    if exists (select 1 from public.fl_customermaster where company_id = c and lower(btrim(fname)) = lower(name_)) then
        name_ := left(name_, 85) || ' (' || right(key_, 10) || ')';
    end if;
    select fcity, fstate, fcountry into d from public.fl_companydetails where company_id = c and fmasterid = 1;
    perform set_config('app.pos_customer', 'on', true);
    r := public.save_account(c, jsonb_build_object(
        'id', 0, 'name', name_, 'code', '', 'parentId', 18, 'printName', name_, 'isActive', true, 'accountTypeId', 7,
        'taxpayerId', coalesce((select fmasterid from public.fl_taxpayer where company_id = c and lower(btrim(fname)) = 'unregistered' limit 1), 1),
        'businessTypeId', coalesce((select fmasterid from public.fl_businesstype where company_id = c and upper(btrim(fname)) = 'B2C' limit 1), 1),
        'gstin', '', 'pan', '', 'countryCode', '+91', 'mobile', right(key_, 10), 'extension', '', 'phone', '',
        'email', btrim(coalesce(p_email, '')), 'address', '', 'pin', '',
        'cityId', coalesce(d.fcity, 0), 'stateId', coalesce(d.fstate, 0), 'countryId', coalesce(d.fcountry, 0),
        'creditLimit', 0, 'creditDays', 0, 'paymentTermsId', 0, 'tamilName', '', 'custom', '{}'::jsonb));
    perform set_config('app.pos_customer', 'off', true);
    if (r ->> 'ok')::boolean then
        return r || jsonb_build_object('name', name_);
    end if;
    return r;
end
$$;

-- ---------------------------------------------------------------- settings

-- The walk-in customer: made under Sundry Debtors the first time it is needed.
create or replace function app.pos_walkin(p_company uuid)
returns integer
language plpgsql
set search_path = ''
as $$
declare
    id_ integer := (select fwalkin from public.fl_possettings where company_id = p_company and fmasterid = 1);
    d   record;
    r   jsonb;
begin
    if coalesce(id_, 0) > 0 and exists (select 1 from public.fl_customermaster where company_id = p_company and fmasterid = id_) then
        return id_;
    end if;
    select fmasterid into id_ from public.fl_customermaster where company_id = p_company and lower(btrim(fname)) = 'walk-in customer' and fisgrp = 0 limit 1;
    if id_ is null then
        select fcity, fstate, fcountry into d from public.fl_companydetails where company_id = p_company and fmasterid = 1;
        perform set_config('app.pos_customer', 'on', true);
        r := public.save_account(p_company, jsonb_build_object(
            'id', 0, 'name', 'Walk-in Customer', 'code', '', 'parentId', 18, 'printName', 'Walk-in Customer', 'isActive', true, 'accountTypeId', 7,
            'taxpayerId', coalesce((select fmasterid from public.fl_taxpayer where company_id = p_company and lower(btrim(fname)) = 'unregistered' limit 1), 1),
            'businessTypeId', coalesce((select fmasterid from public.fl_businesstype where company_id = p_company and upper(btrim(fname)) = 'B2C' limit 1), 1),
            'gstin', '', 'pan', '', 'countryCode', '', 'mobile', '', 'extension', '', 'phone', '', 'email', '', 'address', '', 'pin', '',
            'cityId', coalesce(d.fcity, 0), 'stateId', coalesce(d.fstate, 0), 'countryId', coalesce(d.fcountry, 0),
            'creditLimit', 0, 'creditDays', 0, 'paymentTermsId', 0, 'tamilName', '', 'custom', '{}'::jsonb));
        perform set_config('app.pos_customer', 'off', true);
        if not coalesce((r ->> 'ok')::boolean, false) then
            raise exception 'The walk-in customer could not be made: %', r::text;
        end if;
        id_ := (r ->> 'id')::integer;
    end if;
    insert into public.fl_possettings (company_id, fmasterid) values (p_company, 1) on conflict do nothing;
    update public.fl_possettings set fwalkin = id_ where company_id = p_company and fmasterid = 1;
    return id_;
end
$$;

-- POS Settings with the accounts' names, the walk-in customer (made when missing) and whether the user may change them.
create or replace function public.pos_settings(p_company_id uuid)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c  uuid := app.require_company(p_company_id);
    s  public.fl_possettings;
    walk integer;
begin
    insert into public.fl_possettings (company_id, fmasterid) values (c, 1) on conflict do nothing;
    walk := app.pos_walkin(c);
    select * into s from public.fl_possettings where company_id = c and fmasterid = 1;
    return jsonb_build_object(
        'walkInId', walk,
        'walkInName', (select fname from public.fl_customermaster where company_id = c and fmasterid = walk),
        'cash', jsonb_build_object('id', s.fcashacc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fcashacc)),
        'upi', jsonb_build_object('id', s.fupiacc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fupiacc)),
        'card', jsonb_build_object('id', s.fcardacc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fcardacc)),
        'other', jsonb_build_object('id', s.fotheracc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fotheracc)),
        'pointsPer', s.fpointsper, 'pointValue', s.fpointvalue, 'redeem', s.fredeem, 'inclusive', s.fincltax,
        'canEdit', app.has_right(c, 'Pos', 'edit') or app.can_manage_users());
end
$$;

-- p_input: {cash, upi, card, other (account ids; 0: not taken), pointsPer, pointValue, redeem, inclusive}.
create or replace function public.save_pos_settings(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c    uuid := app.require_company(p_company_id);
    i    jsonb := coalesce(p_input, '{}');
    errs jsonb := '{}';
    k    text;
    acc  integer;
begin
    if not (app.has_right(c, 'Pos', 'edit') or app.can_manage_users()) then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to the POS Settings.');
    end if;
    if coalesce((i ->> 'cash')::integer, 0) = 0 then
        errs := errs || jsonb_build_object('cash', 'Choose the cash account.');
    end if;
    foreach k in array array['cash', 'upi', 'card', 'other'] loop
        acc := coalesce((i ->> k)::integer, 0);
        if acc <> 0 and not exists (select 1 from public.fl_customermaster where company_id = c and fmasterid = acc and fisgrp = 0) then
            errs := errs || jsonb_build_object(k, 'Choose an account.');
        end if;
    end loop;
    if coalesce((i ->> 'pointsPer')::numeric, 0) < 0 then errs := errs || jsonb_build_object('pointsPer', 'Enter 0 or more.'); end if;
    if coalesce((i ->> 'pointValue')::numeric, 0) < 0 then errs := errs || jsonb_build_object('pointValue', 'Enter 0 or more.'); end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;
    insert into public.fl_possettings (company_id, fmasterid) values (c, 1) on conflict do nothing;
    update public.fl_possettings set
        fcashacc = coalesce((i ->> 'cash')::integer, 0), fupiacc = coalesce((i ->> 'upi')::integer, 0),
        fcardacc = coalesce((i ->> 'card')::integer, 0), fotheracc = coalesce((i ->> 'other')::integer, 0),
        fpointsper = coalesce((i ->> 'pointsPer')::numeric, 0), fpointvalue = coalesce((i ->> 'pointValue')::numeric, 0),
        fredeem = coalesce((i ->> 'redeem')::boolean, true), fincltax = coalesce((i ->> 'inclusive')::boolean, true)
    where company_id = c and fmasterid = 1;
    return jsonb_build_object('ok', true);
end
$$;

-- ---------------------------------------------------------------- the bill

-- p_input: {bill: <save_voucher input of a POS bill; footer slots 0-1 discount and points value>,
--           payments: [{mode: cash|upi|card|other, amount, ref}], redeemPoints: n}.
-- Saves the bill, a Receipt per payment against it (the change back taken off the cash), the points and the
-- payments, all or nothing. Returns {ok, id, number, net, paid, change, due, earned, points} or save_voucher's errors.
create or replace function public.save_pos_bill(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c        uuid := app.require_company(p_company_id);
    i        jsonb := coalesce(p_input, '{}');
    bill     jsonb := coalesce(i -> 'bill', '{}');
    s        public.fl_possettings;
    customer integer := coalesce((bill ->> 'partyId')::integer, 0);
    walk     integer;
    redeem   numeric := greatest(coalesce((i ->> 'redeemPoints')::numeric, 0), 0);
    have     numeric;
    r        jsonb;
    hid      integer;
    number_  text;
    v_date   date := coalesce(nullif(bill ->> 'date', '')::date, current_date);
    net      numeric;
    paid     numeric := 0;
    change_  numeric := 0;
    earned   numeric := 0;
    p        jsonb;
    amt      numeric;
    acc      integer;
    bill_no  bigint;
    rr       jsonb;
    me       record;
    cash_in  numeric := 0;
begin
    if (bill ? 'id') and coalesce((bill ->> 'id')::integer, 0) > 0 then
        return jsonb_build_object('ok', false, 'message', 'A saved POS bill cannot be changed. Delete it and make it again.');
    end if;
    perform public.pos_settings(c);
    select * into s from public.fl_possettings where company_id = c and fmasterid = 1;
    walk := s.fwalkin;
    if customer = 0 then
        customer := walk;
        bill := bill || jsonb_build_object('partyId', walk);
    end if;
    -- The company's currency when the bill names none.
    if coalesce((bill ->> 'currencyId')::integer, 0) = 0 then
        bill := bill || jsonb_build_object('currencyId', coalesce((select currid from public.fl_currency where company_id = c and currid <> 0 order by currid limit 1), 0));
    end if;
    -- Payments: known modes, an account for each, no negative amounts.
    for p in select e from jsonb_array_elements(coalesce(i -> 'payments', '[]')) e loop
        amt := coalesce((p ->> 'amount')::numeric, 0);
        if amt < 0 then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('payments', 'A payment cannot be negative.'));
        end if;
        if amt > 0 and (case p ->> 'mode' when 'cash' then s.fcashacc when 'upi' then s.fupiacc when 'card' then s.fcardacc when 'other' then s.fotheracc else -1 end) <= 0 then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('payments',
                'Set the ' || upper(coalesce(p ->> 'mode', '?')) || ' account in POS Settings first.'));
        end if;
        paid := paid + amt;
        if p ->> 'mode' = 'cash' then cash_in := cash_in + amt; end if;
    end loop;
    -- Points redeemed: the customer's, not the walk-in one's, and worth what the footer takes off.
    if redeem > 0 then
        if not s.fredeem or s.fpointvalue <= 0 then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('points', 'Points are not redeemed in POS (POS Settings).'));
        end if;
        if customer = walk then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('points', 'Choose the customer to redeem their points.'));
        end if;
        have := app.pos_points(c, customer);
        if redeem > have then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('points', format('%s has %s points.', (select fname from public.fl_customermaster where company_id = c and fmasterid = customer), have)));
        end if;
        bill := jsonb_set(bill, '{footer}', coalesce(bill -> 'footer', '{}') || jsonb_build_object('1', (redeem * s.fpointvalue)::text));
    else
        bill := jsonb_set(bill, '{footer}', coalesce(bill -> 'footer', '{}') || jsonb_build_object('1', ''));
    end if;

    perform set_config('app.pos_bill', 'on', true);
    r := public.save_voucher(c, 4101, bill, false);
    perform set_config('app.pos_bill', 'off', true);
    if not coalesce((r ->> 'ok')::boolean, false) then
        return r;
    end if;
    hid := (r ->> 'id')::integer;
    number_ := r ->> 'number';
    select f.fscreenvalue16 into net from public.fl_screenfooter f where f.company_id = c and f.fscreenid = hid;
    net := coalesce(net, 0);
    change_ := greatest(paid - net, 0);
    if change_ > cash_in + 0.005 then
        raise exception 'Change can only be given back from cash: % more than the bill was paid by UPI / card / others.', round(change_ - cash_in, 2)
            using errcode = 'P0001';
    end if;
    if customer <> walk and s.fpointsper > 0 then
        earned := floor(net / s.fpointsper);
    end if;
    -- The bill's open bill, for the receipts to adjust.
    -- (as app.open_bills numbers it: a negative reference shifted back)
    select case when b.fref < 0 then b.fref + 432147483648 else b.fref end into bill_no
    from public.fl_billadjust b join public.fl_data d on d.company_id = b.company_id and d.fbid = b.frefid
    where b.company_id = c and d.fhid = hid and b.faccid = customer order by b.fref limit 1;
    select * into me from app.manishee_user(c);

    perform set_config('app.pos_receipts', 'on', true);
    for p in select e from jsonb_array_elements(coalesce(i -> 'payments', '[]')) e loop
        amt := coalesce((p ->> 'amount')::numeric, 0);
        if p ->> 'mode' = 'cash' then
            amt := amt - change_;
        end if;
        continue when amt <= 0;
        acc := case p ->> 'mode' when 'cash' then s.fcashacc when 'upi' then s.fupiacc when 'card' then s.fcardacc else s.fotheracc end;
        rr := public.save_voucher(c, 701, jsonb_build_object(
            'date', v_date, 'dueDate', v_date, 'partyId', customer, 'accountId', acc, 'amount', amt, 'remainderOnAccount', true,
            'currencyId', (bill ->> 'currencyId')::integer,
            'customerOrderNo', number_, 'custom', '{}'::jsonb, 'footer', '{}'::jsonb, 'lines', '[]'::jsonb,
            'adjustments', case when bill_no is null then '[]'::jsonb else jsonb_build_array(jsonb_build_object('billNo', bill_no, 'amount', amt)) end,
            'confirmNegativeStock', false), false);
        if not coalesce((rr ->> 'ok')::boolean, false) then
            raise exception 'The % receipt was not saved: %', upper(p ->> 'mode'),
                coalesce(rr ->> 'message', (select string_agg(value, ' ') from jsonb_each_text(coalesce(rr -> 'errors', '{}')))) using errcode = 'P0001';
        end if;
        insert into public.fl_pospayment (company_id, fmasterid, fhid, fdate, fmode, famount, faccount, freceipt, fref, fcustomer, fuser)
        values (c, null, hid, v_date, p ->> 'mode', amt, acc, (rr ->> 'id')::integer, left(coalesce(p ->> 'ref', ''), 60), customer, coalesce(me.user_id, 0));
    end loop;
    perform set_config('app.pos_receipts', 'off', true);

    if earned > 0 or redeem > 0 then
        insert into public.fl_pospoints (company_id, fmasterid, fhid, fcustomer, fdate, fearned, fredeemed) values (c, null, hid, customer, v_date, earned, redeem);
    end if;
    -- The bill's footer keeps what was paid, the change and the points earned.
    update public.fl_screenfooter set
        fscreenvalue3 = (select coalesce(sum((e ->> 'amount')::numeric), 0) from jsonb_array_elements(coalesce(i -> 'payments', '[]')) e where e ->> 'mode' = 'cash'),
        fscreenvalue4 = (select coalesce(sum((e ->> 'amount')::numeric), 0) from jsonb_array_elements(coalesce(i -> 'payments', '[]')) e where e ->> 'mode' = 'upi'),
        fscreenvalue5 = (select coalesce(sum((e ->> 'amount')::numeric), 0) from jsonb_array_elements(coalesce(i -> 'payments', '[]')) e where e ->> 'mode' = 'card'),
        fscreenvalue6 = (select coalesce(sum((e ->> 'amount')::numeric), 0) from jsonb_array_elements(coalesce(i -> 'payments', '[]')) e where e ->> 'mode' = 'other'),
        fscreenvalue7 = paid, fscreenvalue8 = change_, fscreenvalue9 = earned
    where company_id = c and fscreenid = hid;
    return jsonb_build_object('ok', true, 'id', hid, 'number', number_, 'net', net, 'paid', paid, 'change', change_,
        'due', greatest(net - (paid - change_), 0), 'earned', earned, 'points', case when customer = walk then null else app.pos_points(c, customer) end);
end
$$;

-- Deletes a POS bill with its Receipts, payments and points (POS Delete right).
create or replace function public.delete_pos_bill(p_company_id uuid, p_id integer)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c   uuid := app.require_company(p_company_id);
    rec record;
    r   jsonb;
begin
    if not app.has_right(c, 'Pos', 'delete') then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to delete POS bills.');
    end if;
    perform set_config('app.pos_receipts', 'on', true);
    for rec in select freceipt from public.fl_pospayment where company_id = c and fhid = p_id and freceipt > 0 loop
        r := public.delete_voucher(c, 701, rec.freceipt);
        if not coalesce((r ->> 'ok')::boolean, false) then
            raise exception 'A receipt of the bill could not be deleted: %', coalesce(r ->> 'message', r::text) using errcode = 'P0001';
        end if;
    end loop;
    perform set_config('app.pos_receipts', 'off', true);
    delete from public.fl_pospayment where company_id = c and fhid = p_id;
    delete from public.fl_pospoints where company_id = c and fhid = p_id;
    perform set_config('app.pos_bill', 'on', true);
    return public.delete_voucher(c, 4101, p_id);
end
$$;

-- A POS bill is made and deleted only through save_pos_bill / delete_pos_bill (its receipts, payments and points go
-- with it): any other insert, change or delete of its header is refused.
create or replace function app.pos_bill_guard()
returns trigger
language plpgsql
set search_path = ''
as $$
declare
    row_ jsonb := to_jsonb(case when tg_op = 'DELETE' then old else new end);
begin
    -- fl_header names the type in vind, fl_data in fvchindex (a deleted voucher's lines are marked, not removed).
    if coalesce((row_ ->> 'vind')::integer, (row_ ->> 'fvchindex')::integer, 0) = 4101 and auth.uid() is not null
       and current_setting('app.pos_bill', true) is distinct from 'on' then
        raise exception 'A POS bill is made, and deleted, only in POS.' using errcode = 'P0001';
    end if;
    return case when tg_op = 'DELETE' then old else new end;
end
$$;
revoke all on function app.pos_bill_guard() from public, anon, authenticated;
drop trigger if exists fl_header_pos_guard on public.fl_header;
create trigger fl_header_pos_guard before insert or update or delete on public.fl_header for each row execute function app.pos_bill_guard();
drop trigger if exists fl_data_pos_guard on public.fl_data;
create trigger fl_data_pos_guard before insert or update or delete on public.fl_data for each row execute function app.pos_bill_guard();

-- ---------------------------------------------------------------- reports

-- POS bills of a period: the customer, the bill's values without and with tax, how it was paid and the points.
create or replace function public.report_pos_bills(p_company_id uuid, p_from date, p_to date)
returns table (hid integer, vno text, fdate date, customer text, mobile text, taxable double precision, cgst double precision, sgst double precision,
               igst double precision, cess double precision, discount double precision, net double precision, cash numeric, upi numeric,
               card numeric, other numeric, change numeric, due numeric, earned numeric, redeemed numeric)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not (app.has_right(c, 'POS Report', 'view') or app.has_right(c, 'Pos', 'view')) then
        raise exception 'You don''t have rights to the POS Report.' using errcode = '42501';
    end if;
    return query
    with bills as (
        select h.hid, h.vno::text as vno, min(d.fdate) as fdate, max(case when d.ffirstrowflag = 0 then d.fdebitacc end) as party
        from public.fl_header h join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid and d.fvchindex = 4101 and d.fsuspendflg <> 2
        where h.company_id = c and h.vind = 4101 and d.fdate between p_from and p_to
        group by h.hid, h.vno
    ), lines as (
        select d.fhid, sum(coalesce(sd.ftaxableval, 0)) as taxable, sum(coalesce(sd.fcgstval, 0)) as cgst, sum(coalesce(sd.fsgstval, 0)) as sgst,
               sum(coalesce(sd.figstval, 0)) as igst, sum(coalesce(sd.fcessval, 0)) as cess
        from public.fl_data d
        left join public.fl_screendata sd on sd.company_id = d.company_id and sd.fscreenid = d.fbid
        where d.company_id = c and d.fvchindex = 4101 and d.fhid in (select b.hid from bills b) and d.fsuspendflg <> 2 and d.fprodid > 0
        group by d.fhid
    ), pays as (
        select x.fhid, sum(case when x.fmode = 'cash' then x.famount else 0 end) as cash, sum(case when x.fmode = 'upi' then x.famount else 0 end) as upi,
               sum(case when x.fmode = 'card' then x.famount else 0 end) as card, sum(case when x.fmode = 'other' then x.famount else 0 end) as other,
               sum(x.famount) as received
        from public.fl_pospayment x where x.company_id = c and x.fhid in (select b.hid from bills b) group by x.fhid
    )
    select b.hid, b.vno, b.fdate, coalesce(a.fname, '')::text, coalesce(a.fmobile, '')::text,
           coalesce(l.taxable, 0), coalesce(l.cgst, 0), coalesce(l.sgst, 0), coalesce(l.igst, 0), coalesce(l.cess, 0),
           coalesce(f.fscreenvalue1, 0) + coalesce(f.fscreenvalue2, 0), coalesce(f.fscreenvalue16, 0),
           coalesce(pa.cash, 0), coalesce(pa.upi, 0), coalesce(pa.card, 0), coalesce(pa.other, 0), coalesce(f.fscreenvalue8, 0)::numeric,
           greatest(coalesce(f.fscreenvalue16, 0)::numeric - coalesce(pa.received, 0), 0),
           coalesce((select sum(pt.fearned) from public.fl_pospoints pt where pt.company_id = c and pt.fhid = b.hid), 0),
           coalesce((select sum(pt.fredeemed) from public.fl_pospoints pt where pt.company_id = c and pt.fhid = b.hid), 0)
    from bills b
    left join lines l on l.fhid = b.hid
    left join pays pa on pa.fhid = b.hid
    left join public.fl_screenfooter f on f.company_id = c and f.fscreenid = b.hid
    left join public.fl_customermaster a on a.company_id = c and a.fmasterid = b.party
    order by b.fdate, b.vno;
end
$$;

-- Money received by POS in a period, by day and mode: Cash, UPI, Card, Others (after the change given back).
create or replace function public.report_pos_collection(p_company_id uuid, p_from date, p_to date)
returns table (fdate date, mode text, bills bigint, amount numeric)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not (app.has_right(c, 'POS Report', 'view') or app.has_right(c, 'Pos', 'view')) then
        raise exception 'You don''t have rights to the POS Report.' using errcode = '42501';
    end if;
    return query
    select x.fdate, x.fmode, count(distinct x.fhid), sum(x.famount)
    from public.fl_pospayment x
    where x.company_id = c and x.fdate between p_from and p_to
    group by x.fdate, x.fmode
    order by x.fdate, array_position(array['cash', 'upi', 'card', 'other'], x.fmode);
end
$$;

revoke all on function app.mobile_key(text), app.unique_customer_mobile(), app.pos_points(uuid, integer), app.pos_walkin(uuid) from public, anon;
grant execute on function app.mobile_key(text), app.pos_points(uuid, integer), app.pos_walkin(uuid) to authenticated;
revoke all on function public.pos_customers(uuid, text, integer), public.pos_create_customer(uuid, text, text, text), public.pos_settings(uuid),
    public.save_pos_settings(uuid, jsonb), public.save_pos_bill(uuid, jsonb), public.delete_pos_bill(uuid, integer),
    public.report_pos_bills(uuid, date, date), public.report_pos_collection(uuid, date, date) from public, anon;
grant execute on function public.pos_customers(uuid, text, integer), public.pos_create_customer(uuid, text, text, text), public.pos_settings(uuid),
    public.save_pos_settings(uuid, jsonb), public.save_pos_bill(uuid, jsonb), public.delete_pos_bill(uuid, integer),
    public.report_pos_bills(uuid, date, date), public.report_pos_collection(uuid, date, date) to authenticated;

-- The isolation guard after every migration.
do $$
declare
    problems text;
begin
    select string_agg(object || ': ' || problem, E'\n') into problems from app.tenant_isolation_problems() where object like 'fl_pos%' or object like 'fl_%4101';
    if problems is not null then
        raise exception E'Company isolation check failed:\n%', problems;
    end if;
end
$$;
