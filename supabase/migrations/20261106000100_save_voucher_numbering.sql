-- A voucher type's numbering for the active financial year from the app (frm_fsetting, as the web's
-- FinancialYearSettingService): the starting number and prefix, spaces removed, up to 100 / 10 characters; the stored
-- suffix, bill-wise adjustment and cost center numbering are kept. The app also requires a starting number (without
-- one the type has no numbering: next_voucher_number returns null).

-- p_input: {voucherNo, prefix}. Returns {ok: true, id, next} (next: the number the next voucher takes) or
-- {ok: false, errors: {field: message}} / {ok: false, message}.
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

revoke all on function public.save_voucher_numbering(uuid, integer, jsonb) from public, anon;
grant execute on function public.save_voucher_numbering(uuid, integer, jsonb) to authenticated;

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
