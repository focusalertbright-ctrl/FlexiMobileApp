-- A new company takes its voucher numbering from the Manishee company: when a company is created (a customer signing
-- up, or the platform administrator creating one), every voucher type's Financial Year Setting of Manishee's working
-- year is copied to the new company's working year, Manishee's year label swapped for the new one's and the counter
-- back to 1 at the same width: OB-26-27-0001 stays OB-26-27-0001 in 2026-27 and becomes OB-27-28-0001 in 2027-28;
-- a plain 1 stays 1. Later years roll forward as before (app.voucher_numbering).
--
-- Company creation itself is unchanged: this runs as a deferred trigger at the end of the creating transaction, after
-- the template has been copied, and a failure only leaves the template's numbering (it never stops a sign-up).
-- The source is kept by id (platform setting numbering_source_company), so renaming Manishee changes nothing.

insert into app_private.platform_settings (key, value)
values ('numbering_source_company', '33161074-1f9c-4717-a207-8db44edf897c')
on conflict (key) do nothing;

-- Copies p_source's numbering of its working year into p_company's working year (rows of the same voucher type and
-- year are replaced). Returns how many voucher types were set.
create or replace function app.copy_numbering(p_source uuid, p_company uuid)
returns integer
language plpgsql
security definer
set search_path = ''
as $$
declare
    src_year integer := (select ffyear from public.fl_companydetails where company_id = p_source and fmasterid = 1);
    dst_year integer := (select ffyear from public.fl_companydetails where company_id = p_company and fmasterid = 1);
    old_tag  text;
    new_tag  text;
    r        record;
    prefix_  text;
    start_   text;
    suffix_  text;
    digits   text;
    n        integer := 0;
begin
    if src_year is null or dst_year is null then
        return 0;
    end if;
    old_tag := app.fy_tag(p_source, src_year);
    new_tag := app.fy_tag(p_company, dst_year);
    for r in
        select distinct on (s.fvind) s.fvind, btrim(coalesce(s.fvno, '')) as vno, coalesce(s.fprefix, '') as prefix,
               coalesce(s.fsuffix, '') as suffix, s.billwiseadjustment
        from public.fl_financialyearsetting s
        where s.company_id = p_source and s.ffinid = src_year and s.fvind > 0
        order by s.fvind, s.fmasterid
    loop
        prefix_ := case when old_tag is not null and new_tag is not null then replace(r.prefix, old_tag, new_tag) else r.prefix end;
        start_ := case when old_tag is not null and new_tag is not null then replace(r.vno, old_tag, new_tag) else r.vno end;
        suffix_ := case when old_tag is not null and new_tag is not null then replace(r.suffix, old_tag, new_tag) else r.suffix end;
        -- A new company has no vouchers yet: its series starts at 1, keeping the width.
        digits := substring(start_ from '[0-9]+$');
        if digits is not null and (prefix_ = '' or upper(left(start_, length(start_) - length(digits))) = upper(prefix_)) then
            start_ := left(start_, length(start_) - length(digits)) || lpad('1', length(digits), '0');
        end if;
        delete from public.fl_financialyearsetting where company_id = p_company and fvind = r.fvind and ffinid = dst_year;
        insert into public.fl_financialyearsetting (company_id, fmasterid, fvno, fvind, ffinid, fprefix, fsuffix, billwiseadjustment)
        values (p_company, null, start_, r.fvind, dst_year, prefix_, suffix_, coalesce(r.billwiseadjustment, -1));
        n := n + 1;
    end loop;
    return n;
end
$$;
revoke all on function app.copy_numbering(uuid, uuid) from public, anon, authenticated;

create or replace function app.copy_numbering_on_create()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
declare
    source_ uuid;
begin
    if new.is_template then
        return null;
    end if;
    begin
        source_ := nullif(app.platform_setting('numbering_source_company'), '')::uuid;
        if source_ is not null and source_ <> new.id and exists (select 1 from public.companies where id = new.id) then
            perform app.copy_numbering(source_, new.id);
        end if;
    exception when others then
        raise warning 'Numbering of company % not copied: %', new.id, sqlerrm;
    end;
    return null;
end
$$;
revoke all on function app.copy_numbering_on_create() from public, anon, authenticated;

drop trigger if exists companies_copy_numbering on public.companies;
create constraint trigger companies_copy_numbering after insert on public.companies
    deferrable initially deferred for each row execute function app.copy_numbering_on_create();
