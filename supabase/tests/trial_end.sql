-- Administrator › Companies: changing a company's trial end date, and the periods paid for ahead moving with it.
--
-- Runs on the linked database in one transaction and rolls everything back (nothing is kept):
--     npx -y supabase@2.119.0 db query --linked -f supabase/tests/trial_end.sql
-- Each row is a check with what it expects and what happened; the last row counts the failures (0 to pass).
-- The test company is the first customer company with an owner; the platform administrator changes its trial.

begin;

create temp table t_out (n serial, step text, expect text, got text);
grant all on t_out to authenticated;
grant all on sequence t_out_n_seq to authenticated;

create temp table t_ids as
select cu.company_id as company, cu.user_id as owner, (select u.id from auth.users u join app_private.platform_admins a on a.email = lower(u.email) limit 1) as admin
from public.company_users cu join public.companies c on c.id = cu.company_id
where cu.role = 'owner' and cu.is_active and not c.is_template
  and cu.user_id not in (select u.id from auth.users u join app_private.platform_admins a on a.email = lower(u.email))
order by c.created_at limit 1;
grant select on t_ids to authenticated;
create function pg_temp.company() returns uuid language sql as $f$ select company from t_ids $f$;
create function pg_temp.owner() returns uuid language sql as $f$ select owner from t_ids $f$;
create function pg_temp.admin() returns uuid language sql as $f$ select admin from t_ids $f$;
create function pg_temp.as_user(u uuid) returns void language sql as $f$
  select set_config('request.jwt.claims', json_build_object('sub', u, 'role', 'authenticated')::text, true);
$f$;
create function pg_temp.check(p_step text, p_expect text, p_got text) returns void language sql as $f$
  insert into t_out (step, expect, got) values (p_step, p_expect, coalesce(p_got, '(null)'));
$f$;
-- A moment as a day in India's time, dd/MM/yyyy; today in India plus n days.
create function pg_temp.d(t timestamptz) returns text language sql as $f$ select to_char(t at time zone 'Asia/Kolkata', 'DD/MM/YYYY') $f$;
create function pg_temp.today_plus(n integer) returns date language sql as $f$ select (now() at time zone 'Asia/Kolkata')::date + n $f$;

-- The trial ending in 10 days, and a month of Standard bought ahead from the trial's end.
create function pg_temp.reset() returns void language plpgsql as $f$
declare te timestamptz := now() + interval '10 days';
begin
  delete from app_private.payment_requests where company_id = pg_temp.company();
  update app_private.subscriptions set trial_ends_at = te, plan_type = 'trial', billing_cycle = 'monthly', status = 'active',
      current_period_start = null, current_period_end = null, monthly_transaction_limit = -1
  where company_id = pg_temp.company();
  insert into app_private.payment_requests (company_id, plan_name, billing_cycle, amount, utr_number, status, period_start, period_end)
  values (pg_temp.company(), 'standard', 'monthly', 250, 'TEST' || floor(random() * 1e9)::text, 'approved', te, app.plan_period_end(te, 'monthly'));
end
$f$;

create function pg_temp.paid() returns app_private.payment_requests language sql as $f$
  select * from app_private.payment_requests where company_id = pg_temp.company() and status = 'approved'
$f$;

create function pg_temp.trial_end() returns timestamptz language sql as $f$
  select trial_ends_at from app_private.subscriptions where company_id = pg_temp.company()
$f$;

