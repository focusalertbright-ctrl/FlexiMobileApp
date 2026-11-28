-- Platform administrator tools (app_private.platform_admins, i.e. bhav2selva@gmail.com), for any company but the template:
--
--   admin_delete_transactions(company): every transaction table of the company emptied (app.tenant_tables kind
--     'transaction': vouchers, lines, screen data and footers, bills, stock, custom headers, extra bodies, posting rows,
--     the deleted-voucher archives, e-invoice / e-way bill rows, login history); masters and settings stay. Voucher
--     numbers start again from each series' start (next_voucher_number reads the highest number there is).
--   admin_delete_all_data(company): the transactions as above, and every master the company added; the default masters
--     (those the template company has, by primary key) stay, as do the company's details, financial years, users, roles
--     and dashboards, and every setting. A master a kept row still refers to stays too.
--   admin_delete_company(company): the company and everything in it (every table cascades from public.companies); its
--     members keep their sign-in and can register a company again.
--
-- And a notice for the platform administrators whenever a company signs up (a new non-template company): read by the
-- app's bell. Company creation itself is unchanged: the notice is written by an AFTER INSERT trigger that never fails it.

create table if not exists public.admin_notifications (
    id            bigint generated always as identity primary key,
    kind          text not null default 'company_signup',
    company_id    uuid references public.companies (id) on delete set null,
    company_name  text not null default '',
    owner_email   text not null default '',
    created_at    timestamptz not null default now(),
    read_at       timestamptz
);
alter table public.admin_notifications enable row level security;
revoke all on public.admin_notifications from anon, authenticated;
grant select, update (read_at) on public.admin_notifications to authenticated;
create policy admin_notifications_select on public.admin_notifications for select to authenticated using ((select app.is_platform_admin()));
create policy admin_notifications_update on public.admin_notifications for update to authenticated
    using ((select app.is_platform_admin())) with check ((select app.is_platform_admin()));

create or replace function app.notify_company_signup()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
begin
    if not new.is_template then
        begin
            insert into public.admin_notifications (kind, company_id, company_name, owner_email)
            values ('company_signup', new.id, coalesce(new.name, ''),
                    coalesce((select u.email from auth.users u where u.id = new.created_by), ''));
        exception when others then
            null;   -- a notice must never stop a sign-up
        end;
    end if;
    return new;
end
$$;

drop trigger if exists companies_notify_signup on public.companies;
create trigger companies_notify_signup after insert on public.companies for each row execute function app.notify_company_signup();

-- The owner's e-mail, when the company row did not name its creator: from the owner's membership as it is added.
create or replace function app.notify_company_owner()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
begin
    begin
        update public.admin_notifications n set owner_email = coalesce((select u.email from auth.users u where u.id = new.user_id), '')
        where n.company_id = new.company_id and n.owner_email = '' and new.role = 'owner';
    exception when others then
        null;
    end;
    return new;
end
$$;

drop trigger if exists company_users_notify_owner on public.company_users;
create trigger company_users_notify_owner after insert on public.company_users for each row execute function app.notify_company_owner();

create or replace function app.require_admin_target(p_company uuid)
returns text
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    name_ text;
    tmpl  boolean;
begin
    if not app.is_platform_admin() then
        raise exception 'Only the platform administrator can do this.' using errcode = '42501';
    end if;
    select c.name, c.is_template into name_, tmpl from public.companies c where c.id = p_company;
    if name_ is null then
        raise exception 'Company not found.' using errcode = '22023';
    end if;
    if tmpl then
        raise exception 'The template company cannot be changed here.' using errcode = '42501';
    end if;
    return name_;
end
$$;

-- Every transaction table of the company emptied.
create or replace function app.delete_company_transactions(p_company uuid)
returns integer
language plpgsql
security definer
set search_path = ''
as $$
declare
    t     record;
    n     integer;
    total integer := 0;
begin
    for t in select table_name from app.tenant_tables where kind = 'transaction' and to_regclass('public.' || table_name) is not null loop
        execute format('delete from public.%I where company_id = $1', t.table_name) using p_company;
        get diagnostics n = row_count;
        total := total + n;
    end loop;
    return total;
end
$$;

create or replace function public.admin_delete_transactions(p_company_id uuid, p_confirm text)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    name_ text := app.require_admin_target(p_company_id);
    n     integer;
