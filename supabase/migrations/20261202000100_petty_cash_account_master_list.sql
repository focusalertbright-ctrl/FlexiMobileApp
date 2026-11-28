-- Petty Cash: Paid To lists the accounts the Account Master lists, as Opening Balance (bank, cash, customer, supplier,
-- customer / supplier, income, expense, income / expense, purchase, sales, trading expenses; Opening Stock (21), Closing
-- Stock (22) and the Opening Balance Control A/c (2) left out), in voucher_choices and save_voucher, whatever account
-- its Transaction Settings default to. Otherwise as 20261201000100.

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
                when p_type = 3801 then
                    array(select m.fmasterid from public.fl_customermaster m
                          where m.company_id = p_company and m.fisgrp = 0 and m.fmasterid not in (2, 21, 22)
                            and m.faccountype in (4, 5, 7, 8, 9, 13, 14, 15, 16, 17, 18))
                when p_type in (3000, 1) then p_ids || array(select x from app.cash_bank_accounts(p_company) x where not x = any (p_ids))
                else p_ids end
$$;
