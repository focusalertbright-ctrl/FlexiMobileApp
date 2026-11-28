-- Journal, Contra and Opening Balance could not be saved from the app: their footer settings (the template's, copied to
-- every company; Opening Balance's copied from the Journal in 20261116000100) show TCS%, Overall Dis and Overall Freight,
-- and save_voucher (as the web's Unsupported) refuses a journal-kind voucher with a visible footer box: footer charges do
-- not apply there, each line posts its own amount. Those boxes are hidden, in every company and the template.

update public.fl_salesinvoicefootersettings
set finput1view = 'Hidden', finput2view = 'Hidden', finput3view = 'Hidden', finput4view = 'Hidden', finput5view = 'Hidden',
    finput6view = 'Hidden', finput7view = 'Hidden', finput8view = 'Hidden', finput9view = 'Hidden', finput10view = 'Hidden',
    finput11view = 'Hidden', finput12view = 'Hidden', finput13view = 'Hidden', finput14view = 'Hidden', finput15view = 'Hidden'
where fvoucherindex in (3901, 801, 4201);
