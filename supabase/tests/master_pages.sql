-- Checks of public.master_page (the Products and Accounts lists a page at a time).
--
-- Runs on the linked database in one transaction and rolls back:
--     npx -y supabase@2.119.0 db query --linked -f supabase/tests/master_pages.sql
-- Each row is a check with what it expects and what happened; the last row counts the failures (0 to pass).
-- The test company is CFG Solutions, read as its owner.

begin;

create temp table t_out (n serial, step text, expect text, got text);
grant all on t_out to authenticated;
grant all on sequence t_out_n_seq to authenticated;

create function pg_temp.check(p_step text, p_expect text, p_got text) returns void language sql as $f$
  insert into t_out (step, expect, got) values (p_step, p_expect, coalesce(p_got, '(null)'));
$f$;

-- Every row of a list, read p_size at a time from cursor to cursor, as the app does: the ids in order.
create function pg_temp.paged(p_kind text, p_size integer, p_query text default '') returns text language plpgsql as $f$
declare
  key_ text; id_ integer; got integer; out_ text := ''; r record; pages integer := 0;
begin
  loop
    got := 0;
    for r in select * from public.master_page('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', p_kind, p_query, key_, id_, p_size) loop
      out_ := out_ || r.id || ',';
      key_ := r.sort_key;
      id_ := r.id;
      got := got + 1;
    end loop;
    pages := pages + 1;
    exit when got < p_size or pages > 1000;
  end loop;
  return out_;
end $f$;

-- The same list in one read: what the pages must add up to.
create function pg_temp.whole(p_kind text, p_query text default '') returns text language sql as $f$
  select coalesce(string_agg(id::text || ',', '' order by sort_key, id), '')
  from public.master_page('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', p_kind, p_query, null, null, 200)
$f$;

update public.profiles set company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' where id = 'f18b8b97-1bc5-4263-9022-e919bc222624';
select set_config('request.jwt.claims', json_build_object('sub', 'f18b8b97-1bc5-4263-9022-e919bc222624', 'role', 'authenticated')::text, true);
set local role authenticated;

select pg_temp.check('accounts, 7 a page: the whole list, in order, none twice or missed', pg_temp.whole('account'), pg_temp.paged('account', 7));
select pg_temp.check('accounts, 1 a page', pg_temp.whole('account'), pg_temp.paged('account', 1));
select pg_temp.check('products, 3 a page', pg_temp.whole('product'), pg_temp.paged('product', 3));
select pg_temp.check('accounts searched ("a"), 4 a page', pg_temp.whole('account', 'a'), pg_temp.paged('account', 4, 'a'));
select pg_temp.check('there are accounts to page through', 'true', (length(pg_temp.whole('account')) > 20)::text);
select pg_temp.check('a page is at most 200 rows', 'true',
  ((select count(*) from public.master_page('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 'account', '', null, null, 100000)) <= 200)::text);
select pg_temp.check('"%" is searched as itself, not as "anything"', '0',
  (select count(*)::text from public.master_page('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 'account', '%', null, null, 200) where name not like '%\%%'));
select pg_temp.check('the cursor is the last row: the next page starts after it', 'true',
  (with p1 as (select * from public.master_page('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 'account', '', null, null, 5)),
        last_ as (select * from p1 order by sort_key desc, id desc limit 1),
        p2 as (select * from public.master_page('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 'account', '', (select sort_key from last_), (select id from last_), 5))
   select (not exists (select 1 from p2 join p1 using (id)) and not exists (select 1 from p2, last_ where (p2.sort_key, p2.id) <= (last_.sort_key, last_.id)))::text));
select pg_temp.check('only these account types; these ids left out', '0',
  (select count(*)::text from public.master_page('ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd', 'account', '', null, null, 200, array[7], array[16]) p
   join public.fl_customermaster m on m.company_id = 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd' and m.fmasterid = p.id
   where m.faccountype <> 7 or p.id = 16));
do $d$ begin
  perform public.master_page('55cb0cb2-8cfb-4461-bb98-18b5568489ae', 'account');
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
