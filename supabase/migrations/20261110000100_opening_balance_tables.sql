-- Opening Balance (4201) could not be saved: save_voucher writes each voucher type's custom header and extra body
-- (fl_customheader<type>, fl_extrabody<type>), and the companies loaded from the desktop had none for 4201. Both are
-- created as the Journal's (3901): same columns, per-company ids, tenant table, row security.

create table public.fl_customheader4201 (
    company_id uuid not null default app.current_company_id() references public.companies (id) on delete cascade,
    fcustomid integer not null,
    fcustom1 text not null,
    fcustom2 text not null,
    fcustom3 text not null,
    fcustom4 text not null,
    fcustom5 text not null,
    fcustom6 text not null,
    fcustom7 text not null,
    fcustom8 text not null,
    fcustom9 text not null,
    fcustom10 text not null,
    fcustom11 text not null,
    fcustom12 text not null,
    fcustom13 text not null,
    fcustom14 text not null,
    fcustom15 text not null,
    fcustom16 text not null,
    fcustom17 text not null,
    fcustom18 text not null,
    fcustom19 text not null,
    fcustom20 text not null,
    fcustom21 text not null,
    fcustom22 text not null,
    fcustom23 text not null,
    fcustom24 text not null,
    fcustom25 text not null,
    fcustom26 text not null,
    fcustom27 text not null,
    fcustom28 text not null,
    fcustom29 text not null,
    fcustom30 text not null,
    constraint fl_customheader4201_pkey primary key (company_id, fcustomid)
);
create trigger fl_customheader4201_id before insert on public.fl_customheader4201 for each row execute function app.assign_company_id_seq('fcustomid');

create table public.fl_extrabody4201 (
    company_id uuid not null default app.current_company_id() references public.companies (id) on delete cascade,
    feid integer not null,
    fextra1 text not null,
    fextra2 text not null,
    fextra3 text not null,
    fextra4 text not null,
    fextra5 text not null,
    fextra6 text not null,
    fextra7 text not null,
    fextra8 text not null,
    fextra9 text not null,
    fextra10 text not null,
    fextra11 text not null,
    fextra12 text not null,
    fextra13 text not null,
    fextra14 text not null,
    fextra15 text not null,
    constraint fl_extrabody4201_pkey primary key (company_id, feid)
);
create trigger fl_extrabody4201_id before insert on public.fl_extrabody4201 for each row execute function app.assign_company_id_seq('feid');

insert into app.tenant_tables (table_name, kind) values ('fl_customheader4201', 'transaction'), ('fl_extrabody4201', 'transaction') on conflict do nothing;

alter table public.fl_customheader4201 enable row level security;
revoke all on public.fl_customheader4201 from anon, authenticated;
grant select, insert, update, delete on public.fl_customheader4201 to authenticated;
create policy fl_customheader4201_select on public.fl_customheader4201 for select to authenticated using (company_id = (select app.current_company_id()));
create policy fl_customheader4201_insert on public.fl_customheader4201 for insert to authenticated with check (company_id = (select app.current_company_id()));
create policy fl_customheader4201_update on public.fl_customheader4201 for update to authenticated using (company_id = (select app.current_company_id())) with check (company_id = (select app.current_company_id()));
create policy fl_customheader4201_delete on public.fl_customheader4201 for delete to authenticated using (company_id = (select app.current_company_id()));

alter table public.fl_extrabody4201 enable row level security;
revoke all on public.fl_extrabody4201 from anon, authenticated;
grant select, insert, update, delete on public.fl_extrabody4201 to authenticated;
create policy fl_extrabody4201_select on public.fl_extrabody4201 for select to authenticated using (company_id = (select app.current_company_id()));
create policy fl_extrabody4201_insert on public.fl_extrabody4201 for insert to authenticated with check (company_id = (select app.current_company_id()));
create policy fl_extrabody4201_update on public.fl_extrabody4201 for update to authenticated using (company_id = (select app.current_company_id())) with check (company_id = (select app.current_company_id()));
create policy fl_extrabody4201_delete on public.fl_extrabody4201 for delete to authenticated using (company_id = (select app.current_company_id()));

-- app.insert_row's column templates now include the two tables.
select app.refresh_zero_rows();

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
