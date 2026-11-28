-- Block / unblock a company (platform administrator only): companies.status 0 (blocked, "suspended") or 1 (active).
-- A blocked company cannot be worked in: app.current_company_id() already requires status 1, so its members are kept
-- out (the app says "Company blocked"); its data stays as it is.
--
-- Inventory Settings (Admin › Inventory Settings, frm_inventorysettings / the web's AdminSettingsService): Decimal
-- (required, 0 to 6) and the switches, saved for the company being worked in; rights "InventorySettings,view" as the
-- web's. "Enable Stock Check" is fdisablestockcheck 1 (the desktop's name for it): save_voucher then refuses, or asks
-- to confirm, a sale that takes stock below 0.

create or replace function public.admin_set_company_blocked(p_company_id uuid, p_blocked boolean)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    name_ text;
    tmpl  boolean;
begin
    if not app.is_platform_admin() then
        raise exception 'Only the platform administrator can do this.' using errcode = '42501';
    end if;
    select c.name, c.is_template into name_, tmpl from public.companies c where c.id = p_company_id;
    if name_ is null then
        return jsonb_build_object('ok', false, 'message', 'Company not found.');
    end if;
    if tmpl then
        return jsonb_build_object('ok', false, 'message', 'The template company cannot be blocked.');
    end if;
    update public.companies set status = case when p_blocked then 0 else 1 end where id = p_company_id;
    return jsonb_build_object('ok', true, 'name', name_, 'blocked', p_blocked);
end
$$;

create or replace function public.save_inventory_settings(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c    uuid := app.require_company(p_company_id);
    i    jsonb := coalesce(p_input, '{}');
    text_ text := btrim(coalesce(i ->> 'decimal', ''));
    dec  integer;
    flag integer;
begin
    if not app.has_right(c, 'InventorySettings', 'view') then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to the Inventory Settings.');
    end if;
    if text_ = '' then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('decimal', 'Enter Decimal'));
    end if;
    if text_ !~ '^-?[0-9]+$' then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('decimal', 'Please enter valid decimal'));
    end if;
    dec := text_::integer;
    if dec > 6 then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('decimal', 'decimal cannot be exceed more than 6'));
    end if;
    if dec < 0 then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('decimal', 'negative decimal value'));
    end if;
    if not exists (select 1 from public.fl_inventorysettings where company_id = c) then
        insert into public.fl_inventorysettings (company_id, fmasterid, fdecimal, fdisablestockcheck, fenablewarehousestock, fenableserialno, fenablebatch,
                                                 fdisablexpirydate, fexipirymmdd, fshowalterunit)
        values (c, 1, 0, 0, 0, 0, 0, 0, 0, 0);
    end if;
    update public.fl_inventorysettings set
        fdecimal = dec,
        fdisablestockcheck = case when coalesce((i ->> 'stockCheck')::boolean, false) then 1 else 0 end,
        fenablewarehousestock = case when coalesce((i ->> 'warehouseStock')::boolean, false) then 1 else 0 end,
        fenableserialno = case when coalesce((i ->> 'serialNo')::boolean, false) then 1 else 0 end,
        fenablebatch = case when coalesce((i ->> 'batch')::boolean, false) then 1 else 0 end,
        fdisablexpirydate = case when coalesce((i ->> 'disableExpiryDate')::boolean, false) then 1 else 0 end,
        fexipirymmdd = case when coalesce((i ->> 'expiryMmDd')::boolean, false) then 1 else 0 end,
        fshowalterunit = case when coalesce((i ->> 'showAlterUnit')::boolean, false) then 1 else 0 end
    where company_id = c;
    get diagnostics flag = row_count;
    return jsonb_build_object('ok', true, 'id', flag);
end
$$;

revoke all on function public.admin_set_company_blocked(uuid, boolean), public.save_inventory_settings(uuid, jsonb) from public, anon;
grant execute on function public.admin_set_company_blocked(uuid, boolean), public.save_inventory_settings(uuid, jsonb) to authenticated;
