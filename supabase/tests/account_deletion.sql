-- Account deletion (delete-account Edge Function's database part), on the linked database in one transaction that is
-- rolled back (nothing is kept):
--     npx -y supabase@2.119.0 db query --linked -f supabase/tests/account_deletion.sql
-- Each row is a check with what it expects and what happened; the last row counts the failures (0 to pass).
-- Uses the first customer company with an owner; deleting the auth user the way auth.admin.deleteUser does.

begin;

create temp table t_out (n serial, step text, expect text, got text);
grant all on t_out to authenticated;
grant all on sequence t_out_n_seq to authenticated;

create temp table t_ids as
select cu.company_id as company, cu.user_id as owner,
       (select u.id from auth.users u join app_private.platform_admins a on a.email = lower(u.email) limit 1) as admin,
       (select s.auth_user_id from app_private.staff_logins s limit 1) as staff
from public.company_users cu join public.companies c on c.id = cu.company_id
where cu.role = 'owner' and cu.is_active and not c.is_template
  and cu.user_id not in (select u.id from auth.users u join app_private.platform_admins a on a.email = lower(u.email))
order by c.created_at limit 1;
grant select on t_ids to authenticated;

create function pg_temp.check(p_step text, p_expect text, p_got text) returns void language sql as $f$
  insert into t_out (step, expect, got) values (p_step, p_expect, coalesce(p_got, '(null)'));
$f$;
create function pg_temp.as_user(u uuid) returns void language sql as $f$
  select set_config('request.jwt.claims', json_build_object('sub', u, 'role', 'authenticated')::text, true);
$f$;
grant execute on all functions in schema pg_temp to authenticated;

-- A plan payment to archive.
insert into app_private.payment_requests (company_id, plan_name, billing_cycle, amount, utr_number, status)
select company, 'standard', 'monthly', 250, 'TESTDEL' || floor(random() * 1e9)::text, 'rejected' from t_ids;

-- The app's view, as the owner.
select pg_temp.as_user((select owner from t_ids));
set local role authenticated;
select pg_temp.check('owner may delete', 'true', public.account_deletion_info() ->> 'canDelete');
select pg_temp.check('owner deletes the company', 'true', public.account_deletion_info() ->> 'deletesCompany');
-- The service-key function is not for the app.
do $$ begin
  perform public.delete_account_data((select owner from t_ids));
  perform pg_temp.check('app cannot call delete_account_data', 'refused', 'allowed');
exception when insufficient_privilege then
  perform pg_temp.check('app cannot call delete_account_data', 'refused', 'refused');
end $$;
reset role;

-- Refusals.
select pg_temp.check('admin refused', 'false', app.account_deletion_plan((select admin from t_ids)) ->> 'canDelete');
select pg_temp.check('admin: nothing deleted', 'false', public.delete_account_data((select admin from t_ids)) ->> 'ok');
select pg_temp.check('staff refused', 'false',
  case when (select staff from t_ids) is null then 'false' else app.account_deletion_plan((select staff from t_ids)) ->> 'canDelete' end);

-- The owner: company gone, payments archived, then the sign-in deletes cleanly.
select pg_temp.check('owner: ok', 'true', public.delete_account_data((select owner from t_ids)) ->> 'ok');
select pg_temp.check('company gone', 'false', (exists (select 1 from public.companies where id = (select company from t_ids)))::text);
select pg_temp.check('payments archived', 'true',
  (exists (select 1 from app_private.deleted_company_payments where company_id = (select company from t_ids) and utr_number like 'TESTDEL%'))::text);
select pg_temp.check('subscription gone', 'false', (exists (select 1 from app_private.subscriptions where company_id = (select company from t_ids)))::text);
delete from auth.users where id = (select owner from t_ids);
select pg_temp.check('sign-in deleted', 'false', (exists (select 1 from auth.users where id = (select owner from t_ids)))::text);
select pg_temp.check('membership gone', 'false', (exists (select 1 from public.company_users where user_id = (select owner from t_ids)))::text);

select n, step, expect, got, case when expect = got then 'ok' else 'FAIL' end as result from t_out
union all
select 999, 'failures', '0', (count(*) filter (where expect <> got))::text, '' from t_out
order by n;

rollback;