begin
    if btrim(coalesce(p_confirm, '')) is distinct from btrim(name_) then
        return jsonb_build_object('ok', false, 'message', 'Type the company''s name to confirm.');
    end if;
    n := app.delete_company_transactions(p_company_id);
    set constraints all immediate;
    return jsonb_build_object('ok', true, 'rows', n);
end
$$;

create or replace function public.admin_delete_all_data(p_company_id uuid, p_confirm text)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    name_    text := app.require_admin_target(p_company_id);
    tmpl     uuid := (select id from public.companies where is_template order by created_at limit 1);
    t        record;
    keys     text;
    removed  integer := 0;
    n        integer;
    pass     integer := 0;
    changed  boolean := true;
    r        record;
    -- The company's structure: kept whatever the template has.
    keep     text[] := array['fl_companydetails', 'fl_finacialyear', 'fl_user', 'fl_role', 'fl_userdashboard'];
begin
    if btrim(coalesce(p_confirm, '')) is distinct from btrim(name_) then
        return jsonb_build_object('ok', false, 'message', 'Type the company''s name to confirm.');
    end if;
    if tmpl is null then
        return jsonb_build_object('ok', false, 'message', 'The template company is missing: the default masters cannot be told apart.');
    end if;
    removed := app.delete_company_transactions(p_company_id);
    set constraints all immediate;

    -- Masters the template does not have, by primary key (without company_id). A row that a kept row still refers to
    -- stays: such a delete is undone on its own and tried again on the next pass, after the rows referring to it went.
    while changed and pass < 6 loop
        changed := false;
        pass := pass + 1;
        for t in select tt.table_name from app.tenant_tables tt
                 where tt.kind = 'master' and not tt.table_name = any (keep) and to_regclass('public.' || tt.table_name) is not null loop
            select string_agg(format('x.%1$I is not distinct from m.%1$I', a.attname), ' and ') into keys
            from pg_index i
            join pg_attribute a on a.attrelid = i.indrelid and a.attnum = any (i.indkey)
            where i.indrelid = ('public.' || t.table_name)::regclass and i.indisprimary and a.attname <> 'company_id';
            if keys is null then continue; end if;
            begin
                execute format('delete from public.%1$I m where m.company_id = $1 and not exists (select 1 from public.%1$I x where x.company_id = $2 and %2$s)',
                               t.table_name, keys) using p_company_id, tmpl;
                get diagnostics n = row_count;
                set constraints all immediate;
                removed := removed + n;
                if n > 0 then changed := true; end if;
            exception when foreign_key_violation then
                -- Some rows are still referred to: one row at a time, keeping those.
                for r in execute format('select m.ctid as rid from public.%1$I m where m.company_id = $1 and not exists (select 1 from public.%1$I x where x.company_id = $2 and %2$s)',
                                        t.table_name, keys) using p_company_id, tmpl loop
                    begin
                        execute format('delete from public.%I where ctid = $1', t.table_name) using r.rid;
                        set constraints all immediate;
                        removed := removed + 1;
                        changed := true;
                    exception when foreign_key_violation then
                        null;
                    end;
                end loop;
            end;
        end loop;
    end loop;
    return jsonb_build_object('ok', true, 'rows', removed);
end
$$;

create or replace function public.admin_delete_company(p_company_id uuid, p_confirm text)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    name_ text := app.require_admin_target(p_company_id);
begin
    if btrim(coalesce(p_confirm, '')) is distinct from btrim(name_) then
        return jsonb_build_object('ok', false, 'message', 'Type the company''s name to confirm.');
    end if;
    -- Every company table, its members and the profiles' active company follow (on delete cascade / set null).
    set constraints all immediate;
    delete from public.companies where id = p_company_id;
    set constraints all immediate;
    return jsonb_build_object('ok', true, 'name', name_);
end
$$;

revoke all on function public.admin_delete_transactions(uuid, text), public.admin_delete_all_data(uuid, text), public.admin_delete_company(uuid, text),
    app.delete_company_transactions(uuid), app.require_admin_target(uuid), app.notify_company_signup(), app.notify_company_owner() from public, anon, authenticated;
grant execute on function public.admin_delete_transactions(uuid, text), public.admin_delete_all_data(uuid, text), public.admin_delete_company(uuid, text)
    to authenticated;
