-- Subscription checks: the transaction limit of each plan, monthly and yearly, and the dates a payment buys.
--
-- Runs on the linked database in one transaction and rolls everything back (nothing is kept):
--     npx -y supabase@2.119.0 db query --linked -f supabase/tests/subscription_limits.sql
-- Each row is a check with what it expects and what happened; the last row counts the failures (0 to pass).
-- The test company is CFG Solutions (its owner makes the vouchers, the platform administrator approves payments).

begin;

create temp table t_out (n serial, step text, expect text, got text);
grant all on t_out to authenticated;
grant all on sequence t_out_n_seq to authenticated;

create function pg_temp.company() returns uuid language sql as $f$ select 'ac54b76b-fbb4-4f57-a5e5-b6ad79e558fd'::uuid $f$;
create function pg_temp.owner() returns uuid language sql as $f$ select 'f18b8b97-1bc5-4263-9022-e919bc222624'::uuid $f$;
create function pg_temp.admin() returns uuid language sql as $f$ select '1d624865-df36-4694-ba1d-4dc568c9db8d'::uuid $f$;

create function pg_temp.as_user(u uuid) returns void language sql as $f$
  select set_config('request.jwt.claims', json_build_object('sub', u, 'role', 'authenticated')::text, true);
$f$;

create function pg_temp.check(p_step text, p_expect text, p_got text) returns void language sql as $f$
  insert into t_out (step, expect, got) values (p_step, p_expect, coalesce(p_got, '(null)'));
$f$;

-- The subscription set up as given: the trial running (10 days left) or over, a plan paid for (approved; its period
-- started yesterday, or ended a year ago) or none, and the month's count.
create function pg_temp.state(p_plan text, p_cycle text, p_used integer, p_trial_over boolean, p_ended boolean default false)
returns void language plpgsql as $f$
declare st timestamptz;
begin
  delete from app_private.payment_requests where company_id = pg_temp.company();
  update app_private.subscriptions set trial_ends_at = case when p_trial_over then now() - interval '40 days' else now() + interval '10 days' end,
      plan_type = 'trial', billing_cycle = 'monthly', status = 'active', current_period_start = null, current_period_end = null,
      monthly_transaction_limit = -1, current_month_usage = p_used, usage_month = date_trunc('month', app.company_today(pg_temp.company()))::date
  where company_id = pg_temp.company();
  if p_plan is not null then
    st := case when p_ended then now() - interval '2 years' else now() - interval '1 day' end;
    insert into app_private.payment_requests (company_id, plan_name, billing_cycle, amount, utr_number, status, period_start, period_end)
    values (pg_temp.company(), p_plan::app_private.plan_type, p_cycle, 0, 'TEST' || floor(random() * 1e9)::text, 'approved', st,
            app.plan_period_end(st, p_cycle));
  end if;
end $f$;

-- One new voucher as the owner (a voucher header: what the limit counts): "saved", or the refusal's code; then the
-- month's count, the limit and the plan.
create function pg_temp.voucher() returns text language plpgsql as $f$
declare res text;
begin
  perform set_config('app.write_checked', '', true);
  perform pg_temp.as_user(pg_temp.owner());
  set local role authenticated;
  begin
    perform app.insert_row('fl_header', jsonb_build_object('company_id', pg_temp.company(),
        'hid', (select coalesce(max(h.hid), 0) + 1 from public.fl_header h where h.company_id = pg_temp.company()),
        'vind', 3000, 'vno', 'TQ-' || clock_timestamp()::text));
    res := 'saved';
  exception when others then
    res := sqlstate;
  end;
  reset role;
  return (select res || ' ' || s.current_month_usage || '/' || s.monthly_transaction_limit || ' ' || s.plan_type from app.subscription_of(pg_temp.company()) s);
end $f$;

update public.profiles set company_id = pg_temp.company() where id = pg_temp.owner();

-- ---------------------------------------------------------------- prices

select pg_temp.check('prices: monthly, yearly (10% off 12 months), monthly limit',
  'standard 250.00 2700.00 1000; professional 850.00 9180.00 3500; enterprise 1400.00 15120.00 6000; unlimited 3500.00 37800.00 -1',
  (select string_agg(plan || ' ' || monthly_price || ' ' || yearly_price || ' ' || monthly_transaction_limit, '; ' order by sort)
   from app_private.subscription_plans where plan <> 'trial'));

-- ---------------------------------------------------------------- the limit of each plan

select pg_temp.state(null, null, 5000, false);
select pg_temp.check('trial: no limit (5000 used)', 'saved 5001/-1 trial', pg_temp.voucher());
select pg_temp.state(null, null, 0, true);
select pg_temp.check('trial over, nothing paid: read-only', 'MNRO1 0/-1 trial', pg_temp.voucher());

