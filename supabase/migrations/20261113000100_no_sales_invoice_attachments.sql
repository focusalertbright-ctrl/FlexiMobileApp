-- Sales Invoice without attachments: the template's Att1..Att5 (Att2 mandatory) came over to every company seeded from
-- it. Cleared in every company and the template, as in Manishee (no name, Normal); saved vouchers are untouched.

update public.fl_salesinvoicetransactionsettings
set fimage1text = '', fimage2text = '', fimage3text = '', fimage4text = '', fimage5text = '',
    fimage1view = 'Normal', fimage2view = 'Normal', fimage3view = 'Normal', fimage4view = 'Normal', fimage5view = 'Normal'
where fvoucherindex = 3000;
