-- Opening Balance (4201) had no Transaction Settings in any company (the desktop data had none), so save_voucher read
-- fupdatefinance as blank: opening balances were saved with ffinupdate 0, left out of the ledger, outstanding and every
-- report, and a customer's / supplier's opening balance made no bill to adjust later (journal_bill needs
-- fupdatefinance "1"). Each company (and the template) gets the Journal's (3901) settings and footer settings for 4201,
-- as its custom header and extra body tables were made (20261110000100); they post to the accounts.
-- Opening balances saved before stay as they are until saved again.

insert into public.fl_salesinvoicetransactionsettings
select (jsonb_populate_record(null::public.fl_salesinvoicetransactionsettings,
            to_jsonb(s) || jsonb_build_object('fvoucherindex', 4201, 'ftitle', 'Opening Balance', 'fupdatefinance', 1))).*
from public.fl_salesinvoicetransactionsettings s
where s.fvoucherindex = 3901
  and not exists (select 1 from public.fl_salesinvoicetransactionsettings x where x.company_id = s.company_id and x.fvoucherindex = 4201);

insert into public.fl_salesinvoicefootersettings
select (jsonb_populate_record(null::public.fl_salesinvoicefootersettings, to_jsonb(f) || jsonb_build_object('fvoucherindex', 4201))).*
from public.fl_salesinvoicefootersettings f
where f.fvoucherindex = 3901
  and not exists (select 1 from public.fl_salesinvoicefootersettings x where x.company_id = f.company_id and x.fvoucherindex = 4201);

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
