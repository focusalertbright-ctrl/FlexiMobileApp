-- Checks of public.voucher_page (Invoice Search: the year's vouchers of a type, a page at a time).
--
-- Runs on the linked database in one transaction and rolls back:
--     npx -y supabase@2.119.0 db query --linked -f supabase/tests/voucher_pages.sql
-- Each row is a check with what it expects and what happened; the last row counts the failures (0 to pass).
-- The test company is CFG Solutions: 30 Sales Invoices are made first (rolled back), so there are pages to read.

begin;

create temp table t_out (n serial, step text, expect text, got text);
grant all on t_out to authenticated;
grant all on sequence t_out_n_seq to authenticated;

create function pg_temp.check(p_step text, p_expect text, p_got text) returns void language sql as $f$
  insert into t_out (step, expect, got) values (p_step, p_expect, coalesce(p_got, '(null)'));
$f$;

create function pg_temp.c() returns uuid language sql as $f$ select 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd'::uuid $f$;
create function pg_temp.year() returns integer language sql as $f$
  select (select ffyear from public.fl_companydetails where company_id = pg_temp.c() and fmasterid = 1)::integer
$f$;

-- Every invoice of the year read [size] at a time from cursor to cursor, as the app does: the ids in order.
create function pg_temp.paged(p_size integer, p_query text default '') returns text language plpgsql as $f$
declare key_ text; id_ integer; got integer; out_ text := ''; r record; pages integer := 0;
begin
  loop
    got := 0;
    for r in select * from public.voucher_page(pg_temp.c(), 3000, pg_temp.year(), p_query, key_, id_, p_size) loop
      out_ := out_ || r.id || ',';
      key_ := r.sort_key; id_ := r.id; got := got + 1;
    end loop;
    pages := pages + 1;
    exit when got < p_size or pages > 1000;
  end loop;
  return out_;
end $f$;

-- The list in one read, as the old list read it (the view, newest first): what the pages must add up to.
create function pg_temp.whole(p_query text default '') returns text language sql as $f$
  select coalesce(string_agg(v.hid::text || ',', '' order by v.fdate desc, v.sort_key desc, v.hid desc), '')
  from public.flview_voucherlist v
  where v.company_id = pg_temp.c() and v.vind = 3000 and v.ffinid = pg_temp.year()
    and (p_query = '' or v.vno ilike '%' || p_query || '%' or v.party ilike '%' || p_query || '%')
$f$;

create function pg_temp.invoice(p_day integer) returns jsonb language sql as $f$
  select jsonb_build_object('date', current_date - p_day, 'dueDate', current_date - p_day,
     'partyId', (select fwalkin from public.fl_possettings where company_id = pg_temp.c() and fmasterid = 1),
     'accountId', 27, 'placeOfSupplyId', 9, 'paymentTermsId', 0, 'updateStock', true, 'roundOff', 0, 'customerOrderNo', '', 'custom', '{}'::jsonb,
     'footer', '{}'::jsonb, 'currencyId', (select min(currid) from public.fl_currency where company_id = pg_temp.c() and currid <> 0),
     'lines', jsonb_build_array(jsonb_build_object('productId', 2, 'unitId', 22, 'quantity', 1, 'rate', 100, 'taxId', 2, 'description', '', 'entries', '{}'::jsonb)),
     'amount', 0, 'remainderOnAccount', true, 'adjustments', '[]'::jsonb, 'confirmNegativeStock', true);
$f$;

update public.profiles set company_id = pg_temp.c() where id = 'f18b8b97-1bc5-4263-9022-e919bc222624';
select set_config('request.jwt.claims', json_build_object('sub', 'f18b8b97-1bc5-4263-9022-e919bc222624', 'role', 'authenticated')::text, true);
set local role authenticated;
select public.pos_settings(pg_temp.c());
-- 30 invoices over 10 days (three a day: the same date, told apart by the number).
select public.save_voucher(pg_temp.c(), 3000, pg_temp.invoice(g % 10), false) from generate_series(1, 30) g;

select pg_temp.check('there are invoices to page through', 'true', (length(pg_temp.whole()) > 60)::text);
select pg_temp.check('7 a page: the whole list, newest first, none twice or missed', pg_temp.whole(), pg_temp.paged(7));
select pg_temp.check('1 a page', pg_temp.whole(), pg_temp.paged(1));
select pg_temp.check('searched by customer, 4 a page', pg_temp.whole('walk'), pg_temp.paged(4, 'walk'));
select pg_temp.check('a page is at most 200 rows', 'true',
  ((select count(*) from public.voucher_page(pg_temp.c(), 3000, pg_temp.year(), '', null, null, 1000000)) <= 200)::text);
select pg_temp.check('"%" is searched as itself', '0',
  (select count(*)::text from public.voucher_page(pg_temp.c(), 3000, pg_temp.year(), '%', null, null, 200)));
select pg_temp.check('only the type''s own vouchers (no POS bills or receipts)', '0',
  (select count(*)::text from public.voucher_page(pg_temp.c(), 3000, pg_temp.year(), '', null, null, 200) p
   join public.fl_header h on h.company_id = pg_temp.c() and h.hid = p.id where h.vind <> 3000));
select pg_temp.check('another year: none of this year''s', '0',
  (select count(*)::text from public.voucher_page(pg_temp.c(), 3000, -1, '', null, null, 200)));
select pg_temp.check('deleted vouchers are not listed', '0',
  (select count(*)::text from public.voucher_page(pg_temp.c(), 3000, pg_temp.year(), '', null, null, 200) p
   where not exists (select 1 from public.flview_voucherlist v where v.company_id = pg_temp.c() and v.hid = p.id)));
do $d$ begin
  perform public.voucher_page(pg_temp.c(), 3000, pg_temp.year(), '', 'garbage', 1, 40);
  perform pg_temp.check('a bad cursor is refused', 'refused', 'allowed');
exception when others then
  perform pg_temp.check('a bad cursor is refused', 'refused', 'refused');
end $d$;
do $d$ begin
  perform public.voucher_page('55cb0cb2-8cfb-4461-bb98-18b5568489ae', 3000, 1);
  perform pg_temp.check('another company is refused', 'refused', 'allowed');
exception when others then
  perform pg_temp.check('another company is refused', 'refused', 'refused');
end $d$;
-- Each page takes the same, however deep: the last page of the list against the first.
select pg_temp.check('a page is quick (under 300 ms), the deepest as the first', 'true',
  (with t as (select clock_timestamp() t0),
        r as (select count(*) from public.voucher_page(pg_temp.c(), 3000, pg_temp.year(), '', '0001-01-02|', 2147483647, 40))
   select (extract(milliseconds from clock_timestamp() - (select t0 from t)) < 300)::text from r));

-- A staff user whose role sees Purchase Bills only.
select public.save_role(pg_temp.c(), '{"id":0,"name":"Purchases only","rights":["Purchase Bill,view"]}');
reset role;
insert into auth.users (id, instance_id, aud, role, email, encrypted_password, email_confirmed_at, raw_app_meta_data, raw_user_meta_data, created_at, updated_at)
values ('00000000-0000-4000-8000-0000000fee01', '00000000-0000-0000-0000-000000000000', 'authenticated', 'authenticated', 's.pagetest@staff.flexi-billing.app', '',
        now(), '{"provider":"email"}', '{"full_name":"Test","staff":true}', now(), now());
select public.staff_attach(pg_temp.c(), '00000000-0000-4000-8000-0000000fee01', 'pagetest', 'Page Test',
  (select froleid from public.fl_role where company_id = pg_temp.c() and frolename = 'Purchases only'));
select set_config('request.jwt.claims', json_build_object('sub', '00000000-0000-4000-8000-0000000fee01', 'role', 'authenticated')::text, true);
set local role authenticated;
do $d$ begin
  perform public.voucher_page(pg_temp.c(), 3000, pg_temp.year());
  perform pg_temp.check('a role without the Sales Invoice right is refused', 'refused', 'allowed');
exception when others then
  perform pg_temp.check('a role without the Sales Invoice right is refused', 'refused', 'refused');
end $d$;
select pg_temp.check('the same role reads its Purchase Bills', 'true',
  (select count(*) >= 0 from public.voucher_page(pg_temp.c(), 1, pg_temp.year()))::text);
reset role;

select pg_temp.check('signed-in statements stop after 8 s, lock waits too', 'lock_timeout=8s statement_timeout=8s',
  (select string_agg(x, ' ' order by x) from pg_roles r, unnest(r.rolconfig) x
   where r.rolname = 'authenticator' and (x like 'statement_timeout%' or x like 'lock_timeout%')));

select n, step, case when expect = got then 'ok' else 'FAILED' end as result, expect, got from t_out
union all
select 9999, 'failures', (count(*) filter (where expect <> got))::text, '0', '' from t_out
order by 1;

rollback;
