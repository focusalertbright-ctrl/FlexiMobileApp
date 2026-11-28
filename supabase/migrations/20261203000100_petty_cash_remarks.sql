-- Petty Cash: the Reference No box (fcustomerorderno) is "Remarks", as Journal calls it "Narration".

update app.voucher_definitions set order_no_label = 'Remarks' where vindex = 3801;
