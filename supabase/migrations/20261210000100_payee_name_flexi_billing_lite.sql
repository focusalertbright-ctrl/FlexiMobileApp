-- The payee name payers see in their UPI app follows the app's new name, Flexi-Billing Lite. Only the old default is
-- replaced: a name the platform administrator set (Administrator > Payments) is kept.

update app_private.platform_settings set value = 'Flexi-Billing Lite' where key = 'upi_name' and value = 'Manishee';
