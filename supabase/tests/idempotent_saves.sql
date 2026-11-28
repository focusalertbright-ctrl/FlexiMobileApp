-- Checks of save_voucher_once / save_pos_bill_once (a save sent twice makes one voucher).
--
-- Runs on the linked database in one transaction and rolls back:
--     npx -y supabase@2.119.0 db query --linked -f supabase/tests/idempotent_saves.sql
-- Each row is a check with what it expects and what happened; the last row counts the failures (0 to pass).
-- The test company is CFG Solutions (its owner saves; product 2, GST 28%, the walk-in customer, Cash 16).

begin;

create temp table t_out (n serial, step text, expect text, got text);
grant all on t_out to authenticated;
grant all on sequence t_out_n_seq to authenticated;

create function pg_temp.check(p_step text, p_expect text, p_got text) returns void language sql as $f$
  insert into t_out (step, expect, got) values (p_step, p_expect, coalesce(p_got, '(null)'));
$f$;

-- A Sales Invoice to the walk-in customer: [qty] of product 2 at 1,000.
create function pg_temp.invoice(p_qty numeric) returns jsonb language sql as $f$
  select jsonb_build_object('date', current_date, 'dueDate', current_date,
     'partyId', (select fwalkin from public.fl_possettings where company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and fmasterid = 1),
     'accountId', 27, 'placeOfSupplyId', 9, 'paymentTermsId', 0, 'updateStock', true, 'roundOff', 0, 'customerOrderNo', '', 'custom', '{}'::jsonb,
     'footer', '{}'::jsonb, 'currencyId', (select min(currid) from public.fl_currency where company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and currid <> 0),
     'lines', jsonb_build_array(jsonb_build_object('productId', 2, 'unitId', 22, 'quantity', p_qty, 'rate', 1000, 'taxId', 2, 'description', '', 'entries', '{}'::jsonb)),
     'amount', 0, 'remainderOnAccount', true, 'adjustments', '[]'::jsonb, 'confirmNegativeStock', true);
$f$;

create function pg_temp.invoices() returns integer language sql as $f$
  select count(*)::integer from public.fl_header where company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and vind = 3000
$f$;

create function pg_temp.bills() returns integer language sql as $f$
  select count(*)::integer from public.fl_header where company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and vind = 4101
$f$;

update public.profiles set company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' where id = 'f18b8b97-1bc5-4263-9022-e919bc222624';
select set_config('request.jwt.claims', json_build_object('sub', 'f18b8b97-1bc5-4263-9022-e919bc222624', 'role', 'authenticated')::text, true);
set local role authenticated;
select public.pos_settings('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd');
create temp table t_ids (k text primary key, v jsonb);
create temp table t_count (k text primary key, v integer);
insert into t_count values ('invoices', pg_temp.invoices()), ('bills', pg_temp.bills());

-- A Sales Invoice, sent three times with one request id.
insert into t_ids select 'first', public.save_voucher_once('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 3000, pg_temp.invoice(1), false,
  '11111111-1111-4111-8111-111111111111');
select pg_temp.check('the first save', 'true', (select v ->> 'ok' from t_ids where k = 'first'));
insert into t_ids select 'again', public.save_voucher_once('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 3000, pg_temp.invoice(1), false,
  '11111111-1111-4111-8111-111111111111');
insert into t_ids select 'third', public.save_voucher_once('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 3000, pg_temp.invoice(1), false,
  '11111111-1111-4111-8111-111111111111');
select pg_temp.check('sent again: the first answer (the same voucher, marked repeated)', 'true true',
  (select ((select v ->> 'id' from t_ids where k = 'again') = (select v ->> 'id' from t_ids where k = 'first'))::text || ' '
          || (select v ->> 'repeated' from t_ids where k = 'third')));
select pg_temp.check('three sends: one invoice made', '1', (pg_temp.invoices() - (select v from t_count where k = 'invoices'))::text);

-- The same request with a change (the answer was lost, the user changed the form): an edit of that invoice.
insert into t_ids select 'changed', public.save_voucher_once('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 3000, pg_temp.invoice(3), false,
  '11111111-1111-4111-8111-111111111111');
select pg_temp.check('changed and sent again: saved as an edit of the same invoice', 'true true',
  (select (v ->> 'ok') || ' ' || ((v ->> 'id') = (select v ->> 'id' from t_ids where k = 'first'))::text from t_ids where k = 'changed'));
select pg_temp.check('still one invoice, with the change', '1 3',
  (pg_temp.invoices() - (select v from t_count where k = 'invoices'))::text || ' '
  || (select (public.voucher_input('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd'::uuid, 3000, (select (v ->> 'id')::integer from t_ids where k = 'first'))
       -> 'input' -> 'lines' -> 0 ->> 'quantity')));

-- Without a request id: as save_voucher (each send saves).
select public.save_voucher_once('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 3000, pg_temp.invoice(1), false, null);
select public.save_voucher_once('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 3000, pg_temp.invoice(1), false, null);
select pg_temp.check('no request id: each send saves', '3', (pg_temp.invoices() - (select v from t_count where k = 'invoices'))::text);

-- A save that did not save is not remembered: the same request may then save.
select pg_temp.check('a refused save', 'false',
  public.save_voucher_once('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 3000, pg_temp.invoice(1) || '{"lines": []}', false, '22222222-2222-4222-8222-222222222222') ->> 'ok');
select pg_temp.check('then the same request, put right, saves', 'true',
  public.save_voucher_once('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 3000, pg_temp.invoice(1), false, '22222222-2222-4222-8222-222222222222') ->> 'ok');

-- A POS bill sent twice: one bill.
insert into t_ids select 'pos1', public.save_pos_bill_once('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd',
  jsonb_build_object('bill', pg_temp.invoice(1) - 'partyId', 'payments', jsonb_build_array(jsonb_build_object('mode', 'cash', 'amount', 1280))),
  '33333333-3333-4333-8333-333333333333');
insert into t_ids select 'pos2', public.save_pos_bill_once('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd',
  jsonb_build_object('bill', pg_temp.invoice(1) - 'partyId', 'payments', jsonb_build_array(jsonb_build_object('mode', 'cash', 'amount', 2000))),
  '33333333-3333-4333-8333-333333333333');
select pg_temp.check('POS bill sent twice: the first bill both times, one bill made', 'true true 1',
  (select v ->> 'ok' from t_ids where k = 'pos1') || ' ' || ((select v ->> 'number' from t_ids where k = 'pos2') = (select v ->> 'number' from t_ids where k = 'pos1'))::text
  || ' ' || (pg_temp.bills() - (select v from t_count where k = 'bills'))::text);

-- Another company's request ids are its own.
do $d$ begin
  perform public.save_voucher_once('55cb0cb2-8cfb-4461-bb98-18b5568489ae', 3000, pg_temp.invoice(1), false, '11111111-1111-4111-8111-111111111111');
  perform pg_temp.check('another company is refused', 'refused', 'allowed');
exception when others then
  perform pg_temp.check('another company is refused', 'refused', 'refused');
end $d$;

reset role;

select n, step, case when expect = got then 'ok' else 'FAILED' end as result, expect, got from t_out
union all
select 9999, 'failures', (count(*) filter (where expect <> got))::text, '0', '' from t_out
order by 1;

rollback;
