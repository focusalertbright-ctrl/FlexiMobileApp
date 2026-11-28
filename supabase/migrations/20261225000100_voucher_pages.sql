-- Entries › any voucher type (Invoice Search first), a page at a time: the list read 50 vouchers, so in a year with
-- more the older ones could be found only by searching. public.voucher_page gives the next batch after a cursor.
--
-- Keyset pagination in the list's order (the newest first: date, then the number's sort key, then the id, all
-- descending): a page starts after the last row of the one before, so every page costs the same however deep, and a
-- voucher saved meanwhile neither repeats nor skips a row. The cursor is the last row's sort_key ("YYYY-MM-DD|<number
-- key>") and id. The index below gives the year's vouchers of a type in date order. Rights: the voucher type's View
-- (or Add, as the app opens it). Statements of signed-in users stop after 8 s (the role's statement_timeout).

create index if not exists fl_data_voucher_list_idx on public.fl_data (company_id, fvchindex, ffinid, fdate desc)
    where ffirstrowflag = 0 and fsuspendflg <> 2;

-- p_type: the voucher type; p_year: the financial year (ffinid). p_query: part of the number or the party; blank for
-- all. p_after_key / p_after_id: the last row's sort_key and id (null: the first page). p_limit: 1 to 200 rows.
create or replace function public.voucher_page(p_company_id uuid, p_type integer, p_year integer, p_query text default '',
    p_after_key text default null, p_after_id integer default null, p_limit integer default 40)
returns table (id integer, number text, fdate date, party text, net double precision, status integer, sort_key text)
language plpgsql
stable
set search_path = ''
as $$
declare
    c          uuid := app.require_company(p_company_id);
    item       text := (select d.rights_item from app.voucher_definitions d where d.vindex = p_type);
    q          text := btrim(coalesce(p_query, ''));
    -- The search text taken as it is: \, % and _ escaped (ilike's escape is \).
    pat        text := case when q = '' then null else '%' || replace(replace(replace(q, '\', '\\'), '%', '\%'), '_', '\_') || '%' end;
    lim        integer := least(greatest(coalesce(p_limit, 40), 1), 200);
    after_date date;
    after_sort text;
begin
    if item is null then
        raise exception 'Unknown voucher type %.', p_type using errcode = '22023';
    end if;
    if not (app.has_right(c, item, 'view') or app.has_right(c, item, 'add')) then
        raise exception 'You don''t have rights to %.', item using errcode = '42501';
    end if;
    if p_after_key is not null then
        if p_after_key !~ '^\d{4}-\d{2}-\d{2}\|' then
            raise exception 'Bad page cursor.' using errcode = '22023';
        end if;
        after_date := left(p_after_key, 10)::date;
        after_sort := substr(p_after_key, 12);
    end if;
    return query
    select v.hid::integer, v.vno::text, v.fdate::date, v.party::text, v.net::double precision, v.status::integer,
           (to_char(v.fdate, 'YYYY-MM-DD') || '|' || v.sort_key)::text
    from public.flview_voucherlist v
    where v.company_id = c and v.vind = p_type and v.ffinid = p_year
      and (pat is null or v.vno ilike pat or v.party ilike pat)
      and (after_date is null or (v.fdate, v.sort_key, v.hid) < (after_date, after_sort, p_after_id))
    order by v.fdate desc, v.sort_key desc, v.hid desc
    limit lim;
end
$$;

revoke all on function public.voucher_page(uuid, integer, integer, text, text, integer, integer) from public, anon;
grant execute on function public.voucher_page(uuid, integer, integer, text, text, integer, integer) to authenticated;
