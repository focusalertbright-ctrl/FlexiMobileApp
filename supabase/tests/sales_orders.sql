-- Sales Order -> Sales Invoice (20270205000100_sales_orders.sql), on the linked database in one transaction that is
-- rolled back (nothing is kept):
--     npx -y supabase@2.119.0 db query --linked -f supabase/tests/sales_orders.sql
-- Each row is a check with what it expects and what happened; the last row counts the failures (0 to pass).
-- Uses CFG Solutions as its owner, with the customer, Sales A/c and first product line of its latest Sales Invoice.

begin;

create temp table t_out (n serial, step text, expect text, got text);
grant all on t_out to authenticated;
grant all on sequence t_out_n_seq to authenticated;
create temp table t_ids (k text primary key, v jsonb);
grant all on t_ids to authenticated;

create function pg_temp.check(p_step text, p_expect text, p_got text) returns void language sql as $f$
  insert into t_out (step, expect, got) values (p_step, p_expect, coalesce(p_got, '(null)'));
$f$;

create temp table t_inv as
select d.fdebitacc as party, d.fcreditacc as account, d.fprodid as product, d.funit as unit, d.ftax as tax from public.fl_data d
where d.company_id = 'f81aaa46-6819-4b0e-acd3-64665c0868d9' and d.fvchindex = 3000 and d.ffirstrowflag = 0 and d.fsuspendflg = 0 and d.fprodid <> 0
order by d.fbid desc limit 1;
grant select on t_inv to authenticated;

-- A voucher for the customer: one line of the product at 1000, [p_qty] of it, linked to [p_link].
create function pg_temp.voucher(p_qty numeric, p_link integer default 0, p_id integer default 0) returns jsonb language sql as $f$
  select jsonb_build_object('date', current_date, 'dueDate', current_date, 'partyId', (select party from t_inv), 'accountId', (select account from t_inv),
     'placeOfSupplyId', 0, 'paymentTermsId', 0, 'updateStock', true, 'roundOff', 0, 'customerOrderNo', '', 'custom', '{}'::jsonb, 'footer', '{}'::jsonb,
     'currencyId', (select min(currid) from public.fl_currency where company_id = 'f81aaa46-6819-4b0e-acd3-64665c0868d9' and currid <> 0),
     'lines', jsonb_build_array(jsonb_build_object('productId', (select product from t_inv), 'unitId', (select unit from t_inv), 'quantity', p_qty, 'rate', 1000,
                                                   'taxId', (select tax from t_inv), 'description', '',
                                                   'entries', '{}'::jsonb) || case when p_link > 0 then jsonb_build_object('link', p_link) else '{}' end),
     'amount', 0, 'remainderOnAccount', true, 'adjustments', '[]'::jsonb, 'confirmNegativeStock', true)
     || case when p_id > 0 then jsonb_build_object('id', p_id) else '{}'::jsonb end;
$f$;
create function pg_temp.pending(p_order integer) returns text language sql as $f$
  select coalesce(string_agg(pending::numeric(14, 3)::text, ',' order by link), 'none')
  from public.sales_order_pending('f81aaa46-6819-4b0e-acd3-64665c0868d9', 0, 0, p_order)
$f$;
create function pg_temp.status(p_order integer) returns text language sql as $f$
  select status || ' ' || delivered::text from public.report_sales_orders('f81aaa46-6819-4b0e-acd3-64665c0868d9', current_date - 1, current_date + 1) where hid = p_order
$f$;
grant execute on all functions in schema pg_temp to authenticated;

-- The company may be read-only (its trial over): open for this test only (rolled back).
update app_private.subscriptions set trial_ends_at = now() + interval '1 day' where company_id = 'f81aaa46-6819-4b0e-acd3-64665c0868d9';
update public.profiles set company_id = 'f81aaa46-6819-4b0e-acd3-64665c0868d9' where id = 'f18b8b97-1bc5-4263-9022-e919bc222624';
select set_config('request.jwt.claims', json_build_object('sub', 'f18b8b97-1bc5-4263-9022-e919bc222624', 'role', 'authenticated')::text, true);
set local role authenticated;

