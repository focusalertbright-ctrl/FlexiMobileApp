-- Opening Balance accounts: every account but the Opening Balance Control A/c (2), which takes the other side by
-- itself, and the default trading accounts Opening Stock (21) and Closing Stock (22), whose values come from stock.
-- The Journal keeps its types. Otherwise as 20261124000100.

create or replace function app.journal_accounts(p_company uuid, p_type integer, p_ids integer[])
returns integer[]
language sql
stable
set search_path = ''
as $$
    select case when p_type = 3901 then
                    array(select m.fmasterid from public.fl_customermaster m
                          where m.company_id = p_company and m.fmasterid = any (p_ids) and m.faccountype in (7, 8, 9, 13, 14, 15, 16, 17))
                when p_type = 4201 then array(select x from unnest(p_ids) x where x not in (2, 21, 22))
                else p_ids end
$$;
