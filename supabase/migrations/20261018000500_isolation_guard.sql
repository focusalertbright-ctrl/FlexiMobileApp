-- Isolation guard: lists every way a table, view or function in the API schema could reach across companies.
-- The migration fails if there is any; run `select * from app.tenant_isolation_problems();` after every later
-- migration (a CI step), and add a table to app.tenant_tables when you create it.

create or replace function app.tenant_isolation_problems()
returns table (object text, problem text)
language sql
stable
set search_path = ''
as $$
    -- Tables: company_id NOT NULL, RLS on, a policy for each command, registered.
    with tables as (
        select c.oid, c.relname::text as name, c.relrowsecurity as rls
        from pg_class c join pg_namespace n on n.oid = c.relnamespace
        where n.nspname = 'public' and c.relkind in ('r', 'p')
          and c.relname not in ('companies', 'profiles', 'company_users')
    )
    select t.name, 'no company_id column (or it allows NULL)'
    from tables t
    where not exists (select 1 from pg_attribute a where a.attrelid = t.oid and a.attname = 'company_id' and a.attnotnull and not a.attisdropped)
    union all
    select t.name, 'row level security is off' from tables t where not t.rls
    union all
    select t.name, 'no ' || cmd || ' policy on company_id'
    from tables t cross join (values ('SELECT'), ('INSERT'), ('UPDATE'), ('DELETE')) v (cmd)
    where not exists (
        select 1 from pg_policies p
        where p.schemaname = 'public' and p.tablename = t.name and p.cmd in (v.cmd, 'ALL')
          and coalesce(p.qual, p.with_check) like '%company_id%current_company_id()%')
    union all
    select t.name, 'not in app.tenant_tables' from tables t
    where not exists (select 1 from app.tenant_tables r where r.table_name = t.name)
    union all
    -- Views run with the caller's rights, so RLS applies to them.
    select c.relname::text, 'view is not security_invoker'
    from pg_class c join pg_namespace n on n.oid = c.relnamespace
    where n.nspname = 'public' and c.relkind in ('v', 'm')
      and not coalesce(c.reloptions @> array['security_invoker=true'], false)
    union all
    -- Anonymous callers get nothing.
    select c.relname::text, 'anon has ' || string_agg(p.privilege_type, ', ')
    from pg_class c join pg_namespace n on n.oid = c.relnamespace
    cross join lateral aclexplode(coalesce(c.relacl, acldefault('r', c.relowner))) p
    join pg_roles r on r.oid = p.grantee and r.rolname = 'anon'
    where n.nspname = 'public' and c.relkind in ('r', 'p', 'v', 'm')
    group by c.relname
    union all
    -- Signed-in users: TRUNCATE ignores RLS, REFERENCES / TRIGGER are not theirs to use.
    select c.relname::text, 'authenticated has ' || string_agg(p.privilege_type, ', ')
    from pg_class c join pg_namespace n on n.oid = c.relnamespace
    cross join lateral aclexplode(coalesce(c.relacl, acldefault('r', c.relowner))) p
    join pg_roles r on r.oid = p.grantee and r.rolname = 'authenticated'
    where n.nspname = 'public' and c.relkind in ('r', 'p', 'v', 'm') and p.privilege_type in ('TRUNCATE', 'REFERENCES', 'TRIGGER')
    group by c.relname
    union all
    -- Report functions run as the caller (a SECURITY DEFINER report would bypass RLS).
    select p.proname::text, 'report function is SECURITY DEFINER'
    from pg_proc p join pg_namespace n on n.oid = p.pronamespace
    where n.nspname = 'public' and p.proname like 'report\_%' and p.prosecdef
$$;

do $$
declare
    problems text;
begin
    select string_agg(object || ': ' || problem, E'\n') into problems from app.tenant_isolation_problems();
    if problems is not null then
        raise exception E'Company isolation check failed:\n%', problems;
    end if;
end
$$;