select pg_temp.check('off by default', 'false', public.supply_chain_settings('f81aaa46-6819-4b0e-acd3-64665c0868d9') ->> 'salesOrders');
select pg_temp.check('off: a new Sales Order is refused', 'Sales Orders are off: turn on Sales Order into Sales Invoice in Supply Chain Settings.',
  public.save_voucher('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3301, pg_temp.voucher(10), false) #>> '{errors,lines}');

select pg_temp.check('turned on', 'true', public.save_supply_chain_settings('f81aaa46-6819-4b0e-acd3-64665c0868d9',
  '{"salesOrders": true, "customerOnly": true, "mandatory": false, "cannotExceed": true, "tolerance": 0}') ->> 'ok');
select pg_temp.check('settings read back', 'true true false true',
  (select concat_ws(' ', v ->> 'salesOrders', v ->> 'customerOnly', v ->> 'mandatory', v ->> 'cannotExceed')
   from (select public.supply_chain_settings('f81aaa46-6819-4b0e-acd3-64665c0868d9') v) x));

insert into t_ids select 'order', public.save_voucher('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3301, pg_temp.voucher(10), false);
select pg_temp.check('order saves', 'true', (select coalesce(v ->> 'ok', v::text) from t_ids where k = 'order'));
insert into t_ids select 'oid', to_jsonb((v ->> 'id')::integer) from t_ids where k = 'order';
select pg_temp.check('order line has a link id', 'true',
  (select (flink1 > 0)::text from public.fl_data where company_id = 'f81aaa46-6819-4b0e-acd3-64665c0868d9' and fhid = (select (v #>> '{}')::integer from t_ids where k = 'oid')
     and fvchindex = 3301 and fprodid <> 0));
insert into t_ids select 'link', to_jsonb(link) from public.sales_order_pending('f81aaa46-6819-4b0e-acd3-64665c0868d9', 0, 0, (select (v #>> '{}')::integer from t_ids where k = 'oid'));
select pg_temp.check('all 10 pending, open', '10.000 | open false',
  pg_temp.pending((select (v #>> '{}')::integer from t_ids where k = 'oid')) || ' | ' || pg_temp.status((select (v #>> '{}')::integer from t_ids where k = 'oid')));

select pg_temp.check('an order with nothing invoiced may be edited', 'true',
  public.save_voucher('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3301,
    pg_temp.voucher(10, 0, (select (v #>> '{}')::integer from t_ids where k = 'oid')), false) ->> 'ok');
-- the edit gave the line a new link id
delete from t_ids where k = 'link';
insert into t_ids select 'link', to_jsonb(link) from public.sales_order_pending('f81aaa46-6819-4b0e-acd3-64665c0868d9', 0, 0, (select (v #>> '{}')::integer from t_ids where k = 'oid'));

select pg_temp.check('more than pending is refused', 'Line 1: only 10 pending on Sales Order ' ||
    (select vno::text from public.fl_header where company_id = 'f81aaa46-6819-4b0e-acd3-64665c0868d9' and hid = (select (v #>> '{}')::integer from t_ids where k = 'oid')) || '.',
  public.save_voucher('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3000, pg_temp.voucher(11, (select (v #>> '{}')::integer from t_ids where k = 'link')), false)
    #>> '{errors,lines.0.quantity}');
insert into t_ids select 'inv', public.save_voucher('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3000,
  pg_temp.voucher(4, (select (v #>> '{}')::integer from t_ids where k = 'link')), false);
select pg_temp.check('invoice of 4 from the order saves', 'true', (select coalesce(v ->> 'ok', v::text) from t_ids where k = 'inv'));
select pg_temp.check('6 pending, part invoiced', '6.000 | part false',
  pg_temp.pending((select (v #>> '{}')::integer from t_ids where k = 'oid')) || ' | ' || pg_temp.status((select (v #>> '{}')::integer from t_ids where k = 'oid')));
select pg_temp.check('the invoice line loads with its link and order', 'true',
  (select ((v #>> '{input,lines,0,link}')::integer = (select (v #>> '{}')::integer from t_ids where k = 'link') and v #>> '{input,lines,0,linkOrder}' is not null)::text
   from (select public.voucher_input('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3000, (select (v ->> 'id')::integer from t_ids where k = 'inv')) v) x));
select pg_temp.check('the invoice is edited to 6, its link kept', 'true',
  public.save_voucher('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3000,
    pg_temp.voucher(6, (select (v #>> '{}')::integer from t_ids where k = 'link'), (select (v ->> 'id')::integer from t_ids where k = 'inv')), false) ->> 'ok');
select pg_temp.check('4 pending', '4.000', pg_temp.pending((select (v #>> '{}')::integer from t_ids where k = 'oid')));

select pg_temp.check('a linked order cannot be edited', 'A Sales Invoice is made from this Sales Order: it cannot be changed. Close it, or delete those invoices first.',
  public.save_voucher('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3301,
    pg_temp.voucher(10, 0, (select (v #>> '{}')::integer from t_ids where k = 'oid')), false) ->> 'message');
select pg_temp.check('a linked order cannot be deleted', 'A Sales Invoice is made from this Sales Order: delete those invoices first, or close the order.',
  public.delete_voucher('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3301, (select (v #>> '{}')::integer from t_ids where k = 'oid')) ->> 'message');

select pg_temp.check('marked delivered', 'true', public.set_sales_order_state('f81aaa46-6819-4b0e-acd3-64665c0868d9',
  (select (v #>> '{}')::integer from t_ids where k = 'oid'), 'deliver') ->> 'ok');
select pg_temp.check('closed by hand', 'true', public.set_sales_order_state('f81aaa46-6819-4b0e-acd3-64665c0868d9',
  (select (v #>> '{}')::integer from t_ids where k = 'oid'), 'close') ->> 'ok');
select pg_temp.check('closed: nothing offered, status closed and delivered', 'none | closed true',
  pg_temp.pending((select (v #>> '{}')::integer from t_ids where k = 'oid')) || ' | ' || pg_temp.status((select (v #>> '{}')::integer from t_ids where k = 'oid')));
select pg_temp.check('closed: a new invoice from it is refused', 'Line 1: Sales Order ' ||
    (select vno::text from public.fl_header where company_id = 'f81aaa46-6819-4b0e-acd3-64665c0868d9' and hid = (select (v #>> '{}')::integer from t_ids where k = 'oid')) || ' is closed.',
  public.save_voucher('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3000, pg_temp.voucher(1, (select (v #>> '{}')::integer from t_ids where k = 'link')), false)
    #>> '{errors,lines.0.productId}');
select pg_temp.check('reopened', '4.000', (select pg_temp.pending((select (v #>> '{}')::integer from t_ids where k = 'oid'))
  from (select public.set_sales_order_state('f81aaa46-6819-4b0e-acd3-64665c0868d9', (select (v #>> '{}')::integer from t_ids where k = 'oid'), 'reopen')) x));

select pg_temp.check('the invoice is deleted', 'true',
  public.delete_voucher('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3000, (select (v ->> 'id')::integer from t_ids where k = 'inv')) ->> 'ok');
select pg_temp.check('all 10 pending again', '10.000', pg_temp.pending((select (v #>> '{}')::integer from t_ids where k = 'oid')));

select pg_temp.check('mandatory: a line not from an order is refused', 'Line 1: take it from a Sales Order (Supply Chain Settings: Mandatory).',
  (select public.save_voucher('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3000, pg_temp.voucher(1), false) #>> '{errors,lines.0.productId}'
   from (select public.save_supply_chain_settings('f81aaa46-6819-4b0e-acd3-64665c0868d9',
           '{"salesOrders": true, "customerOnly": true, "mandatory": true, "cannotExceed": true, "tolerance": 0}')) x));
select pg_temp.check('the order is deleted', 'true',
  public.delete_voucher('f81aaa46-6819-4b0e-acd3-64665c0868d9', 3301, (select (v #>> '{}')::integer from t_ids where k = 'oid')) ->> 'ok');

reset role;
select n, step, expect, got, case when expect = got then 'ok' else 'FAIL' end as result from t_out
union all select 1000000, 'failures', '0', count(*) filter (where expect <> got)::text, '' from t_out
order by 1;
rollback;