select pg_temp.state('standard', 'monthly', 999, true);
select pg_temp.check('standard monthly: the 1000th', 'saved 1000/1000 standard', pg_temp.voucher());
select pg_temp.check('standard monthly: the 1001st refused', 'MNQ01 1000/1000 standard', pg_temp.voucher());
select pg_temp.state('standard', 'yearly', 999, true);
select pg_temp.check('standard yearly: the 1000th', 'saved 1000/1000 standard', pg_temp.voucher());
select pg_temp.check('standard yearly: the 1001st refused (a month''s limit)', 'MNQ01 1000/1000 standard', pg_temp.voucher());

select pg_temp.state('professional', 'monthly', 3499, true);
select pg_temp.check('professional monthly: the 3500th', 'saved 3500/3500 professional', pg_temp.voucher());
select pg_temp.check('professional monthly: the 3501st refused', 'MNQ01 3500/3500 professional', pg_temp.voucher());
select pg_temp.state('professional', 'yearly', 3499, true);
select pg_temp.check('professional yearly: the 3500th', 'saved 3500/3500 professional', pg_temp.voucher());
select pg_temp.check('professional yearly: the 3501st refused', 'MNQ01 3500/3500 professional', pg_temp.voucher());

select pg_temp.state('enterprise', 'monthly', 5999, true);
select pg_temp.check('enterprise monthly: the 6000th', 'saved 6000/6000 enterprise', pg_temp.voucher());
select pg_temp.check('enterprise monthly: the 6001st refused', 'MNQ01 6000/6000 enterprise', pg_temp.voucher());
select pg_temp.state('enterprise', 'yearly', 5999, true);
select pg_temp.check('enterprise yearly: the 6000th', 'saved 6000/6000 enterprise', pg_temp.voucher());
select pg_temp.check('enterprise yearly: the 6001st refused', 'MNQ01 6000/6000 enterprise', pg_temp.voucher());

select pg_temp.state('unlimited', 'monthly', 100000, true);
select pg_temp.check('unlimited monthly: no limit', 'saved 100001/-1 unlimited', pg_temp.voucher());
select pg_temp.state('unlimited', 'yearly', 100000, true);
select pg_temp.check('unlimited yearly: no limit', 'saved 100001/-1 unlimited', pg_temp.voucher());

select pg_temp.state('standard', 'yearly', 1000, true);
update app_private.subscriptions set usage_month = (date_trunc('month', app.company_today(pg_temp.company())) - interval '1 month')::date
where company_id = pg_temp.company();
select pg_temp.check('a new month: the count starts again', 'saved 1/1000 standard', pg_temp.voucher());

select pg_temp.state('professional', 'yearly', 0, true, true);
select pg_temp.check('yearly plan ended: read-only, "plan expired"', 'MNRO1 0/3500 professional', pg_temp.voucher());
select pg_temp.check('its message', 'Your plan has expired. You are currently in Read-Only mode. Please renew your plan to resume data entry.',
  (select app.read_only_message(s) from app.subscription_of(pg_temp.company()) s));

-- Standard ended an hour ago and Professional (bought ahead) started then: Professional's limit.
select pg_temp.state('standard', 'monthly', 1200, true);
update app_private.payment_requests set period_start = now() - interval '1 month 1 hour', period_end = now() - interval '1 hour'
where company_id = pg_temp.company();
insert into app_private.payment_requests (company_id, plan_name, billing_cycle, amount, utr_number, status, period_start, period_end)
values (pg_temp.company(), 'professional', 'yearly', 9180, 'TESTNEXT1', 'approved', now() - interval '1 hour', app.plan_period_end(now() - interval '1 hour', 'yearly'));
select pg_temp.check('the plan bought ahead takes over when the one before ends', 'saved 1201/3500 professional', pg_temp.voucher());

-- ---------------------------------------------------------------- the period's end (India's time)

select pg_temp.check('Jan 31 + a month', '2027-02-28 10:00:00', (app.plan_period_end('2027-01-31 10:00+05:30', 'monthly') at time zone 'Asia/Kolkata')::text);
select pg_temp.check('Feb 29 + a year', '2029-02-28 10:00:00', (app.plan_period_end('2028-02-29 10:00+05:30', 'yearly') at time zone 'Asia/Kolkata')::text);
select pg_temp.check('Mar 1 00:30 India (Feb 28 in UTC) + a month', '2027-04-01 00:30:00',
  (app.plan_period_end('2027-03-01 00:30+05:30', 'monthly') at time zone 'Asia/Kolkata')::text);
select pg_temp.check('Oct 24 + a year', '2027-10-24 15:00:00', (app.plan_period_end('2026-10-24 15:00+05:30', 'yearly') at time zone 'Asia/Kolkata')::text);
select pg_temp.check('Dec 31 + a month', '2027-01-31 23:00:00', (app.plan_period_end('2026-12-31 23:00+05:30', 'monthly') at time zone 'Asia/Kolkata')::text);

-- ---------------------------------------------------------------- paying and approving

