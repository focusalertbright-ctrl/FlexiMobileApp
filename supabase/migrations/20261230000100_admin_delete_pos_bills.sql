-- Company data's deletes failed in any company with a POS bill: app.pos_bill_guard (20261216000100_pos.sql) refuses
-- deleting a POS (4101) row outside POS, so "Delete transaction data only", "Delete all data" and "Delete company" were
-- each undone whole ("A POS bill is made, and deleted, only in POS."). The platform administrator's deletes now pass the
-- guard as POS itself does (app.pos_bill on for their own statements, then off). Otherwise as 20261207000100.

create or replace function app.delete_company_transactions(p_company uuid)
returns integer
language plpgsql
security definer
set search_path = ''
as $$
declare
    t     record;
    n     integer;
    total integer := 0;
begin
    perform set_config('app.pos_bill', 'on', true);
    for t in select table_name from app.tenant_tables where kind = 'transaction' and to_regclass('public.' || table_name) is not null loop
        execute format('delete from public.%I where company_id = $1', t.table_name) using p_company;
        get diagnostics n = row_count;
        total := total + n;
    end loop;
    perform set_config('app.pos_bill', 'off', true);
    return total;
end
$$;

create or replace function public.admin_delete_company(p_company_id uuid, p_confirm text)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    name_ text := app.require_admin_target(p_company_id);
begin
    if btrim(coalesce(p_confirm, '')) is distinct from btrim(name_) then
        return jsonb_build_object('ok', false, 'message', 'Type the company''s name to confirm.');
    end if;
    -- Every company table, its members and the profiles' active company follow (on delete cascade / set null); its
    -- POS bills too.
    perform set_config('app.pos_bill', 'on', true);
    set constraints all immediate;
    delete from public.companies where id = p_company_id;
    set constraints all immediate;
    perform set_config('app.pos_bill', 'off', true);
    return jsonb_build_object('ok', true, 'name', name_);
end
$$;
