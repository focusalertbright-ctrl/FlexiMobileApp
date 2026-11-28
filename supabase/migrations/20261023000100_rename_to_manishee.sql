-- Flexi is now Manishee.
--
-- The earlier migrations already say Manishee, so on a new database this only re-asserts the same state. On a database
-- built before the rename it renames what still carries the old name: the storage bucket and its policies, the
-- app.flexi_user function (and the functions that call it), the companies' legacy codes (Flexi00001 -> Manishee00001,
-- now 13 characters), the template company's text and the recorded migration names.

-- ---------------------------------------------------------------- functions

do $$
declare
    f record;
begin
    if to_regprocedure('app.flexi_user(uuid)') is not null then
        alter function app.flexi_user(uuid) rename to manishee_user;
    end if;
    -- Callers are recreated from their live definition, so only the name they call changes.
    for f in
        select p.oid from pg_proc p join pg_namespace n on n.oid = p.pronamespace
        where n.nspname in ('public', 'app', 'app_private') and p.prosrc like '%app.flexi\_user(%'
    loop
        execute replace(pg_get_functiondef(f.oid), 'app.flexi_user(', 'app.manishee_user(');
    end loop;
end $$;

-- ---------------------------------------------------------------- companies.legacy_code

alter table public.companies drop constraint if exists companies_legacy_code_check;
alter table public.companies alter column legacy_code type varchar(16);
update public.companies set legacy_code = 'Manishee' || substr(legacy_code, 6) where legacy_code ~ '^Flexi\d{5}$';
alter table public.companies add constraint companies_legacy_code_check check (legacy_code ~ '^Manishee\d{5}$');

-- ---------------------------------------------------------------- files (Supabase Storage)

insert into storage.buckets (id, name, public) values ('manishee', 'manishee', false) on conflict (id) do nothing;

drop policy if exists flexi_files_select on storage.objects;
drop policy if exists flexi_files_insert on storage.objects;
drop policy if exists flexi_files_update on storage.objects;
drop policy if exists flexi_files_delete on storage.objects;
drop policy if exists manishee_files_select on storage.objects;
drop policy if exists manishee_files_insert on storage.objects;
drop policy if exists manishee_files_update on storage.objects;
drop policy if exists manishee_files_delete on storage.objects;

create policy manishee_files_select on storage.objects for select to authenticated
    using (bucket_id = 'manishee' and (storage.foldername(name))[1] = (select app.current_company_id())::text);
create policy manishee_files_insert on storage.objects for insert to authenticated
    with check (bucket_id = 'manishee' and (storage.foldername(name))[1] = (select app.current_company_id())::text);
create policy manishee_files_update on storage.objects for update to authenticated
    using (bucket_id = 'manishee' and (storage.foldername(name))[1] = (select app.current_company_id())::text)
    with check (bucket_id = 'manishee' and (storage.foldername(name))[1] = (select app.current_company_id())::text);
create policy manishee_files_delete on storage.objects for delete to authenticated
    using (bucket_id = 'manishee' and (storage.foldername(name))[1] = (select app.current_company_id())::text);

-- The old bucket goes only while it is empty (it never held files); Storage refuses plain DELETEs unless allowed.
do $$
begin
    if exists (select 1 from storage.buckets where id = 'flexi')
       and not exists (select 1 from storage.objects where bucket_id = 'flexi') then
        set local storage.allow_delete_query = 'true';
        delete from storage.buckets where id = 'flexi';
    end if;
end $$;

-- ---------------------------------------------------------------- template company text

-- The template (copied into every new company) was exported from Flexi00002; its print layouts name Flexi paths.
do $$
declare
    c record;
    n bigint;
begin
    for c in
        select col.table_name, col.column_name
        from information_schema.columns col
        join information_schema.columns cid
          on cid.table_schema = col.table_schema and cid.table_name = col.table_name and cid.column_name = 'company_id'
        join information_schema.tables t
          on t.table_schema = col.table_schema and t.table_name = col.table_name and t.table_type = 'BASE TABLE'
        where col.table_schema = 'public' and col.data_type in ('text', 'character varying')
    loop
        execute format(
            'update public.%I set %I = regexp_replace(regexp_replace(regexp_replace(%I, ''Flexi(?!b)'', ''Manishee'', ''g''),'
            ' ''flexi(?!b)'', ''manishee'', ''g''), ''FLEXI'', ''MANISHEE'', ''g'')'
            ' where company_id = %L and %I ~* ''flexi(?!b)''',
            c.table_name, c.column_name, c.column_name, '00000000-0000-4000-8000-00000000f1e0', c.column_name);
        get diagnostics n = row_count;
        if n > 0 then raise notice '%.%: % rows', c.table_name, c.column_name, n; end if;
    end loop;
end $$;

-- ---------------------------------------------------------------- migration history

update supabase_migrations.schema_migrations set name = replace(name, 'flexi', 'manishee') where name like '%flexi%';
