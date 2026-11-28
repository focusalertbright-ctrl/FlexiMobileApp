-- Payment and Petty Cash: the Cash / Bank box listed only the Cash account's group, because their Transaction Settings
-- default the account to Cash (15) and app.account_choices then offered only that record's chain. A cash / bank box now
-- offers every cash and bank account (the user asked) plus the setting's chain; the setting stays the preselected one.
-- voucher_choices and save_voucher both read app.account_choices, so the list and the save check agree.
-- Otherwise as 20261019000100.

create or replace function app.account_choices(p_company uuid, p_setting integer, p_cash_bank boolean)
returns setof integer
language plpgsql
stable
set search_path = ''
as $$
begin
    if p_cash_bank and coalesce(p_setting, 0) = 0 then
        return query select app.cash_bank_accounts(p_company);
    elsif p_cash_bank then
        return query select app.chain_records(p_company, 'fl_customermaster', p_setting)
                     union select app.cash_bank_accounts(p_company);
    else
        return query select app.chain_records(p_company, 'fl_customermaster', p_setting);
    end if;
end
$$;
