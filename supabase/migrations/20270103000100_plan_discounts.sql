-- Plan discounts set by the platform administrator (Administrator › Payments › Discounts): a percentage off monthly
-- billing (0% to start) and one off yearly billing (10% to start, as 20261221000100_yearly_billing.sql had fixed). A
-- plan's price for a cycle is worked out from its monthly price and the cycle's discount, to the rupee:
--   monthly = monthly price less the monthly discount; yearly = 12 × the monthly price less the yearly discount.
-- The plan list the app shows and the amount a payment is recorded for (submit_payment) both come from app.plan_price,
-- so they always agree. A payment already sent keeps the amount it was sent for. subscription_plans.yearly_price is no
-- longer read.

insert into app_private.platform_settings (key, value) values ('monthly_discount_pct', '0'), ('yearly_discount_pct', '10')
on conflict (key) do nothing;

-- The discount (0 to 90 %) for a billing cycle.
create or replace function app.plan_discount(p_cycle text)
returns numeric
language sql
stable
security definer
set search_path = ''
as $$
    select least(greatest(coalesce((select case when s.value ~ '^\s*\d+(\.\d+)?\s*$' then btrim(s.value)::numeric end
                                    from app_private.platform_settings s
                                    where s.key = case when p_cycle = 'yearly' then 'yearly_discount_pct' else 'monthly_discount_pct' end), 0), 0), 90)
$$;

-- What a plan costs for a cycle, the cycle's discount taken off.
create or replace function app.plan_price(p app_private.subscription_plans, p_cycle text)
returns numeric
language sql
stable
security definer
set search_path = ''
as $$
    select round(p.monthly_price * case when p_cycle = 'yearly' then 12 else 1 end * (1 - app.plan_discount(p_cycle) / 100))
$$;

-- The plans with their prices (discounted), the monthly price before any discount, both discounts and their limits.
create or replace function app.subscription_plans_json()
returns jsonb
language sql
stable
security definer
set search_path = ''
as $$
    select coalesce(jsonb_agg(jsonb_build_object('plan', p.plan, 'title', p.title,
                                                 'price', app.plan_price(p, 'monthly'), 'yearlyPrice', app.plan_price(p, 'yearly'),
                                                 'listPrice', p.monthly_price,
                                                 'monthlyDiscount', app.plan_discount('monthly'), 'yearlyDiscount', app.plan_discount('yearly'),
                                                 'limit', p.monthly_transaction_limit)
                              order by p.sort), '[]')
    from app_private.subscription_plans p where p.plan <> 'trial'
$$;

-- Administrator › Payments › Discounts: the percentage off monthly and off yearly billing, 0 to 90.
create or replace function public.admin_set_plan_discounts(p_monthly numeric, p_yearly numeric)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    errors jsonb := '{}';
begin
    perform app.require_platform_admin();
    if p_monthly is null or p_monthly < 0 or p_monthly > 90 then
        errors := errors || jsonb_build_object('monthly', 'Enter 0 to 90.');
    end if;
    if p_yearly is null or p_yearly < 0 or p_yearly > 90 then
        errors := errors || jsonb_build_object('yearly', 'Enter 0 to 90.');
    end if;
    if errors <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errors);
    end if;
    insert into app_private.platform_settings (key, value)
    values ('monthly_discount_pct', round(p_monthly, 2)::text), ('yearly_discount_pct', round(p_yearly, 2)::text)
    on conflict (key) do update set value = excluded.value;
    return jsonb_build_object('ok', true);
end
$$;

revoke all on function app.plan_discount(text), app.plan_price(app_private.subscription_plans, text), app.subscription_plans_json(),
    public.admin_set_plan_discounts(numeric, numeric) from public, anon;
revoke all on function app.plan_discount(text), app.plan_price(app_private.subscription_plans, text), app.subscription_plans_json() from authenticated;
grant execute on function public.admin_set_plan_discounts(numeric, numeric) to authenticated;
