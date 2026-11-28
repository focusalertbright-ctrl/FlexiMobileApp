-- As 20270108000100_admin_companies.sql; and the periods paid for ahead (approved, not started yet) move with the
-- trial: they follow on, one after the other, from the new trial end (or now, or the end of the period running now),
-- each as long as it was bought for. Before, extending a trial used up a month paid ahead under the trial, and
-- shortening one left the company read-only until the paid month began.

create or replace function public.admin_set_trial_end(p_company_id uuid, p_date date)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    name_  text;
    tmpl   boolean;
    s      app_private.subscriptions;
    end_   timestamptz;
    prev   timestamptz;
    r      record;
    moved  integer := 0;
    first_ timestamptz;
begin
    perform app.require_platform_admin();
    if p_date is null then
        return jsonb_build_object('ok', false, 'message', 'Pick a date.');
    end if;
    select c.name, c.is_template into name_, tmpl from public.companies c where c.id = p_company_id;
    if name_ is null then
        return jsonb_build_object('ok', false, 'message', 'Company not found.');
    end if;
    if tmpl then
        return jsonb_build_object('ok', false, 'message', 'The template company has no trial.');
    end if;
    perform app.subscription_of(p_company_id);
    perform 1 from app_private.subscriptions where company_id = p_company_id for update;

    -- To the end of the day, India's time.
    end_ := ((p_date + 1)::timestamp at time zone 'Asia/Kolkata') - interval '1 second';
    update app_private.subscriptions set trial_ends_at = end_, updated_at = now() where company_id = p_company_id;

    -- The periods paid for ahead, from the new trial end (or now, or the end of the period already started).
    prev := greatest(now(), end_, coalesce((
        select max(x.period_end) from app_private.payment_requests x
        where x.company_id = p_company_id and x.status = 'approved' and x.period_start <= now()), '-infinity'));
    for r in
        select x.id, x.billing_cycle, x.period_start from app_private.payment_requests x
        where x.company_id = p_company_id and x.status = 'approved' and x.period_start > now()
        order by x.period_start
        for update
    loop
        if r.period_start is distinct from prev then
            moved := moved + 1;
        end if;
        first_ := coalesce(first_, prev);
        update app_private.payment_requests set period_start = prev, period_end = app.plan_period_end(prev, r.billing_cycle)
        where id = r.id
        returning period_end into prev;
    end loop;

    s := app.subscription_of(p_company_id);
    return jsonb_build_object('ok', true, 'name', name_, 'trialEndsAt', s.trial_ends_at, 'status', s.status,
                              'moved', moved, 'paidFrom', case when moved > 0 then first_ end);
end
$$;

revoke all on function public.admin_set_trial_end(uuid, date) from public, anon;
grant execute on function public.admin_set_trial_end(uuid, date) to authenticated;
