-- E-mail alerts for the platform administrator: a mail when a company signs up and when a company sends a plan
-- payment, with its details (Administrator › E-mail alerts on the phone).
--
-- Every sign-up and payment already writes a notice (public.admin_notifications). After that insert, pg_net calls
-- the admin-mail Edge Function, which asks admin_mail_job() for the settings and the details and sends through the
-- SMTP account set (Gmail: smtp.gmail.com, port 465, an app password). The password is kept in Supabase Vault and
-- never returned to the app. A mail that fails never stops a sign-up or a payment.

create extension if not exists pg_net;

insert into app_private.platform_settings (key, value) values
    ('mail_to', 'bhav2selva@gmail.com'),
    ('mail_from', ''),
    ('smtp_host', 'smtp.gmail.com'),
    ('smtp_port', '465'),
    ('mail_on_signup', 'true'),
    ('mail_on_payment', 'true'),
    ('mail_hook_secret', replace(gen_random_uuid()::text || gen_random_uuid()::text, '-', '')),
    ('mail_function_url', 'https://kflhjpyzrhhxifxnhgtx.supabase.co/functions/v1/admin-mail')
on conflict (key) do nothing;

create or replace function app.platform_setting(p_key text)
returns text
language sql
stable
security definer
set search_path = ''
as $$
    select coalesce((select value from app_private.platform_settings where key = p_key), '')
$$;
revoke all on function app.platform_setting(text) from public, anon, authenticated;

create or replace function app.mail_password()
returns text
language sql
stable
security definer
set search_path = ''
as $$
    select coalesce((select decrypted_secret from vault.decrypted_secrets where name = 'admin_mail_password' limit 1), '')
$$;
revoke all on function app.mail_password() from public, anon, authenticated;

-- ---------------------------------------------------------------- the settings (platform administrator)

create or replace function public.admin_mail_settings()
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
begin
    perform app.require_platform_admin();
    return jsonb_build_object(
        'to', app.platform_setting('mail_to'),
        'from', app.platform_setting('mail_from'),
        'host', app.platform_setting('smtp_host'),
        'port', app.platform_setting('smtp_port'),
        'onSignup', app.platform_setting('mail_on_signup') = 'true',
        'onPayment', app.platform_setting('mail_on_payment') = 'true',
        'passwordSet', app.mail_password() <> '');
end
$$;

-- p_input: {to, from, host, port, onSignup, onPayment, password (blank: keep the one saved)}.
create or replace function public.admin_save_mail_settings(p_input jsonb)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    i     jsonb := coalesce(p_input, '{}');
    to_   text := lower(btrim(coalesce(i ->> 'to', '')));
    from_ text := lower(btrim(coalesce(i ->> 'from', '')));
    host_ text := lower(btrim(coalesce(i ->> 'host', '')));
    port_ text := btrim(coalesce(i ->> 'port', ''));
    pass_ text := regexp_replace(coalesce(i ->> 'password', ''), '\s', '', 'g');
    errs  jsonb := '{}';
    email text := '^[^@\s]+@[^@\s]+\.[^@\s]+$';
begin
    perform app.require_platform_admin();
    if to_ !~ email then errs := errs || jsonb_build_object('to', 'Enter the e-mail the alerts go to.'); end if;
    if from_ !~ email then errs := errs || jsonb_build_object('from', 'Enter the Gmail address that sends them.'); end if;
    if host_ !~ '^[a-z0-9.-]+\.[a-z]{2,}$' then errs := errs || jsonb_build_object('host', 'Enter the mail server, e.g. smtp.gmail.com.'); end if;
    if port_ !~ '^[0-9]{2,5}$' then errs := errs || jsonb_build_object('port', 'Enter the port, e.g. 465.'); end if;
    if pass_ = '' and app.mail_password() = '' then errs := errs || jsonb_build_object('password', 'Enter the app password.'); end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;
    insert into app_private.platform_settings (key, value) values
        ('mail_to', to_), ('mail_from', from_), ('smtp_host', host_), ('smtp_port', port_),
        ('mail_on_signup', case when coalesce((i ->> 'onSignup')::boolean, true) then 'true' else 'false' end),
        ('mail_on_payment', case when coalesce((i ->> 'onPayment')::boolean, true) then 'true' else 'false' end)
    on conflict (key) do update set value = excluded.value;
    if pass_ <> '' then
        if exists (select 1 from vault.secrets where name = 'admin_mail_password') then
            perform vault.update_secret((select id from vault.secrets where name = 'admin_mail_password' limit 1), pass_);
        else
            perform vault.create_secret(pass_, 'admin_mail_password', 'SMTP password for the platform administrator''s e-mail alerts');
        end if;
    end if;
    return jsonb_build_object('ok', true);
end
$$;

-- ---------------------------------------------------------------- the mail (the admin-mail Edge Function)

