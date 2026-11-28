-- The company's working financial year from the app's year picker (fl_companydetails.ffyear): one of its years, e.g.
-- back to the old year for late entries. It is the company's, so it changes for everyone working in it, as on the web.

-- Returns {ok: true, yearId, year} or {ok: false, message}.
create or replace function public.set_financial_year(p_company_id uuid, p_year integer)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c     uuid := app.require_company(p_company_id);
    name_ text;
begin
    select fname into name_ from public.fl_finacialyear where company_id = c and fmasterid = p_year and fmasterid <> 0;
    if name_ is null then
        return jsonb_build_object('ok', false, 'message', 'Select Financial Year');
    end if;
    update public.fl_companydetails set ffyear = p_year where company_id = c and fmasterid = 1;
    return jsonb_build_object('ok', true, 'yearId', p_year, 'year', name_);
end
$$;

revoke all on function public.set_financial_year(uuid, integer) from public, anon;
grant execute on function public.set_financial_year(uuid, integer) to authenticated;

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
