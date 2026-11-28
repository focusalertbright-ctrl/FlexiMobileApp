-- Opening Balance accounts: those the Account Master lists (the app's CustomerRepository.groupTypes: bank, cash,
-- customer, supplier, customer / supplier, income, expense, income / expense, purchase, sales, trading expenses),
-- without Opening Stock (21) and Closing Stock (22); the Opening Balance Control A/c (2) is not of those types. The
-- Journal keeps its types. Otherwise as 20261125000100.

create or replace function app.journal_accounts(p_company uuid, p_type integer, p_ids integer[])
returns integer[]
language sql
stable
set search_path = ''
as $$
    select case when p_type = 3901 then
                    array(select m.fmasterid from public.fl_customermaster m
                          where m.company_id = p_company and m.fmasterid = any (p_ids) and m.faccountype in (7, 8, 9, 13, 14, 15, 16, 17))
                when p_type = 4201 then
                    array(select m.fmasterid from public.fl_customermaster m
                          where m.company_id = p_company and m.fmasterid = any (p_ids) and m.fmasterid not in (2, 21, 22)
                            and m.faccountype in (4, 5, 7, 8, 9, 13, 14, 15, 16, 17, 18))
                else p_ids end
$$;