-- What to send for a notice (p_notification), or a test mail (null): the SMTP settings and the details. The caller
-- must give the hook secret (the trigger's call) or ask for a test (the function checked the platform administrator).
-- {send: false} when switched off or not set up.
create or replace function public.admin_mail_job(p_notification bigint, p_secret text, p_test boolean default false)
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    n    public.admin_notifications;
    pay  record;
    comp record;
    base jsonb;
begin
    if not p_test and (p_secret is null or p_secret <> app.platform_setting('mail_hook_secret')) then
        return jsonb_build_object('send', false, 'why', 'bad secret');
    end if;
    base := jsonb_build_object(
        'to', app.platform_setting('mail_to'), 'from', app.platform_setting('mail_from'),
        'host', app.platform_setting('smtp_host'), 'port', app.platform_setting('smtp_port'), 'password', app.mail_password());
    if base ->> 'from' = '' or base ->> 'password' = '' or base ->> 'to' = '' then
        return jsonb_build_object('send', false, 'why', 'not set up');
    end if;
    if p_test then
        return base || jsonb_build_object('send', true, 'kind', 'test');
    end if;
    select * into n from public.admin_notifications where id = p_notification;
    if n.id is null then
        return jsonb_build_object('send', false, 'why', 'no notice');
    end if;
    if (n.kind = 'company_signup' and app.platform_setting('mail_on_signup') <> 'true')
       or (n.kind = 'payment_request' and app.platform_setting('mail_on_payment') <> 'true') then
        return jsonb_build_object('send', false, 'why', 'switched off');
    end if;
    select c.name, c.created_at, coalesce(d.fmobile, '') as mobile, coalesce(d.femail, '') as email, coalesce(d.fgstin, '') as gstin,
           coalesce(d.fcompanyaddress, '') as address,
           coalesce((select u.email from public.company_users cu join auth.users u on u.id = cu.user_id
                     where cu.company_id = c.id and cu.role = 'owner' order by cu.created_at limit 1), n.owner_email) as owner
    into comp
    from public.companies c left join public.fl_companydetails d on d.company_id = c.id and d.fmasterid = 1
    where c.id = n.company_id;
    base := base || jsonb_build_object('send', true, 'kind', n.kind, 'at', n.created_at,
        'company', jsonb_build_object('name', coalesce(comp.name, n.company_name), 'owner', coalesce(comp.owner, n.owner_email),
                                      'mobile', comp.mobile, 'email', comp.email, 'gstin', comp.gstin, 'address', comp.address));
    if n.kind = 'payment_request' then
        select r.payment_no, r.created_at, p.title as plan, r.amount, r.utr_number, r.payee_name, r.payee_upi, r.product, r.app_version,
               coalesce(nullif(btrim(pr.full_name), ''), '') as payer, coalesce(u.email, '') as payer_email
        into pay
        from app_private.payment_requests r
        join app_private.subscription_plans p on p.plan = r.plan_name
        left join auth.users u on u.id = r.submitted_by
        left join public.profiles pr on pr.id = r.submitted_by
        where r.company_id = n.company_id
        order by r.created_at desc limit 1;
        base := base || jsonb_build_object('payment', jsonb_build_object(
            'no', pay.payment_no, 'at', pay.created_at, 'plan', pay.plan, 'amount', pay.amount, 'utr', pay.utr_number, 'payer', pay.payer,
            'payerEmail', pay.payer_email, 'payeeName', pay.payee_name, 'payeeUpi', pay.payee_upi, 'product', pay.product, 'appVersion', pay.app_version));
    end if;
    return base;
end
$$;

-- After a notice: ask the Edge Function to mail it (pg_net sends once the transaction commits). Never fails the insert.
create or replace function app.mail_admin_notice()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
begin
    begin
        if app.platform_setting('mail_from') <> '' and app.platform_setting('mail_function_url') <> '' then
            perform net.http_post(
                url := app.platform_setting('mail_function_url'),
                headers := jsonb_build_object('Content-Type', 'application/json', 'x-mail-secret', app.platform_setting('mail_hook_secret')),
                body := jsonb_build_object('notification', new.id));
        end if;
    exception when others then
        raise warning 'Admin mail for notice % not queued: %', new.id, sqlerrm;
    end;
    return new;
end
$$;

drop trigger if exists admin_notifications_mail on public.admin_notifications;
create trigger admin_notifications_mail after insert on public.admin_notifications for each row execute function app.mail_admin_notice();

revoke all on function public.admin_mail_settings(), public.admin_save_mail_settings(jsonb), public.admin_mail_job(bigint, text, boolean),
    app.mail_admin_notice() from public, anon, authenticated;
grant execute on function public.admin_mail_settings(), public.admin_save_mail_settings(jsonb) to authenticated;
grant execute on function public.admin_mail_job(bigint, text, boolean) to service_role;
