-- Voucher registers for the app's report screens (Phase 4):
--   * an optional party: one customer's invoices (Invoice History), one supplier's bills, ...;
--   * the party / account by the voucher type's side - receipts, payments and petty cash keep the party in fcreditacc
--     (app.voucher_definitions.party_is_debit), so their register showed the cash account as the party.

drop function public.report_sales_register(uuid, date, date, boolean);
drop function public.report_voucher_register(uuid, integer, date, date, boolean);

-- One row per voucher of a type: lines summed, the voucher-level net (footer slot 16) and round-off (slot 15) once.
create or replace function public.report_voucher_register(p_company_id uuid, p_voucher_type integer, p_from date, p_to date,
                                                          p_suspended_only boolean default false, p_party integer default null)
returns table (fhid integer, fvoucherno text, fdate date, partyid integer, partyname text, partygstin text, accountid integer,
               accountname text, qty double precision, gross double precision, discount double precision, taxable double precision,
               cgst double precision, sgst double precision, igst double precision, cess double precision,
               roundoff double precision, net double precision, status text)
language plpgsql
stable
set search_path = ''
as $$
declare
    party_is_debit boolean := coalesce((select party_is_debit from app.voucher_definitions where vindex = p_voucher_type), true);
begin
    perform app.require_company(p_company_id);
    return query
    with v as (
        select d.fhid,
               max(d.fvoucherno) as fvoucherno, max(d.fdate) as fdate,
               max(case when d.ffirstrowflag = 0 then case when party_is_debit then d.fdebitacc else d.fcreditacc end end) as partyid,
               max(case when d.ffirstrowflag = 0 then case when party_is_debit then d.fcreditacc else d.fdebitacc end end) as accountid,
               sum(d.fqty) as qty, sum(d.fgross) as gross, sum(s.fdisval) as discount, sum(s.ftaxableval) as taxable,
               sum(s.fcgstval) as cgst, sum(s.fsgstval) as sgst, sum(s.figstval) as igst, sum(s.fcessval) as cess,
               max(d.fsuspendflg) as fsuspendflg
        from public.fl_data d
        left join public.fl_screendata s on s.company_id = d.company_id and s.fscreenid = d.fbid
        where d.company_id = p_company_id and d.fvchindex = p_voucher_type and d.ffirstrowflag in (0, 1)
          and d.fdate between p_from and p_to and d.fsuspendflg = case when p_suspended_only then 1 else 0 end
        group by d.fhid
    )
    select v.fhid, v.fvoucherno::text, v.fdate, v.partyid, pa.fname::text, pa.fgstin::text, v.accountid, ac.fname::text,
           v.qty, v.gross, v.discount, v.taxable, v.cgst, v.sgst, v.igst, v.cess,
           coalesce(f.fscreenvalue15, 0), coalesce(f.fscreenvalue16, 0),
           case v.fsuspendflg when 0 then 'Approved' when 1 then 'Suspended' end
    from v
    left join public.fl_screenfooter f on f.company_id = p_company_id and f.fscreenid = v.fhid
    left join public.fl_customermaster pa on pa.company_id = p_company_id and pa.fmasterid = v.partyid
    left join public.fl_customermaster ac on ac.company_id = p_company_id and ac.fmasterid = v.accountid
    where p_party is null or v.partyid = p_party
    order by v.fdate, app.vno_sort_key(v.fvoucherno), v.fhid;
end
$$;

-- Sales Invoice (3000) register.
create or replace function public.report_sales_register(p_company_id uuid, p_from date, p_to date, p_suspended_only boolean default false,
                                                        p_party integer default null)
returns table (fhid integer, fvoucherno text, fdate date, partyid integer, partyname text, partygstin text, accountid integer,
               accountname text, qty double precision, gross double precision, discount double precision, taxable double precision,
               cgst double precision, sgst double precision, igst double precision, cess double precision,
               roundoff double precision, net double precision, status text)
language sql
stable
set search_path = ''
as $$
    select * from public.report_voucher_register(p_company_id, 3000, p_from, p_to, p_suspended_only, p_party)
$$;

revoke all on function public.report_voucher_register(uuid, integer, date, date, boolean, integer),
    public.report_sales_register(uuid, date, date, boolean, integer) from public, anon;
grant execute on function public.report_voucher_register(uuid, integer, date, date, boolean, integer),
    public.report_sales_register(uuid, date, date, boolean, integer) to authenticated;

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
