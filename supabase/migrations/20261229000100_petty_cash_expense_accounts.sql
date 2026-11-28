-- Petty Cash: Paid To lists and takes only Expense (14) and Income/Expense (15) accounts (the user asked), in
-- voucher_choices and save_voucher, which both read app.journal_accounts. Otherwise as 20261202000100.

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
                            and m.faccountype in (14, 15))
                when p_type in (3000, 1) then p_ids || array(select x from app.cash_bank_accounts(p_company) x where not x = any (p_ids))
                else p_ids end
$$;
