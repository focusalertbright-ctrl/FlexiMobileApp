-- Administrator › Storage & backup (bhav2selva@gmail.com only): how much of the Supabase database and file storage is
-- used against the plan's limits, the biggest tables and companies, and the rows for a backup the app zips and shares.

insert into app_private.platform_settings (key, value) values ('db_limit_mb', '500'), ('file_limit_mb', '1024')
on conflict do nothing;

-- The one sign-in these tools belong to (as app.require_admin_target, without a company).
create or replace function app.require_data_owner()
returns void
language plpgsql
stable
security definer
set search_path = ''
as $$
begin
    if not app.is_platform_admin() or not exists (
        select 1 from auth.users u where u.id = auth.uid() and lower(u.email) = 'bhav2selva@gmail.com' and u.email_confirmed_at is not null) then
        raise exception 'Only bhav2selva@gmail.com can see storage or take a backup.' using errcode = '42501';
    end if;
end
$$;

revoke all on function app.require_data_owner() from public, anon, authenticated;

-- The tables a backup holds: every public table, and the companies' subscriptions and plan payments.
create or replace function app.backup_tables()
returns table (schema_name text, table_name text, has_company boolean)
language sql
stable
security definer
set search_path = ''
as $$
    select t.table_schema::text, t.table_name::text,
           exists (select 1 from information_schema.columns c
                   where c.table_schema = t.table_schema and c.table_name = t.table_name and c.column_name = 'company_id')
    from information_schema.tables t
    where t.table_type = 'BASE TABLE'
      and (t.table_schema = 'public'
           or (t.table_schema = 'app_private' and t.table_name in ('subscriptions', 'payment_requests')))
$$;

revoke all on function app.backup_tables() from public, anon, authenticated;

-- Space used: database and files against the limits, the biggest tables, files per company.
create or replace function public.admin_storage_usage()
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    db_limit   bigint;
    file_limit bigint;
begin
    perform app.require_data_owner();
    select coalesce(nullif(value, '')::bigint, 500) * 1048576 into db_limit from app_private.platform_settings where key = 'db_limit_mb';
    select coalesce(nullif(value, '')::bigint, 1024) * 1048576 into file_limit from app_private.platform_settings where key = 'file_limit_mb';
    return jsonb_build_object(
        'dbBytes', pg_database_size(current_database()),
        'dbLimitBytes', coalesce(db_limit, 500 * 1048576::bigint),
        'fileBytes', (select coalesce(sum((o.metadata->>'size')::bigint), 0) from storage.objects o),
        'fileCount', (select count(*) from storage.objects o),
        'fileLimitBytes', coalesce(file_limit, 1024 * 1048576::bigint),
        'companies', (select count(*) from public.companies c where not c.is_template),
        'tables', coalesce((
            select jsonb_agg(jsonb_build_object('name', x.name, 'bytes', x.bytes, 'rows', x.rows) order by x.bytes desc)
            from (
                select c.relname::text as name, pg_total_relation_size(c.oid) as bytes, greatest(c.reltuples, 0)::bigint as rows
                from pg_class c join pg_namespace n on n.oid = c.relnamespace
                where n.nspname in ('public', 'app_private', 'auth', 'storage') and c.relkind = 'r'
                order by pg_total_relation_size(c.oid) desc
                limit 15) x
        ), '[]'::jsonb),
        'checkedAt', now());
end
$$;

-- Each company's share of the data: the size of its rows in every table (a full read, so on demand only).
create or replace function public.admin_company_sizes()
returns jsonb
language plpgsql
security definer
set search_path = ''
set statement_timeout = '60s'
as $$
declare
    t     record;
    sizes jsonb := '{}'::jsonb;
    part  jsonb;
begin
    perform app.require_data_owner();
    for t in select * from app.backup_tables() b where b.has_company loop
        execute format('select coalesce(jsonb_object_agg(company_id, b), ''{}''::jsonb) from '
                       '(select company_id::text, sum(pg_column_size(x.*))::bigint b from %I.%I x where x.company_id is not null group by company_id) s',
                       t.schema_name, t.table_name) into part;
        select coalesce(jsonb_object_agg(k, coalesce((sizes->>k)::bigint, 0) + coalesce((part->>k)::bigint, 0)), '{}'::jsonb)
        into sizes
        from (select jsonb_object_keys(sizes) k union select jsonb_object_keys(part)) keys;
    end loop;
    return coalesce((
        select jsonb_agg(jsonb_build_object(
                   'id', c.id, 'name', c.name, 'bytes', coalesce((sizes->>c.id::text)::bigint, 0),
                   'vouchers', (select count(*) from public.fl_header h where h.company_id = c.id),
                   'fileBytes', (select coalesce(sum((o.metadata->>'size')::bigint), 0) from storage.objects o
                                 where (storage.foldername(o.name))[1] = c.id::text))
               order by coalesce((sizes->>c.id::text)::bigint, 0) desc)
        from public.companies c
        where not c.is_template
    ), '[]'::jsonb);
