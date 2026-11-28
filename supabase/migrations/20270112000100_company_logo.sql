-- Company details › Logo: the company's logo, shown beside its name in the app and printed on its bills.
--
-- The picture is an object in the private bucket "manishee" (20261018000100_tenancy.sql: every path starts with the
-- company id, the storage policies keep each company to its own folder); fl_companydetails.flogo holds its path, as
-- the schema always meant (empty: no logo; migrated companies have none). Two switches say where it is printed:
-- flogoprint on A4 invoices and vouchers, flogopos on POS bills (both on).
--
-- save_company_logo (owners and admins, as the other company details): p_input {path?: the uploaded object, or ''
-- to take the logo off; onInvoices?, onPos?}. Anything not sent keeps its value. Returns {ok, path} or {ok: false, message}.

alter table public.fl_companydetails add column if not exists flogoprint boolean not null default true;
alter table public.fl_companydetails add column if not exists flogopos boolean not null default true;

create or replace function public.save_company_logo(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c     uuid := app.require_company(p_company_id);
    i     jsonb := coalesce(p_input, '{}');
    path_ text := btrim(coalesce(i ->> 'path', ''));
    saved text;
begin
    if app.current_company_role() not in ('owner', 'admin') then
        return jsonb_build_object('ok', false, 'message', 'Only an owner or admin changes the company logo.');
    end if;
    if i ? 'path' and path_ <> '' then
        -- Only the company's own logo folder, and a picture that is there.
        if path_ !~ ('^' || c::text || '/fl_companydetails/1/logo-[A-Za-z0-9_-]{1,40}\.(png|jpg|jpeg|webp)$') then
            return jsonb_build_object('ok', false, 'message', 'That is not a logo of this company.');
        end if;
        if not exists (select 1 from storage.objects o where o.bucket_id = 'manishee' and o.name = path_) then
            return jsonb_build_object('ok', false, 'message', 'The logo was not uploaded. Try again.');
        end if;
    end if;
    update public.fl_companydetails set
        flogo = case when i ? 'path' then nullif(path_, '') else flogo end,
        flogoprint = coalesce((i ->> 'onInvoices')::boolean, flogoprint),
        flogopos = coalesce((i ->> 'onPos')::boolean, flogopos)
    where company_id = c and fmasterid = 1
    returning flogo into saved;
    return jsonb_build_object('ok', true, 'path', coalesce(saved, ''));
end
$$;

revoke all on function public.save_company_logo(uuid, jsonb) from public, anon;
grant execute on function public.save_company_logo(uuid, jsonb) to authenticated;
