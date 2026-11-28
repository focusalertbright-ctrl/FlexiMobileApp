-- Audit Report: the trail so far cleared for every company (asked 2026-11-12), and nothing logged for what the
-- bhav2selva@gmail.com sign-in does (the platform administrator's own testing and support work), in any company.
-- Everyone else is logged as before (20270113000100_audit_log_pos_suspend.sql).

delete from app_private.audit_log;

-- Is the signed-in user one whose actions are not audited?
create or replace function app.audit_off()
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
    select exists (select 1 from auth.users u where u.id = auth.uid() and lower(u.email) = 'bhav2selva@gmail.com')
$$;
revoke all on function app.audit_off() from public, anon, authenticated;

-- As 20270113000100_audit_log_pos_suspend.sql, not for app.audit_off().
create or replace function app.audit_write(p_company uuid, p_area text, p_action text, p_item text, p_record text, p_key text, p_detail text)
returns void
language plpgsql
security definer
set search_path = ''
as $$
declare
    n     integer;
    last_ bigint;
begin
    if p_company is null or auth.uid() is null or app.audit_off() then
        return;
    end if;
    -- One row per record and save: an add then its update stays "Added"; a delete in the same save wins.
    if p_key <> '' and exists (select 1 from app_private.audit_log where company_id = p_company and txid = txid_current() and record_key = p_key) then
        if p_action = 'Deleted' then
            update app_private.audit_log set action = 'Deleted' where company_id = p_company and txid = txid_current() and record_key = p_key;
        end if;
        return;
    end if;
    select count(*), max(id) into n, last_ from app_private.audit_log
    where company_id = p_company and txid = txid_current() and item = p_item and action = p_action;
    if n >= 5 then
        update app_private.audit_log set more = more + 1 where id = last_;
        return;
    end if;
    insert into app_private.audit_log (company_id, user_label, area, action, item, record, record_key, detail)
    values (p_company, app.audit_user_label(p_company), p_area, p_action, p_item, left(coalesce(p_record, ''), 200), coalesce(p_key, ''),
            left(coalesce(p_detail, ''), 500));
end
$$;
revoke all on function app.audit_write(uuid, text, text, text, text, text, text) from public, anon, authenticated;

-- As 20270113000100_audit_log_pos_suspend.sql, not for app.audit_off().
create or replace function public.log_report_view(p_company_id uuid, p_report text, p_detail text default '')
returns void
language plpgsql
security definer
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if app.audit_off() then
        return;
    end if;
    if exists (select 1 from app_private.audit_log where company_id = c and area = 'Reports' and user_id = auth.uid()
               and item = left(coalesce(p_report, ''), 120) and detail = left(coalesce(p_detail, ''), 500) and at > now() - interval '2 minutes') then
        return;
    end if;
    insert into app_private.audit_log (company_id, user_label, area, action, item, detail)
    values (c, app.audit_user_label(c), 'Reports', 'Viewed', left(coalesce(p_report, ''), 120), left(coalesce(p_detail, ''), 500));
end
$$;
revoke all on function public.log_report_view(uuid, text, text) from public, anon;
grant execute on function public.log_report_view(uuid, text, text) to authenticated;