end
$$;

-- The plan's limits in MB (Supabase Free: 500 MB database, 1 GB files; Pro: 8 GB, 100 GB).
create or replace function public.admin_set_storage_limits(p_db_mb integer, p_file_mb integer)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
begin
    perform app.require_data_owner();
    if coalesce(p_db_mb, 0) <= 0 or coalesce(p_file_mb, 0) <= 0 then
        return jsonb_build_object('ok', false, 'message', 'Enter both limits in MB.');
    end if;
    insert into app_private.platform_settings (key, value) values ('db_limit_mb', p_db_mb::text), ('file_limit_mb', p_file_mb::text)
    on conflict (key) do update set value = excluded.value;
    return jsonb_build_object('ok', true);
end
$$;

-- The tables of a backup (of one company, or every company when p_company_id is null) and how many rows each holds.
create or replace function public.admin_backup_tables(p_company_id uuid default null)
returns jsonb
language plpgsql
security definer
set search_path = ''
set statement_timeout = '60s'
as $$
declare
    t    record;
    n    bigint;
    list jsonb := '[]'::jsonb;
begin
    perform app.require_data_owner();
    for t in select * from app.backup_tables() b order by b.schema_name desc, b.table_name loop
        if p_company_id is not null and not t.has_company and t.table_name <> 'companies' then
            continue;
        end if;
        if p_company_id is null then
            execute format('select count(*) from %I.%I', t.schema_name, t.table_name) into n;
        elsif t.table_name = 'companies' then
            execute format('select count(*) from %I.%I where id = $1', t.schema_name, t.table_name) into n using p_company_id;
        else
            execute format('select count(*) from %I.%I where company_id = $1', t.schema_name, t.table_name) into n using p_company_id;
        end if;
        list := list || jsonb_build_object('schema', t.schema_name, 'table', t.table_name, 'rows', n);
    end loop;
    return list;
end
$$;

-- One page of a table's rows as JSON, in primary-key order (p_offset rows skipped).
create or replace function public.admin_backup_rows(p_schema text, p_table text, p_company_id uuid default null,
                                                    p_offset integer default 0, p_limit integer default 1000)
returns jsonb
language plpgsql
security definer
set search_path = ''
set statement_timeout = '60s'
as $$
declare
    t       record;
    keys    text;
    filter_ text := '';
    rows_   jsonb;
begin
    perform app.require_data_owner();
    select * into t from app.backup_tables() b where b.schema_name = p_schema and b.table_name = p_table;
    if not found then
        raise exception 'Not a backup table: %.%', p_schema, p_table using errcode = '22023';
    end if;
    select string_agg(format('%I', a.attname), ', ' order by array_position(i.indkey, a.attnum)) into keys
    from pg_index i
    join pg_attribute a on a.attrelid = i.indrelid and a.attnum = any (i.indkey)
    where i.indrelid = format('%I.%I', p_schema, p_table)::regclass and i.indisprimary;
    if p_company_id is not null then
        filter_ := case when p_table = 'companies' then ' where x.id = $1' else ' where x.company_id = $1' end;
    end if;
    execute format('select coalesce(jsonb_agg(to_jsonb(x.*)), ''[]''::jsonb) from '
                   '(select * from %I.%I x%s order by %s offset $2 limit $3) x',
                   p_schema, p_table, filter_, coalesce(keys, 'ctid'))
    into rows_ using p_company_id, greatest(coalesce(p_offset, 0), 0), least(greatest(coalesce(p_limit, 1000), 1), 5000);
    return rows_;
end
$$;

revoke all on function public.admin_storage_usage(), public.admin_company_sizes(), public.admin_set_storage_limits(integer, integer),
    public.admin_backup_tables(uuid), public.admin_backup_rows(text, text, uuid, integer, integer) from public, anon;
grant execute on function public.admin_storage_usage(), public.admin_company_sizes(), public.admin_set_storage_limits(integer, integer),
    public.admin_backup_tables(uuid), public.admin_backup_rows(text, text, uuid, integer, integer) to authenticated;
