-- Checks of POS Settings › Allow previous dates / Allow editing saved bills (20270111000100_pos_back_date_and_edit.sql).
--
-- Runs on the linked database in one transaction and rolls back:
--     npx -y supabase@2.119.0 db query --linked -f supabase/tests/pos_back_date_edit.sql
-- Each row is a check with what it expects and what happened; the last row counts the failures (0 to pass).
-- The test company is CFG Solutions (its owner saves; product 2, GST 28%, the walk-in customer, Cash 16).

begin;

create temp table t_out (n serial, step text, expect text, got text);
grant all on t_out to authenticated;
grant all on sequence t_out_n_seq to authenticated;

create function pg_temp.check(p_step text, p_expect text, p_got text) returns void language sql as $f$
  insert into t_out (step, expect, got) values (p_step, p_expect, coalesce(p_got, '(null)'));
$f$;

-- The company's today (its time zone).
create function pg_temp.today() returns date language sql as $f$
  select (now() at time zone time_zone)::date from public.companies where id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd'
$f$;

-- A POS bill input: [qty] of product 2 at 1,000 (+28%: 1,280 each) on [day], paid [paid] in cash; [id] > 0 edits.
create function pg_temp.bill(p_qty numeric, p_day date, p_paid numeric, p_id integer default 0) returns jsonb language sql as $f$
  select jsonb_build_object('bill', jsonb_build_object('date', p_day, 'dueDate', p_day,
     'accountId', 27, 'placeOfSupplyId', 9, 'paymentTermsId', 0, 'updateStock', true, 'roundOff', 0, 'customerOrderNo', '', 'custom', '{}'::jsonb,
     'footer', '{}'::jsonb, 'currencyId', (select min(currid) from public.fl_currency where company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and currid <> 0),
     'lines', case when p_qty > 0 then jsonb_build_array(jsonb_build_object('productId', 2, 'unitId', 22, 'quantity', p_qty, 'rate', 1000, 'taxId', 2,
                                                                            'description', '', 'entries', '{}'::jsonb)) else '[]'::jsonb end,
     'amount', 0, 'remainderOnAccount', true, 'adjustments', '[]'::jsonb, 'confirmNegativeStock', true)
     || case when p_id > 0 then jsonb_build_object('id', p_id) else '{}'::jsonb end,
     'payments', jsonb_build_array(jsonb_build_object('mode', 'cash', 'amount', p_paid)));
$f$;

