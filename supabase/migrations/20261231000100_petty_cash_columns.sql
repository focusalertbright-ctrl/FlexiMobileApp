-- Petty Cash (3801) had no column settings (fdgvsettings, fdgvcount, fcustom1dbname empty) in the template and so in
-- every company made from it: no column added to net, so the amount typed never reached the voucher's total. Only
-- Manishee had them, the same as its Payment (3701). Each company with them empty now takes its own Payment's, as
-- Manishee has; the template too, for companies made from now on. Settings already set are left alone.

update public.fl_salesinvoicetransactionsettings pc
set fdgvsettings = p.fdgvsettings, fdgvcount = p.fdgvcount, fcustom1dbname = p.fcustom1dbname
from public.fl_salesinvoicetransactionsettings p
where pc.fvoucherindex = 3801 and p.fvoucherindex = 3701 and p.company_id = pc.company_id
  and coalesce(btrim(pc.fdgvsettings), '') = '' and coalesce(btrim(p.fdgvsettings), '') <> '';
