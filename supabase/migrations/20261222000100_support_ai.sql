-- Support for customers (More › Help & support on the phone): e-mail to support, and an AI assistant (OpenRouter)
-- that answers questions on using the app: masters, transactions, reports and the company's own settings.
--
-- The platform administrator sets it up (Administrator › AI assistant): the OpenRouter API key (kept in Supabase
-- Vault, never sent back to any app), the model, how many questions a user may ask a day, whether it is on, and the
-- support e-mail. The support-ai Edge Function asks support_ai_context() with the customer's own token (their
-- company, the day's count) and support_ai_key() with the service key, then calls OpenRouter. The assistant is given
-- only the company's own settings (support_ai_context); nothing of the administrator's (payments, UPI, alerts, keys,
-- other companies) is ever given to it.

insert into app_private.platform_settings (key, value) values
    ('support_email', 'bhav2selva@gmail.com'),
    ('ai_enabled', 'false'),
    ('ai_model', 'openai/gpt-4o-mini'),
    ('ai_daily_limit', '30')
on conflict (key) do nothing;

-- Questions asked by a user on a day (India's date), for the daily limit.
create table app_private.ai_usage (
    user_id    uuid not null references auth.users (id) on delete cascade,
    day        date not null,
    company_id uuid references public.companies (id) on delete set null,
    questions  integer not null default 0,
    primary key (user_id, day)
);
alter table app_private.ai_usage enable row level security;
revoke all on app_private.ai_usage from public, anon, authenticated;

create or replace function app.openrouter_key()
returns text
language sql
stable
security definer
set search_path = ''
as $$
    select coalesce((select decrypted_secret from vault.decrypted_secrets where name = 'openrouter_api_key' limit 1), '')
$$;
revoke all on function app.openrouter_key() from public, anon, authenticated;

-- ---------------------------------------------------------------- the settings (platform administrator)

create or replace function public.admin_ai_settings()
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
begin
    perform app.require_platform_admin();
    return jsonb_build_object(
        'enabled', app.platform_setting('ai_enabled') = 'true',
        'model', app.platform_setting('ai_model'),
        'dailyLimit', coalesce(nullif(app.platform_setting('ai_daily_limit'), '')::integer, 30),
        'supportEmail', app.platform_setting('support_email'),
        'keySet', app.openrouter_key() <> '');
end
$$;

-- p_input: {enabled, model, dailyLimit, supportEmail, apiKey (blank: keep the one saved)}.
create or replace function public.admin_save_ai_settings(p_input jsonb)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    i      jsonb := coalesce(p_input, '{}');
    on_    boolean := coalesce((i ->> 'enabled')::boolean, false);
    model_ text := btrim(coalesce(i ->> 'model', ''));
    limit_ text := btrim(coalesce(i ->> 'dailyLimit', ''));
    email_ text := lower(btrim(coalesce(i ->> 'supportEmail', '')));
    key_   text := btrim(coalesce(i ->> 'apiKey', ''));
    errs   jsonb := '{}';
begin
    perform app.require_platform_admin();
    if email_ !~ '^[^@\s]+@[^@\s]+\.[^@\s]+$' then errs := errs || jsonb_build_object('supportEmail', 'Enter the e-mail customers write to.'); end if;
    if model_ !~ '^[A-Za-z0-9._-]+/[A-Za-z0-9._:-]+$' or length(model_) > 100 then
        errs := errs || jsonb_build_object('model', 'Enter an OpenRouter model, e.g. openai/gpt-4o-mini.');
    end if;
    if limit_ !~ '^[0-9]{1,4}$' or limit_::integer not between 1 and 1000 then
        errs := errs || jsonb_build_object('dailyLimit', 'Enter 1 to 1000.');
    end if;
    if key_ <> '' and (key_ !~ '^[A-Za-z0-9_-]{20,200}$') then
        errs := errs || jsonb_build_object('apiKey', 'Paste the key as OpenRouter shows it (sk-or-...).');
    end if;
    if on_ and key_ = '' and app.openrouter_key() = '' then
        errs := errs || jsonb_build_object('apiKey', 'Enter the OpenRouter API key to turn the assistant on.');
    end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;
    insert into app_private.platform_settings (key, value) values
        ('ai_enabled', case when on_ then 'true' else 'false' end), ('ai_model', model_), ('ai_daily_limit', limit_::integer::text),
        ('support_email', email_)
    on conflict (key) do update set value = excluded.value;
    if key_ <> '' then
        if exists (select 1 from vault.secrets where name = 'openrouter_api_key') then
            perform vault.update_secret((select id from vault.secrets where name = 'openrouter_api_key' limit 1), key_);
        else
            perform vault.create_secret(key_, 'openrouter_api_key', 'OpenRouter API key for the customers'' AI assistant');
        end if;
    end if;
    return jsonb_build_object('ok', true);
end
$$;

-- ---------------------------------------------------------------- for the customers

-- What the Support screen shows: the e-mail to write to and whether the assistant is on.
create or replace function public.support_info(p_company_id uuid)
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
begin
    perform app.require_company(p_company_id);
    return jsonb_build_object('email', app.platform_setting('support_email'), 'aiEnabled', app.platform_setting('ai_enabled') = 'true');
end
$$;

-- Called by the support-ai Edge Function with the customer's token, before each question: refused when the assistant
-- is off or the user has asked the day's number; else the question is counted and the company's own settings are
-- given for the assistant to explain (nothing of the platform administrator's).
create or replace function public.support_ai_context(p_company_id uuid)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c      uuid := app.require_company(p_company_id);
    today_ date := (now() at time zone 'Asia/Kolkata')::date;
    limit_ integer := coalesce(nullif(app.platform_setting('ai_daily_limit'), '')::integer, 30);
    asked  integer;
    s      app_private.subscriptions;
    d      record;
    inv    record;
    pos    record;
begin
    if app.platform_setting('ai_enabled') <> 'true' or app.openrouter_key() = '' then
        return jsonb_build_object('ok', false, 'message', 'The AI assistant is not available now. Please write to support by e-mail.');
    end if;
    insert into app_private.ai_usage as u (user_id, day, company_id, questions) values (auth.uid(), today_, c, 1)
    on conflict (user_id, day) do update set questions = u.questions + 1, company_id = excluded.company_id
    where u.questions < limit_
    returning questions into asked;
    if asked is null and not app.is_platform_admin() then
        return jsonb_build_object('ok', false, 'message',
            'You have asked ' || limit_ || ' questions today, the most for a day. Please ask again tomorrow, or write to support by e-mail.');
    end if;

    s := app.subscription_of(c);
    select coalesce(btrim(x.fname), '') as name, coalesce(btrim(x.fgstin), '') <> '' as gst into d
    from public.fl_companydetails x where x.company_id = c and x.fmasterid = 1;
    select x.fdecimal, x.fdisablestockcheck, x.fenablewarehousestock, x.fenableserialno, x.fenablebatch, x.fshowalterunit into inv
    from public.fl_inventorysettings x where x.company_id = c limit 1;
    select x.fincltax, x.flinediscount, x.fbilldiscount, x.fpaper, x.fpointsper, x.fpointvalue, x.fredeem,
           x.fcashacc <> 0 as cash, x.fupiacc <> 0 as upi, x.fcardacc <> 0 as card, x.fotheracc <> 0 as other, x.fcouponacc <> 0 as coupon
    into pos from public.fl_possettings x where x.company_id = c and x.fmasterid = 1;

    return jsonb_build_object('ok', true, 'supportEmail', app.platform_setting('support_email'), 'context', jsonb_strip_nulls(jsonb_build_object(
        'company', coalesce(d.name, (select name from public.companies where id = c)),
        'gstRegistered', coalesce(d.gst, false),
        'yourRole', app.current_company_role(),
        'plan', jsonb_build_object(
            'name', (select p.title from app_private.subscription_plans p where p.plan = s.plan_type),
            'billing', s.billing_cycle,
            'status', s.status,
            'trialEnds', case when s.plan_type = 'trial' then (s.trial_ends_at at time zone 'Asia/Kolkata')::date end,
            'paidUntil', (app.paid_until(c) at time zone 'Asia/Kolkata')::date,
            'transactionsThisMonth', s.current_month_usage,
            'monthlyLimit', case when now() < s.trial_ends_at or s.monthly_transaction_limit < 0 then 'unlimited' else s.monthly_transaction_limit::text end),
        'inventorySettings', case when inv is null then null else jsonb_build_object(
            'decimals', inv.fdecimal, 'negativeStockCheck', inv.fdisablestockcheck = 1, 'warehouseStock', inv.fenablewarehousestock = 1,
            'serialNumbers', inv.fenableserialno = 1, 'batches', inv.fenablebatch = 1, 'alternateUnit', inv.fshowalterunit = 1) end,
        'posSettings', case when pos is null then null else jsonb_build_object(
            'ratesIncludeTax', pos.fincltax, 'lineDiscount', pos.flinediscount, 'overallDiscount', pos.fbilldiscount, 'paper', pos.fpaper,
            'pointsPerRupees', pos.fpointsper, 'pointValue', pos.fpointvalue, 'redeemPoints', pos.fredeem,
            'paymentModes', array_remove(array[case when pos.cash then 'Cash' end, case when pos.upi then 'UPI' end, case when pos.card then 'Card' end,
                                               case when pos.other then 'Others' end, case when pos.coupon then 'Coupon' end, 'Credit'], null)) end)));
end
$$;

-- The key and model, for the support-ai Edge Function only (the service key).
create or replace function public.support_ai_key()
returns jsonb
language sql
stable
security definer
set search_path = ''
as $$
    select jsonb_build_object('key', app.openrouter_key(), 'model', app.platform_setting('ai_model'))
$$;

revoke all on function public.admin_ai_settings(), public.admin_save_ai_settings(jsonb), public.support_info(uuid), public.support_ai_context(uuid),
    public.support_ai_key() from public, anon, authenticated;
grant execute on function public.admin_ai_settings(), public.admin_save_ai_settings(jsonb), public.support_info(uuid), public.support_ai_context(uuid)
    to authenticated;
grant execute on function public.support_ai_key() to service_role;