-- Someone else may not (run as the company's owner).
create function pg_temp.refused(p_step text, p_sql text) returns void language plpgsql as $f$
begin
  execute p_sql;
  perform pg_temp.check(p_step, 'refused', 'allowed');
exception when others then
  perform pg_temp.check(p_step, 'refused', 'refused');
end
$f$;

grant execute on all functions in schema pg_temp to authenticated;

select pg_temp.as_user(pg_temp.owner());
set local role authenticated;
select pg_temp.refused('owner cannot change a trial', format('select public.admin_set_trial_end(%L, %L)', pg_temp.company(), pg_temp.today_plus(5)));
select pg_temp.refused('owner cannot list companies', 'select public.admin_companies()');
reset role;

select pg_temp.as_user(pg_temp.admin());

-- Extend: the trial runs to the end of the day; the paid month follows it.
select pg_temp.reset();
select pg_temp.check('extend: ok', 'true', (public.admin_set_trial_end(pg_temp.company(), pg_temp.today_plus(40)) ->> 'ok'));
select pg_temp.check('extend: trial last moment', to_char(pg_temp.today_plus(40), 'DD/MM/YYYY') || ' 23:59:59',
  to_char(pg_temp.trial_end() at time zone 'Asia/Kolkata', 'DD/MM/YYYY HH24:MI:SS'));
select pg_temp.check('extend: paid month starts at trial end', 'true', ((pg_temp.paid()).period_start = pg_temp.trial_end())::text);
select pg_temp.check('extend: paid month is a month', 'true',
  ((pg_temp.paid()).period_end = app.plan_period_end((pg_temp.paid()).period_start, 'monthly'))::text);
select pg_temp.check('extend: unlimited while on trial', 'active', (app.subscription_of(pg_temp.company())).status::text);

-- Shorten (still ahead): the paid month starts sooner, no gap.
select pg_temp.reset();
select pg_temp.check('shorten: moved', '1', (public.admin_set_trial_end(pg_temp.company(), pg_temp.today_plus(3)) ->> 'moved'));
select pg_temp.check('shorten: paid month starts', to_char(pg_temp.today_plus(3), 'DD/MM/YYYY'), pg_temp.d((pg_temp.paid()).period_start));

-- To a past day: the trial ends now; the paid month starts now; data entry goes on, on Standard.
select pg_temp.reset();
select public.admin_set_trial_end(pg_temp.company(), pg_temp.today_plus(-2));
select pg_temp.check('past: paid month started', 'true', ((pg_temp.paid()).period_start <= now())::text);
select pg_temp.check('past: can write', 'true', app.subscription_can_write(app.subscription_of(pg_temp.company()))::text);
select pg_temp.check('past: plan', 'standard', (app.subscription_of(pg_temp.company())).plan_type::text);

-- To a past day with nothing paid: read-only.
select pg_temp.reset();
delete from app_private.payment_requests where company_id = pg_temp.company();
select public.admin_set_trial_end(pg_temp.company(), pg_temp.today_plus(-2));
select pg_temp.check('past, unpaid: read-only', 'false', app.subscription_can_write(app.subscription_of(pg_temp.company()))::text);
select pg_temp.check('past, unpaid: status', 'trial_expired', (app.subscription_of(pg_temp.company())).status::text);

-- The same date again: nothing moves.
select pg_temp.reset();
select public.admin_set_trial_end(pg_temp.company(), pg_temp.today_plus(20));
select pg_temp.check('again: nothing moves', '0', (public.admin_set_trial_end(pg_temp.company(), pg_temp.today_plus(20)) ->> 'moved'));

-- The list: the company in it with the trial just set; no template.
select pg_temp.check('list has the company', to_char(pg_temp.today_plus(20), 'DD/MM/YYYY'),
  (select pg_temp.d((e ->> 'trialEndsAt')::timestamptz) from jsonb_array_elements(public.admin_companies()) e where e ->> 'id' = pg_temp.company()::text));
select pg_temp.check('list has no template', 'false',
  (exists (select 1 from jsonb_array_elements(public.admin_companies()) e
           join public.companies c on c.id = (e ->> 'id')::uuid where c.is_template))::text);

select n, step, expect, got, case when expect = got then 'ok' else 'FAIL' end as result from t_out
union all
select 999, 'failures', '0', (count(*) filter (where expect <> got))::text, '' from t_out
order by n;

rollback;
