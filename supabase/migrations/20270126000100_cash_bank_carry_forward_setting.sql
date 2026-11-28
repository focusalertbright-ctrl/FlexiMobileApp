-- Cash Book / Bank Book: the balance carried forward (daily, monthly or none) is the company's setting,
-- {"cash": "daily", "bank": "monthly"}, saved like the other company settings.
alter table public.fl_companysettings drop constraint if exists fl_companysettings_fkey_check;
alter table public.fl_companysettings add constraint fl_companysettings_fkey_check
    check (fkey in ('quickEntries', 'language', 'estimationPaper', 'posVoice', 'posPrinter', 'cashBankCarryForward'));

create or replace function public.save_company_setting(p_company_id uuid, p_key text, p_value jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if p_key is null or p_key not in ('quickEntries', 'language', 'estimationPaper', 'posVoice', 'posPrinter', 'cashBankCarryForward') then
        return jsonb_build_object('ok', false, 'message', 'Unknown setting.');
    end if;
    insert into public.fl_companysettings (company_id, fkey, fvalue, fupdated) values (c, p_key, coalesce(p_value, 'null'::jsonb), now())
    on conflict (company_id, fkey) do update set fvalue = excluded.fvalue, fupdated = excluded.fupdated;
    return jsonb_build_object('ok', true);
end
$$;
