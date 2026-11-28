-- voucher_choices wrapped app.journal_accounts (an integer[]) in array(select ...) (20261123000100): a two-dimensional
-- array, and "cannot accumulate empty arrays" whenever a voucher's party list was empty (a Purchase Bill in a company
-- without suppliers), so the search failed instead of listing nothing. Otherwise as 20261123000100.

create or replace function public.voucher_choices(p_company_id uuid, p_type integer, p_box text, p_query text default '', p_limit integer default 50)
returns table (id integer, name text, code text, account_type integer, state integer)
language plpgsql
stable
set search_path = ''
as $$
declare
    c   uuid := app.require_company(p_company_id);
    t   app.voucher_definitions;
    sv  jsonb;
    ids integer[];
    q   text := '%' || replace(replace(replace(btrim(coalesce(p_query, '')), '', '\'), '%', '\%'), '_', '\_') || '%';
begin
    select * into t from app.voucher_definitions where vindex = p_type;
    select coalesce(jsonb_object_agg(e.key, btrim(coalesce(e.value #>> '{}', ''))), '{}') into sv
    from public.fl_salesinvoicetransactionsettings s, jsonb_each(to_jsonb(s)) e
    where s.company_id = c and s.fvoucherindex = p_type and e.key in ('fdebitaccdef', 'fcreditaccdef', 'fcostcenterdef', 'fwarehousedef');
    ids := case p_box
        when 'party' then app.journal_accounts(c, p_type, array(select app.account_choices(c, nullif(sv ->> 'fdebitaccdef', '')::integer, t.cash_bank_accounts_only)))
        when 'account' then array(select app.account_choices(c, nullif(sv ->> 'fcreditaccdef', '')::integer, t.kind = 'cashbank'))
        when 'costcenter' then array(select app.chain_records(c, 'fl_costcentermaster', nullif(sv ->> 'fcostcenterdef', '')::integer))
        when 'warehouse' then array(select app.chain_records(c, 'fl_warehouse', nullif(sv ->> 'fwarehousedef', '')::integer))
    end;
    if p_box in ('party', 'account') then
        return query select m.fmasterid, m.fname::text, coalesce(m.fcode, '')::text, coalesce(m.faccountype, 0), coalesce(m.fstate, 0)
        from public.fl_customermaster m where m.company_id = c and m.fmasterid = any (ids) and (m.fname ilike q or m.fcode ilike q)
        order by m.fname limit p_limit;
    elsif p_box = 'costcenter' then
        return query select m.fmasterid, m.fname::text, coalesce(m.fcode, '')::text, 0, 0
        from public.fl_costcentermaster m where m.company_id = c and m.fmasterid = any (ids) and (m.fname ilike q or m.fcode ilike q)
        order by m.fname limit p_limit;
    elsif p_box = 'warehouse' then
        return query select m.fmasterid, m.fname::text, coalesce(m.fcode, '')::text, 0, 0
        from public.fl_warehouse m where m.company_id = c and m.fmasterid = any (ids) and (m.fname ilike q or m.fcode ilike q)
        order by m.fname limit p_limit;
    end if;
end
$$;
