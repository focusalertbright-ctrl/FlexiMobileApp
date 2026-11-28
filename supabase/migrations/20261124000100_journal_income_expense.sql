-- Journal accounts: Income/Expense (15) as well, beside Customer (7), Supplier (8), Customer/Supplier (9), Income (13),
-- Expense (14), Purchase (16) and Sales (17). Otherwise as 20261123000100.

create or replace function app.journal_accounts(p_company uuid, p_type integer, p_ids integer[])
returns integer[]
language sql
stable
set search_path = ''
as $$
    select case when p_type <> 3901 then p_ids
                else array(select m.fmasterid from public.fl_customermaster m
                           where m.company_id = p_company and m.fmasterid = any (p_ids) and m.faccountype in (7, 8, 9, 13, 14, 15, 16, 17)) end
$$;
