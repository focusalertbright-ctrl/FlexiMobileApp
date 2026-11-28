-- Numbering rolls into a new financial year. A voucher type without a Financial Year Setting row for the year takes
-- the latest earlier year's, with that year's label (26-27) swapped for this one's (27-28) in the prefix and starting
-- number, and the counter back to 1 at the same width: TE-26-27- / TE-26-27-0001 -> TE-27-28- / TE-27-28-0001; a plain
-- 1 stays 1. Nothing is written: a row saved for the year (⚙ Numbering) still wins, and years that have rows number
-- exactly as before.

-- A financial year's label from its dates: 01/04/2026 - 31/03/2027 -> 26-27.
create or replace function app.fy_tag(p_company uuid, p_year integer)
returns text
language sql
stable
set search_path = ''
as $$
    select to_char(fstdate, 'YY') || '-' || to_char(fenddt, 'YY') from public.fl_finacialyear where company_id = p_company and fmasterid = p_year
$$;

-- The type's starting number and prefix for the year: its own row, else the latest earlier year's rolled forward;
-- start null when neither exists.
create or replace function app.voucher_numbering(p_company uuid, p_type integer, p_year integer, out start text, out prefix text)
language plpgsql
stable
set search_path = ''
as $$
declare
    prev    record;
    old_tag text;
    new_tag text;
    digits  text;
begin
    select btrim(coalesce(s.fvno, '')), coalesce(s.fprefix, '') into start, prefix
    from public.fl_financialyearsetting s where s.company_id = p_company and s.fvind = p_type and s.ffinid = p_year order by s.fmasterid limit 1;
    if found then
        return;
    end if;
    select btrim(s.fvno) as vno, coalesce(s.fprefix, '') as prefix, s.ffinid into prev
    from public.fl_financialyearsetting s
    join public.fl_finacialyear f on f.company_id = s.company_id and f.fmasterid = s.ffinid
    where s.company_id = p_company and s.fvind = p_type and btrim(coalesce(s.fvno, '')) <> ''
      and f.fstdate < (select y.fstdate from public.fl_finacialyear y where y.company_id = p_company and y.fmasterid = p_year)
    order by f.fstdate desc, s.fmasterid
    limit 1;
    if prev.ffinid is null then
        start := null;
        prefix := null;
        return;
    end if;
    old_tag := app.fy_tag(p_company, prev.ffinid);
    new_tag := app.fy_tag(p_company, p_year);
    prefix := case when old_tag is not null and new_tag is not null then replace(prev.prefix, old_tag, new_tag) else prev.prefix end;
    start := case when old_tag is not null and new_tag is not null then replace(prev.vno, old_tag, new_tag) else prev.vno end;
    -- The counter after the prefix starts again at 1, keeping its width.
    digits := substring(start from '[0-9]+$');
    if digits is not null and (prefix = '' or left(start, length(start) - length(digits)) = upper(prefix) or left(start, length(start) - length(digits)) = prefix) then
        start := left(start, length(start) - length(digits)) || lpad('1', length(digits), '0');
    end if;
end
$$;

-- As before, with the numbering from app.voucher_numbering.
create or replace function app.next_voucher_number(p_company uuid, p_type integer, p_year integer)
returns text
language plpgsql
stable
set search_path = ''
as $$
declare
    st record;
    top text;
begin
    select coalesce(n.start, '') as start, coalesce(n.prefix, '') as prefix into st from app.voucher_numbering(p_company, p_type, p_year) n;
    if coalesce(st.start, '') = '' then
        return null;
    end if;
    -- The highest number of the series in natural order; without a prefix, only numbers made of the desktop's set of
    -- characters (letters, digits, space, $ @ . ' ,) count.
    select h.vno into top
    from public.fl_header h
    where h.company_id = p_company and exists (select 1 from public.fl_data d where d.company_id = h.company_id and d.fhid = h.hid
                                               and d.fvchindex = p_type and d.ffinid = p_year)
      and (case when st.prefix <> '' then h.vno like replace(replace(replace(st.prefix, '\', '\\'), '%', '\%'), '_', '\_') || '%'
                else h.vno ~ '^[0-9a-zA-Z $@.'',]*$' end)
    order by app.vno_sort_key(h.vno) desc
    limit 1;
    return case when coalesce(top, '') <> '' then app.vno_next(top) else upper(st.start) end;
end
$$;

revoke all on function app.fy_tag(uuid, integer), app.voucher_numbering(uuid, integer, integer) from public, anon;
grant execute on function app.fy_tag(uuid, integer), app.voucher_numbering(uuid, integer, integer) to authenticated, service_role;

-- The isolation guard after every migration.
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
