-- Masters › Products and Accounts, a page at a time: the lists showed the first 50 only (a shop with 2,000 products
-- could not scroll past the 50th without searching). public.master_page gives the next batch after a cursor.
--
-- Keyset pagination: rows come in (lower(name), id) order and a page starts after the last row of the one before
-- ((lower(name), id) > cursor), so every page costs the same however deep the list goes (OFFSET would read and drop
-- every row before it), and a row added or deleted meanwhile neither repeats nor skips one. The index below matches
-- that order. Statements of signed-in users stop after 8 s (the authenticated role's statement_timeout and
-- lock_timeout); the app gives each page its own, shorter, time limit as well.

create index if not exists fl_productmaster_page_idx on public.fl_productmaster (company_id, lower(fname), fmasterid) where fisgrp = 0;
create index if not exists fl_customermaster_page_idx on public.fl_customermaster (company_id, lower(fname), fmasterid) where fisgrp = 0;

-- p_kind: 'product' or 'account'. p_query: part of the name or code (product: or barcode); blank for all.
-- p_after_key / p_after_id: the last row's sort_key and id (null: the first page). p_limit: 1 to 200 rows.
-- p_types / p_except (accounts): only these account types; leave these ids out.
create or replace function public.master_page(p_company_id uuid, p_kind text, p_query text default '', p_after_key text default null,
    p_after_id integer default null, p_limit integer default 40, p_types integer[] default null, p_except integer[] default '{}')
returns table (id integer, name text, code text, grp text, inactive boolean, sort_key text)
language plpgsql
stable
set search_path = ''
as $$
declare
    c    uuid := app.require_company(p_company_id);
    q    text := btrim(coalesce(p_query, ''));
    -- The search text taken as it is: \, % and _ escaped (ilike's escape is \).
    pat  text := case when q = '' then null else '%' || replace(replace(replace(q, '\', '\\'), '%', '\%'), '_', '\_') || '%' end;
    lim  integer := least(greatest(coalesce(p_limit, 40), 1), 200);
begin
    if p_kind = 'product' then
        return query
        select m.fmasterid::integer, coalesce(m.fname, '')::text, coalesce(m.fcode, '')::text, coalesce(g.fname, '')::text,
               coalesce(hd.fstatus, 1) = 0, lower(m.fname)::text
        from public.fl_productmaster m
        join public.fl_productheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
        left join public.fl_productmaster g on g.company_id = m.company_id and g.fmasterid = m.fgrpid
        where m.company_id = c and m.fisgrp = 0 and m.fmasterid <> 0
          and (pat is null or m.fname ilike pat or m.fcode ilike pat or m.fbarcode ilike pat)
          and (p_after_key is null or (lower(m.fname), m.fmasterid) > (p_after_key, p_after_id))
        order by lower(m.fname), m.fmasterid
        limit lim;
    elsif p_kind = 'account' then
        return query
        select m.fmasterid::integer, coalesce(m.fname, '')::text, coalesce(m.fcode, '')::text, coalesce(g.fname, '')::text,
               coalesce(hd.fstatus, 1) = 0, lower(m.fname)::text
        from public.fl_customermaster m
        join public.fl_customerheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
        left join public.fl_customermaster g on g.company_id = m.company_id and g.fmasterid = m.fgrpid
        where m.company_id = c and m.fisgrp = 0 and m.fmasterid <> 0
          and (p_types is null or m.faccountype = any (p_types))
          and not (m.fmasterid = any (coalesce(p_except, '{}')))
          and (pat is null or m.fname ilike pat or m.fcode ilike pat)
          and (p_after_key is null or (lower(m.fname), m.fmasterid) > (p_after_key, p_after_id))
        order by lower(m.fname), m.fmasterid
        limit lim;
    else
        raise exception 'Unknown list %.', p_kind using errcode = '22023';
    end if;
end
$$;

revoke all on function public.master_page(uuid, text, text, text, integer, integer, integer[], integer[]) from public, anon;
grant execute on function public.master_page(uuid, text, text, text, integer, integer, integer[], integer[]) to authenticated;