create function pg_temp.receipts() returns integer language sql as $f$
  -- Live receipts (a deleted voucher's rows are marked, not removed).
  select count(distinct h.hid)::integer from public.fl_header h
  join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid and d.fsuspendflg <> 2
  where h.company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and h.vind = 701
$f$;

create function pg_temp.paid(p_hid integer) returns text language sql as $f$
  select coalesce(sum(famount), 0)::numeric(14, 2)::text from public.fl_pospayment
  where company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and fhid = p_hid
$f$;

update public.fl_possettings set fbackdate = false, fedit = false where company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and fmasterid = 1;
update public.profiles set company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' where id = 'f18b8b97-1bc5-4263-9022-e919bc222624';
select set_config('request.jwt.claims', json_build_object('sub', 'f18b8b97-1bc5-4263-9022-e919bc222624', 'role', 'authenticated')::text, true);
set local role authenticated;
create temp table t_ids (k text primary key, v jsonb);
create temp table t_count (k text primary key, v integer);

select pg_temp.check('settings answer both switches, off', 'false false',
  (select (v ->> 'backDate') || ' ' || (v ->> 'allowEdit') from (select public.pos_settings('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd') v) x));

-- Previous dates off.
select pg_temp.check('off: yesterday is refused', 'Previous dates are off in POS Settings: the bill is dated today.',
  public.save_pos_bill('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', pg_temp.bill(1, pg_temp.today() - 1, 1280)) #>> '{errors,date}');
select pg_temp.check('never after today', 'A POS bill cannot be dated after today.',
  public.save_pos_bill('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', pg_temp.bill(1, pg_temp.today() + 1, 1280)) #>> '{errors,date}');
insert into t_ids select 'today', public.save_pos_bill('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', pg_temp.bill(1, pg_temp.today(), 1280));
select pg_temp.check('off: today saves', 'true', (select v ->> 'ok' from t_ids where k = 'today'));

-- Previous dates on.
reset role;
update public.fl_possettings set fbackdate = true where company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and fmasterid = 1;
set local role authenticated;
insert into t_ids select 'yesterday', public.save_pos_bill('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', pg_temp.bill(1, pg_temp.today() - 1, 1280));
select pg_temp.check('on: yesterday saves, dated yesterday', 'true ' || (pg_temp.today() - 1)::text,
  (select (v ->> 'ok') || ' ' || (select min(d.fdate)::text from public.fl_data d
                                   where d.company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and d.fhid = (v ->> 'id')::integer)
   from t_ids where k = 'yesterday'));
select pg_temp.check('on: still never after today', 'A POS bill cannot be dated after today.',
  public.save_pos_bill('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', pg_temp.bill(1, pg_temp.today() + 1, 1280)) #>> '{errors,date}');

-- Editing off.
select pg_temp.check('edit off: refused', 'Editing saved POS bills is off in POS Settings.',
  public.save_pos_bill('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd',
    pg_temp.bill(2, pg_temp.today(), 2560, (select (v ->> 'id')::integer from t_ids where k = 'today'))) ->> 'message');
select pg_temp.check('edit off: not opened to edit', 'false',
  public.pos_bill_for_edit('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', (select (v ->> 'id')::integer from t_ids where k = 'today')) ->> 'ok');

-- Editing on.
reset role;
update public.fl_possettings set fedit = true, fbackdate = false where company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and fmasterid = 1;
set local role authenticated;
select pg_temp.check('opened to edit: the bill, its cash payment', 'true 1 cash 1280.00',
  (select (v ->> 'ok') || ' ' || (v #>> '{input,lines,0,quantity}') || ' ' || (v #>> '{payments,0,mode}') || ' '
          || ((v #>> '{payments,0,amount}')::numeric(14, 2))::text
   from (select public.pos_bill_for_edit('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', (select (v ->> 'id')::integer from t_ids where k = 'today')) v) x));
insert into t_count values ('receipts', pg_temp.receipts());
insert into t_ids select 'edited', public.save_pos_bill('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd',
  pg_temp.bill(2, pg_temp.today(), 2560, (select (v ->> 'id')::integer from t_ids where k = 'today')));
select pg_temp.check('edited: saved over, the same bill and number', 'true true true true',
  (select (e.v ->> 'ok') || ' ' || (e.v ->> 'edited') || ' ' || ((e.v ->> 'id') = (t.v ->> 'id'))::text || ' ' || ((e.v ->> 'number') = (t.v ->> 'number'))::text
   from t_ids e, t_ids t where e.k = 'edited' and t.k = 'today'));
select pg_temp.check('edited: net and payments made again', '2560 2560.00 0',
  (select (v ->> 'net') || ' ' || pg_temp.paid((v ->> 'id')::integer) || ' ' || (pg_temp.receipts() - (select c.v from t_count c where c.k = 'receipts'))::text
   from t_ids where k = 'edited'));
select pg_temp.check('edited: the new quantity is stored', '2',
  public.voucher_input('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd'::uuid, 4101, (select (v ->> 'id')::integer from t_ids where k = 'today')) #>> '{input,lines,0,quantity}');

-- An edited bill keeps its own (earlier) date with Previous dates off; moving it to another earlier day is refused.
select pg_temp.check('edit keeps its own earlier date', 'true',
  public.save_pos_bill('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd',
    pg_temp.bill(1, pg_temp.today() - 1, 1280, (select (v ->> 'id')::integer from t_ids where k = 'yesterday'))) ->> 'ok');
select pg_temp.check('edit to another earlier day is refused', 'Previous dates are off in POS Settings: the bill is dated today.',
  public.save_pos_bill('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd',
    pg_temp.bill(1, pg_temp.today() - 2, 1280, (select (v ->> 'id')::integer from t_ids where k = 'yesterday'))) #>> '{errors,date}');

-- An edit the voucher refuses (no lines) changes nothing: the old payment and receipt stay.
insert into t_count values ('before refused', pg_temp.receipts());
select pg_temp.check('a refused edit answers the refusal', 'false',
  public.save_pos_bill('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd',
    pg_temp.bill(0, pg_temp.today(), 0, (select (v ->> 'id')::integer from t_ids where k = 'today'))) ->> 'ok');
select pg_temp.check('a refused edit keeps the bill''s payments and receipts', '2560.00 0',
  pg_temp.paid((select (v ->> 'id')::integer from t_ids where k = 'today')) || ' '
  || (pg_temp.receipts() - (select v from t_count where k = 'before refused'))::text);

-- An edit whose payments fall short is undone whole.
do $d$ begin
  perform public.save_pos_bill('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd',
    pg_temp.bill(3, pg_temp.today(), 100, (select (v ->> 'id')::integer from t_ids where k = 'today')));
  perform pg_temp.check('payments short of the edited bill: refused', 'refused', 'allowed');
exception when others then
  perform pg_temp.check('payments short of the edited bill: refused', 'refused', 'refused');
end $d$;
select pg_temp.check('...and the bill is as it was', '2 2560.00',
  (public.voucher_input('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd'::uuid, 4101, (select (v ->> 'id')::integer from t_ids where k = 'today')) #>> '{input,lines,0,quantity}')
  || ' ' || pg_temp.paid((select (v ->> 'id')::integer from t_ids where k = 'today')));

-- The logo: owners only within their own folder; the print switches.
select pg_temp.check('logo: another company''s path is refused', 'That is not a logo of this company.',
  public.save_company_logo('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', '{"path": "55cb0cb2-8cfb-4461-bb98-18b5568489ae/fl_companydetails/1/logo-1.png"}') ->> 'message');
select pg_temp.check('logo: a picture not uploaded is refused', 'The logo was not uploaded. Try again.',
  public.save_company_logo('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', '{"path": "ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd/fl_companydetails/1/logo-0.png"}') ->> 'message');
select pg_temp.check('logo: switches saved, path kept', 'true false true',
  (public.save_company_logo('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', '{"onPos": false}') ->> 'ok') || ' '
  || (select flogopos::text || ' ' || flogoprint::text from public.fl_companydetails where company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and fmasterid = 1));

reset role;

select n, step, case when expect = got then 'ok' else 'FAILED' end as result, expect, got from t_out
union all
select 9999, 'failures', (count(*) filter (where expect <> got))::text, '0', '' from t_out
order by 1;

rollback;
