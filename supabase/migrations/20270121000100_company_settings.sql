-- The app's own settings for each company, kept on the server so they follow the company (another phone, a sign-out,
-- a reinstall) instead of the phone: Home's Quick entry, the language, the Estimation print paper, POS voice sales.
-- One row per setting; the value is the app's JSON for it.
create table public.fl_companysettings (
    company_id  uuid not null default app.current_company_id() references public.companies (id) on delete cascade,
    fkey        text not null check (fkey in ('quickEntries', 'language', 'estimationPaper', 'posVoice')),
    fvalue      jsonb not null check (pg_column_size(fvalue) <= 8192),
    fupdated    timestamptz not null default now(),
    constraint fl_companysettings_pkey primary key (company_id, fkey)
);

alter table public.fl_companysettings enable row level security;
revoke all on public.fl_companysettings from anon, authenticated;
grant select, insert, update, delete on public.fl_companysettings to authenticated;
create policy fl_companysettings_select on public.fl_companysettings for select to authenticated using (company_id = (select app.current_company_id()));
create policy fl_companysettings_insert on public.fl_companysettings for insert to authenticated with check (company_id = (select app.current_company_id()));
create policy fl_companysettings_update on public.fl_companysettings for update to authenticated
    using (company_id = (select app.current_company_id())) with check (company_id = (select app.current_company_id()));
create policy fl_companysettings_delete on public.fl_companysettings for delete to authenticated using (company_id = (select app.current_company_id()));
-- Not copied from the template: a new company starts with the app's defaults.
insert into app.tenant_tables (table_name, kind) values ('fl_companysettings', 'transaction') on conflict do nothing;

-- Every saved setting of the company as {key: value}; a key not there has the app's default.
create or replace function public.company_settings(p_company_id uuid)
returns jsonb
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return coalesce((select jsonb_object_agg(s.fkey, s.fvalue) from public.fl_companysettings s where s.company_id = c), '{}'::jsonb);
end
$$;

-- Saves one setting for the company (any of its users: the setting is the company's). Returns {ok}.
create or replace function public.save_company_setting(p_company_id uuid, p_key text, p_value jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if p_key is null or p_key not in ('quickEntries', 'language', 'estimationPaper', 'posVoice') then
        return jsonb_build_object('ok', false, 'message', 'Unknown setting.');
    end if;
    insert into public.fl_companysettings (company_id, fkey, fvalue, fupdated) values (c, p_key, coalesce(p_value, 'null'::jsonb), now())
    on conflict (company_id, fkey) do update set fvalue = excluded.fvalue, fupdated = excluded.fupdated;
    return jsonb_build_object('ok', true);
end
$$;

revoke all on function public.company_settings(uuid), public.save_company_setting(uuid, text, jsonb) from public, anon;
grant execute on function public.company_settings(uuid), public.save_company_setting(uuid, text, jsonb) to authenticated;

-- The isolation guard after every migration.
do $$
declare
    problems text;
begin
    select string_agg(object || ': ' || problem, E'\n') into problems from app.tenant_isolation_problems() where object like 'fl_companysettings%';
    if problems is not null then
        raise exception E'Company isolation check failed:\n%', problems;
    end if;
end
$$;
