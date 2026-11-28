-- A voucher type's numbering is read-only once a voucher of that type is saved in the financial year (suspended ones
-- count; deleted ones do not), so the numbers already given cannot be thrown out of series. Only the platform
-- administrator (app_private.platform_admins) may still change it.

-- True when the type's numbering in the year has vouchers and the signed-in user is not the platform administrator.
create or replace function app.voucher_numbering_locked(p_company uuid, p_type integer, p_year integer)
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
    select not app.is_platform_admin()
       and exists (select 1 from public.fl_data d
                   where d.company_id = p_company and d.fvchindex = p_type and d.ffinid = p_year and d.fsuspendflg <> 2)
$$;

-- For the app's numbering sheet: the type's numbering in the working financial year is locked.
create or replace function public.voucher_numbering_locked(p_company_id uuid, p_type integer)
returns boolean
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return coalesce((select app.voucher_numbering_locked(c, p_type, d.ffyear)
                     from public.fl_companydetails d where d.company_id = c and d.fmasterid = 1), false);
end
$$;

-- As before (20261106000100), refusing a locked numbering.
create or replace function public.save_voucher_numbering(p_company_id uuid, p_type integer, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c      uuid := app.require_company(p_company_id);
    i      jsonb := coalesce(p_input, '{}');
    errs   jsonb := '{}';
    yr     integer;
    vno    text := regexp_replace(coalesce(i ->> 'voucherNo', ''), '\s', '', 'g');
    prefix text := regexp_replace(coalesce(i ->> 'prefix', ''), '\s', '', 'g');
    id_    integer;
begin
    if not app.has_right(c, 'FinancialYear Setting', 'view') then
        return jsonb_build_object('ok', false, 'message', 'You dont have rights to change the FinancialYear Setting');
    end if;
    if not exists (select 1 from app.voucher_definitions where vindex = p_type) then
        return jsonb_build_object('ok', false, 'message', 'Select Voucher Name');
    end if;
    select ffyear into yr from public.fl_companydetails where company_id = c and fmasterid = 1;
    if yr is null or not exists (select 1 from public.fl_finacialyear where company_id = c and fmasterid = yr) then
        return jsonb_build_object('ok', false, 'message', 'Select Financial Year');
    end if;
    if app.voucher_numbering_locked(c, p_type, yr) then
        return jsonb_build_object('ok', false, 'message', 'Vouchers are already saved with this numbering, so it cannot be changed.');
    end if;

    if vno = '' then errs := app.err(errs, 'voucherNo', 'Enter the starting number'); end if;
    if length(vno) > 100 then errs := app.err(errs, 'voucherNo', 'Up to 100 characters.'); end if;
    if length(prefix) > 10 then errs := app.err(errs, 'prefix', 'Up to 10 characters.'); end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    select fmasterid into id_ from public.fl_financialyearsetting where company_id = c and fvind = p_type and ffinid = yr order by fmasterid limit 1;
    if id_ is null then
        id_ := app.next_company_id(c, 'fl_financialyearsetting');
        insert into public.fl_financialyearsetting (company_id, fmasterid, fvno, fvind, ffinid, fprefix, fsuffix, billwiseadjustment)
        values (c, id_, vno, p_type, yr, prefix, '', -1);
    else
        update public.fl_financialyearsetting set fvno = vno, fprefix = prefix where company_id = c and fmasterid = id_;
    end if;
    return jsonb_build_object('ok', true, 'id', id_, 'next', app.next_voucher_number(c, p_type, yr));
end
$$;

revoke all on function app.voucher_numbering_locked(uuid, integer, integer), public.voucher_numbering_locked(uuid, integer) from public, anon;
grant execute on function app.voucher_numbering_locked(uuid, integer, integer) to authenticated, service_role;
grant execute on function public.voucher_numbering_locked(uuid, integer) to authenticated;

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