-- In the trial (10 days left): a yearly Standard, then a monthly Professional.
select pg_temp.state(null, null, 0, false);
select pg_temp.as_user(pg_temp.owner());
set local role authenticated;
select pg_temp.check('send a yearly payment', 'true', public.submit_payment(pg_temp.company(), 'standard', 'TESTY12345', 'test', 'yearly') ->> 'ok');
select pg_temp.check('an unknown cycle is refused', 'Choose monthly or yearly billing.',
  public.submit_payment(pg_temp.company(), 'standard', 'TESTY99999', 'test', 'weekly') ->> 'message');
select pg_temp.check('waiting: yearly at the yearly price', 'standard yearly 2700.00',
  (select (p ->> 'plan') || ' ' || (p ->> 'cycle') || ' ' || (p ->> 'amount') from (select public.subscription_status(pg_temp.company()) -> 'pending' p) x));
reset role;
select set_config('t.id', (select id::text from app_private.payment_requests where utr_number = 'TESTY12345'), true);
select pg_temp.as_user(pg_temp.admin());
set local role authenticated;
select pg_temp.check('approve it', 'true', public.admin_review_payment(current_setting('t.id')::uuid, true) ->> 'ok');
reset role;
select pg_temp.check('bought in the trial: starts when the trial ends, a year on', 'true true 365',
  (select (r.period_start = s.trial_ends_at)::text || ' ' || (r.period_end = app.plan_period_end(s.trial_ends_at, 'yearly'))::text || ' '
          || extract(day from (r.period_end - r.period_start))::text
   from app_private.payment_requests r join app_private.subscriptions s using (company_id) where r.utr_number = 'TESTY12345'));
select pg_temp.as_user(pg_temp.owner());
set local role authenticated;
select pg_temp.check('still the trial (no limit), Standard yearly shown as next', 'trial -1 standard yearly true',
  (select (j ->> 'plan') || ' ' || (j ->> 'limit') || ' ' || (j -> 'next' ->> 'plan') || ' ' || (j -> 'next' ->> 'cycle') || ' '
          || ((j ->> 'paidUntil') = (j -> 'next' ->> 'end'))::text
   from (select public.subscription_status(pg_temp.company()) j) x));
select pg_temp.check('send a monthly payment (the cycle left out: an older app)', 'true',
  public.submit_payment(pg_temp.company(), 'professional', 'TESTM12345', 'test') ->> 'ok');
reset role;
select set_config('t.id', (select id::text from app_private.payment_requests where utr_number = 'TESTM12345'), true);
select pg_temp.as_user(pg_temp.admin());
set local role authenticated;
select public.admin_review_payment(current_setting('t.id')::uuid, true);
select pg_temp.check('the Payment Report names the cycle', 'Standard (Yearly) 2700.00; Professional (Monthly) 850.00',
  (select string_agg(plan || ' ' || amount, '; ' order by sent_at) from public.admin_payment_report(current_date - 1, current_date + 1) where utr like 'TEST%'));
reset role;
select pg_temp.check('the monthly one starts when the yearly one ends', 'true true 850.00 monthly',
  (select (m.period_start = y.period_end)::text || ' ' || (m.period_end = app.plan_period_end(y.period_end, 'monthly'))::text || ' ' || m.amount || ' ' || m.billing_cycle
   from app_private.payment_requests m, app_private.payment_requests y where m.utr_number = 'TESTM12345' and y.utr_number = 'TESTY12345'));

-- Trial over, nothing paid: approved, it starts now and its plan applies at once.
select pg_temp.state(null, null, 0, true);
insert into app_private.payment_requests (company_id, plan_name, billing_cycle, amount, utr_number, status)
values (pg_temp.company(), 'enterprise', 'monthly', 1400, 'TESTNOW123', 'pending');
select set_config('t.id', (select id::text from app_private.payment_requests where utr_number = 'TESTNOW123'), true);
select pg_temp.as_user(pg_temp.admin());
set local role authenticated;
select public.admin_review_payment(current_setting('t.id')::uuid, true);
reset role;
select pg_temp.check('approved after the trial: starts now, Enterprise at once', 'true enterprise 6000 active',
  (select (abs(extract(epoch from r.period_start - now())) < 5)::text || ' ' || s.plan_type || ' ' || s.monthly_transaction_limit || ' ' || s.status
   from app_private.payment_requests r join app.subscription_of(pg_temp.company()) s on s.company_id = r.company_id where r.utr_number = 'TESTNOW123'));
select pg_temp.check('and data can be entered again', 'saved 1/6000 enterprise', pg_temp.voucher());

-- ---------------------------------------------------------------- the result

select n, step, case when expect = got then 'ok' else 'FAILED' end as result, expect, got from t_out
union all
select 9999, 'failures', (count(*) filter (where expect <> got))::text, '0', '' from t_out
order by 1;

rollback;
