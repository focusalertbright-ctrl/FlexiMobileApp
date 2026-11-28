-- The legacy flview_* views (all 50 of a company database), in PostgreSQL.
--
-- Every view: security_invoker (it runs with the caller's rights, so the tables' RLS applies to it), a company_id
-- column (the app filters on it as well), and every lookup joined on company_id as well as the id, so a view can
-- never combine rows of two companies even when read with RLS bypassed (service_role).
-- Output columns are the legacy names lower-cased (Name -> name, mid, GrpChk -> grpchk, InvoiceNo -> invoiceno);
-- "Remainder Date" / "Periodic Date" become remainder_date / periodic_date. Dates shown as text keep the legacy
-- dd/MM/yyyy (SQL Server style 103). flview_GetCompanyDetails no longer returns the company password columns.

create view public.flview_accountmaster with (security_invoker = true) as
select m.company_id, m.fname as name, m.fcode as code, ty.fname as type, m.fgrpid as grpid,
       case hd.fstatus when 1 then 'Active' when 0 then 'Inactive' end as status, to_char(hd.fcreationtime, 'DD/MM/YYYY') as createdon,
       m.fmasterid as mid, m.fseqid as seqid, m.fisgrp as grpchk, m.faccountype as acctype, m.fdefaultacc as defacc, g.fname as accountgroup
from public.fl_customermaster m
join public.fl_customerheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
left join public.fl_accountype ty on ty.company_id = m.company_id and ty.fmasterid = m.faccountype
left join public.fl_customermaster g on g.company_id = m.company_id and g.fmasterid = m.fgrpid;

create view public.flview_costcentermaster with (security_invoker = true) as
select m.company_id, m.fname as name, m.fcode as code, ty.fname as type, m.fgrpid as grpid,
       case hd.fstatus when 1 then 'Active' when 0 then 'Inactive' end as status, to_char(hd.fcreationtime, 'DD/MM/YYYY') as createdon,
       m.fmasterid as mid, m.fseqid as seqid, m.fisgrp as grpchk, m.faccountype as acctype, m.fdefaultacc as defacc, g.fname as accountgroup
from public.fl_costcentermaster m
join public.fl_costcenterheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
left join public.fl_accountype ty on ty.company_id = m.company_id and ty.fmasterid = m.faccountype
left join public.fl_costcentermaster g on g.company_id = m.company_id and g.fmasterid = m.fgrpid;

create view public.flview_shiptomaster with (security_invoker = true) as
select m.company_id, m.fname as name, m.fcode as code, ty.fname as type, m.fgrpid as grpid,
       case hd.fstatus when 1 then 'Active' when 0 then 'Inactive' end as status, to_char(hd.fcreationtime, 'DD/MM/YYYY') as createdon,
       m.fmasterid as mid, m.fseqid as seqid, m.fisgrp as grpchk, m.faccountype as acctype, m.fdefaultacc as defacc, g.fname as accountgroup
from public.fl_shiptomaster m
join public.fl_shiptoheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
left join public.fl_accountype ty on ty.company_id = m.company_id and ty.fmasterid = m.faccountype
left join public.fl_shiptomaster g on g.company_id = m.company_id and g.fmasterid = m.fgrpid;

create view public.flview_warehousemaster with (security_invoker = true) as
select m.company_id, m.fname as name, m.fcode as code, ty.fname as type, m.fgrpid as grpid,
       case hd.fstatus when 1 then 'Active' when 0 then 'Inactive' end as status, to_char(hd.fcreationtime, 'DD/MM/YYYY') as createdon,
       m.fmasterid as mid, m.fseqid as seqid, m.fisgrp as grpchk, m.faccountype as acctype, m.fdefaultacc as defacc, g.fname as accountgroup
from public.fl_warehouse m
join public.fl_warehouseheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
left join public.fl_accountype ty on ty.company_id = m.company_id and ty.fmasterid = m.faccountype
left join public.fl_warehouse g on g.company_id = m.company_id and g.fmasterid = m.fgrpid;

create view public.flview_productmaster with (security_invoker = true) as
select m.company_id, m.fname as name, m.fbarcode as barcode, m.fbarcode2 as barcode2, m.fcode as code, ty.fname as type, m.fgrpid as grpid,
       case hd.fstatus when 1 then 'Active' when 0 then 'Inactive' end as status, to_char(hd.fcreationtime, 'DD/MM/YYYY') as createdon,
       m.fmasterid as mid, m.fseqid as seqid, m.fisgrp as grpchk, m.faccountype as acctype, m.fdefaultacc as defacc, g.fname as productgroup
from public.fl_productmaster m
join public.fl_productheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
left join public.fl_productype ty on ty.company_id = m.company_id and ty.fmasterid = m.faccountype
left join public.fl_productmaster g on g.company_id = m.company_id and g.fmasterid = m.fgrpid;

create view public.flview_accountgroupsearch with (security_invoker = true) as
select m.company_id, m.fname as name, m.fmasterid as id, m.fcode as code
from public.fl_customermaster m join public.fl_customerheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
where (hd.fstatus <> 0 and m.fisgrp = 1) or m.fmasterid = 0;

create view public.flview_costcentergroupsearch with (security_invoker = true) as
select m.company_id, m.fname as name, m.fmasterid as id, m.fcode as code
from public.fl_costcentermaster m join public.fl_costcenterheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
where (hd.fstatus <> 0 and m.fisgrp = 1) or m.fmasterid = 0;

create view public.flview_productgroupsearch with (security_invoker = true) as
select m.company_id, m.fname as name, m.fmasterid as id, m.fcode as code
from public.fl_productmaster m join public.fl_productheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
where (hd.fstatus <> 0 and m.fisgrp = 1) or m.fmasterid = 0;

create view public.flview_shiptogroupsearch with (security_invoker = true) as
select m.company_id, m.fname as name, m.fmasterid as id, m.fcode as code
from public.fl_shiptomaster m join public.fl_shiptoheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
where (hd.fstatus <> 0 and m.fisgrp = 1) or m.fmasterid = 0;

create view public.flview_warehousegroupsearch with (security_invoker = true) as
select m.company_id, m.fname as name, m.fmasterid as id, m.fcode as code
from public.fl_warehouse m join public.fl_warehouseheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
where (hd.fstatus <> 0 and m.fisgrp = 1) or m.fmasterid = 0;

-- Every row, then again under each group above it (as the legacy recursive view); a loop in the tree stops instead of failing.
create view public.flview_accountchaingroup with (security_invoker = true) as
with recursive cte as (
    select company_id, fmasterid, fgrpid, fname, fseqid from public.fl_customermaster
    union all
    select i.company_id, i.fmasterid, i.fgrpid, i.fname, i.fseqid
    from public.fl_customermaster i join cte c on c.company_id = i.company_id and c.fmasterid = i.fgrpid
) cycle company_id, fmasterid set is_cycle using path
select company_id, fmasterid, fgrpid, fname, fseqid from cte where not is_cycle;

-- Every row, then again under each group above it (as the legacy recursive view); a loop in the tree stops instead of failing.
create view public.flview_costcenterchaingroup with (security_invoker = true) as
with recursive cte as (
    select company_id, fmasterid, fgrpid, fname, fseqid from public.fl_costcentermaster
    union all
    select i.company_id, i.fmasterid, i.fgrpid, i.fname, i.fseqid
    from public.fl_costcentermaster i join cte c on c.company_id = i.company_id and c.fmasterid = i.fgrpid
) cycle company_id, fmasterid set is_cycle using path
select company_id, fmasterid, fgrpid, fname, fseqid from cte where not is_cycle;

-- Every row, then again under each group above it (as the legacy recursive view); a loop in the tree stops instead of failing.
create view public.flview_productchaingroup with (security_invoker = true) as
with recursive cte as (
    select company_id, fmasterid, fgrpid, fname, fseqid from public.fl_productmaster
    union all
    select i.company_id, i.fmasterid, i.fgrpid, i.fname, i.fseqid
    from public.fl_productmaster i join cte c on c.company_id = i.company_id and c.fmasterid = i.fgrpid
) cycle company_id, fmasterid set is_cycle using path
select company_id, fmasterid, fgrpid, fname, fseqid from cte where not is_cycle;

-- Every row, then again under each group above it (as the legacy recursive view); a loop in the tree stops instead of failing.
create view public.flview_shiptochaingroup with (security_invoker = true) as
with recursive cte as (
    select company_id, fmasterid, fgrpid, fname, fseqid from public.fl_shiptomaster
    union all
    select i.company_id, i.fmasterid, i.fgrpid, i.fname, i.fseqid
    from public.fl_shiptomaster i join cte c on c.company_id = i.company_id and c.fmasterid = i.fgrpid
) cycle company_id, fmasterid set is_cycle using path
select company_id, fmasterid, fgrpid, fname, fseqid from cte where not is_cycle;

-- Every row, then again under each group above it (as the legacy recursive view); a loop in the tree stops instead of failing.
create view public.flview_warehousechaingroup with (security_invoker = true) as
with recursive cte as (
    select company_id, fmasterid, fgrpid, fname, fseqid from public.fl_warehouse
    union all
    select i.company_id, i.fmasterid, i.fgrpid, i.fname, i.fseqid
    from public.fl_warehouse i join cte c on c.company_id = i.company_id and c.fmasterid = i.fgrpid
) cycle company_id, fmasterid set is_cycle using path
select company_id, fmasterid, fgrpid, fname, fseqid from cte where not is_cycle;

create view public.flview_accountypesearch with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code from public.fl_accountype where fstatus <> 0;

create view public.flview_businesstypemastersearch with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code from public.fl_businesstype where fstatus <> 0;

create view public.flview_citymastersearch with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code from public.fl_city where fstatus <> 0;

create view public.flview_countrymastersearch with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code from public.fl_country where fstatus <> 0;

create view public.flview_financialyearmastersearch with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code from public.fl_finacialyear where fstatus <> 0;

create view public.flview_paymentterms with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code from public.fl_paymentterms where fstatus <> 0;

create view public.flview_productcategorysearch with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code from public.fl_productcategory where fstatus <> 0;

create view public.flview_productvaluationmethodsearch with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code from public.fl_productvaluationmethod where fstatus <> 0;

create view public.flview_productypesearch with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code from public.fl_productype where fstatus <> 0;

create view public.flview_statemastersearch with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code from public.fl_state where fstatus <> 0;

create view public.flview_taxpayermastersearch with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code from public.fl_taxpayer where fstatus <> 0;

create view public.flview_area with (security_invoker = true) as
select company_id, fname as name, fcode as code, fprintname as printname, faddress as address, fpin as pin, fmasterid as id from public.fl_area;

create view public.flview_bankmaster with (security_invoker = true) as
select company_id, fname as name, faccno as accno, fifsccode as ifsccode, fbkname as bankname, fbkbranch as bankbranch, fmasterid as id from public.fl_bankmaster;

create view public.flview_currencymaster with (security_invoker = true) as
select company_id, currname as name, currcode as code, currsymbol as symbol, change, faccdecimal as accdecimal, fconvrate as convrate, currid as id
from public.fl_currency where currid <> 0;

create view public.flview_emailtemplate with (security_invoker = true) as
select company_id, fname as name, fvindex as vouchertype, fsubject as subject, ftoemail as toemail, faction as actions, fmasterid as id
from public.fl_emailtemplate where fmasterid <> 0;

create view public.flview_financemaster with (security_invoker = true) as
select company_id, fname as financialyearname, fcode as financialyear, to_char(fstdate, 'DD/MM/YYYY') as startdate, to_char(fenddt, 'DD/MM/YYYY') as enddate,
       case fstatus when 1 then 'Active' when 0 then 'Inactive' end as status, to_char(fcreationtime, 'DD/MM/YYYY') as createdon, fmasterid as mid, fseqid as seqid
from public.fl_finacialyear where fmasterid <> 0;

create view public.flview_financemastersearchlist with (security_invoker = true) as
select company_id, fname as financialyearname, fcode as financialyear, to_char(fstdate, 'DD/MM/YYYY') as startdate, to_char(fenddt, 'DD/MM/YYYY') as enddate,
       case fstatus when 1 then 'Active' when 0 then 'Inactive' end as status, to_char(fcreationtime, 'DD/MM/YYYY') as createdon, fmasterid as mid, fseqid as seqid
from public.fl_finacialyear where fstatus = 1 and fmasterid <> 0;

create view public.flview_getcompanydetails with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code, fcompanyaddress as address, ffyear as financialyear, fcity as city, fpin as pin,
       fstate as state, fcountry as country, fgstin as gst, fgstindate as registerdate, fturnover as turnover, fpan as pan, ftaxpayertype as taxpayer,
       fbusinesstype as businesstype, femail as email, fextn as extn, fphone as phone, fcountrycode as countrycode, fmobile as mobile,
       fwebsite as website, fuser as userr, fstatus as statuss
from public.fl_companydetails;

create view public.flview_invoicereport with (security_invoker = true) as
select h.company_id, to_char(d.fdate, 'DD/MM/YYYY') as date, d.fdate as dt, h.vno,
       (select c.fname from public.fl_customermaster c where c.company_id = h.company_id
           and c.fmasterid = max(case when d.ffirstrowflag = 0 then d.fdebitacc else 0 end)) as customer,
       (select c.fname from public.fl_customermaster c where c.company_id = h.company_id
           and c.fmasterid = max(case when d.ffirstrowflag = 0 then d.fcreditacc else 0 end)) as salesaccount,
       sum(d.fqty) as qty, sum(d.fgross) as gross, sum(s.fcgstval) as cgst, sum(s.fsgstval) as sgst, sum(s.figstval) as igst,
       abs(sum(case when d.ffirstrowflag = 0 then h.finvoicetot else 0 end)) as total, h.vind, h.ffinid
from public.fl_header h
join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid
join public.fl_screendata s on s.company_id = d.company_id and s.fscreenid = d.fbid
where d.ffirstrowflag <> 2
group by h.company_id, d.fdate, h.vno, h.vind, h.ffinid;

create view public.flview_link0 with (security_invoker = true) as
select d.company_id, d.fbid as bid, d.fprodid as product, d.fvchindex as vindex, d.fvoucherno as voucherno, d.ffinid, d.fdate, d.fqty as quantity,
       d.flink, d.flink1, d.flink2, d.flink3, d.flink4, d.flink5, d.flink6, d.flink7, d.flink8, d.flink9, d.fduedate, d.frate, d.fgross,
       d.fcostcenter, d.fdebitacc, d.fwarehouse, s.fdisper, s.fpackingper, s.ffreightper, s.fcgstper, s.fsgstper, s.figstper, d.ftax, d.funit
from public.fl_data d join public.fl_screendata s on s.company_id = d.company_id and s.fscreenid = d.fbid;

create view public.flview_logindetails with (security_invoker = true) as
select l.company_id, l.fuserid as userid, l.fusername as username, l.froleid as roleid, r.frolename as rolename, l.fsystemname as systemname,
       l.fstatus, to_char(l.flogintime, 'DD/MM/YYYY FMHH12:MI:SS AM') as logintime, l.floginmode as loginmode
from public.fl_logindetails l left join public.fl_role r on r.company_id = l.company_id and r.froleid = l.froleid;

create view public.flview_productpricebook with (security_invoker = true) as
select company_id, fname as name, fcode as code, fprintname as printdescription, fmasterid as id from public.fl_productpricebook;

create view public.flview_remainders with (security_invoker = true) as
select company_id, fname as name, fdescription as description, to_char(fremainderdate, 'DD/MM/YYYY') as remainder_date,
       to_char(fperiodicremainderdate, 'DD/MM/YYYY') as periodic_date, fflags as flags, fmasterid as id
from public.fl_remainder where fmasterid <> 0;

create view public.flview_role with (security_invoker = true) as
select company_id, froleid as id, frolename as name, rights from public.fl_role;

create view public.flview_salesman with (security_invoker = true) as
select company_id, fname as name, fcode as code, fprintname as printname, fcountercode as countercode, fmobile as mobile, fextn as extn,
       falterphone as alterphone, fmail as mail, faddress as address, farea as area, fpincode as pincode, fcity as city, fstate as state,
       fcountry as country, fmasterid as id
from public.fl_sales;

create view public.flview_shiptosearch with (security_invoker = true) as
select m.company_id, m.fname as name, m.fmasterid as id, m.fcode as code
from public.fl_shiptomaster m join public.fl_shiptoheader hd on hd.company_id = m.company_id and hd.fheaderid = m.fheaderid
where hd.fstatus <> 0;

create view public.flview_snotracking with (security_invoker = true) as
select company_id, fserialno as serialno, faliasno as aliasno, fvoucherno, fvoucherdate, fvoucherinfo, fserialid as serialid, fproductid, fwarid,
       fcostid, fquantity, fstype, foth1, foth2, foth3, foth4, foth5, fvindex
from public.fl_snotracking where fserialid <> 0;

create view public.flview_stockvalue with (security_invoker = true) as
select company_id, fvoucherno, ffinid, fprodid as product, fdate as date, fwarehouse, finvupdate, fsuspendflg, fvchindex, fpostqty as postqty
from public.fl_data;

create view public.flview_taxmaster with (security_invoker = true) as
select company_id, fname as name, fcode as code,
       case when fcgst = 0 then '' else fcgst::text end as cgst, case when fsgst = 0 then '' else fsgst::text end as sgst,
       case when figst = 0 then '' else figst::text end as igst, case when fcess = 0 then '' else fcess::text end as cess, fmasterid as id
from public.fl_taxmaster;

-- UNPIVOT: one row per filled unit slot of the product (NULL slots are left out, as UNPIVOT does).
create view public.flview_unitlist with (security_invoker = true) as
select u.company_id, u.fproductid as productid, v.name, v.unit, coalesce(m.fname, '') as unitmastername
from public.fl_unitconversion u
cross join lateral (values ('funit1', u.funit1), ('funit2', u.funit2), ('funit3', u.funit3),
                           ('funit4', u.funit4), ('funit5', u.funit5), ('funit6', u.funit6)) v (name, unit)
left join public.fl_unitsmaster m on m.company_id = u.company_id and m.fmasterid = v.unit
where v.unit is not null;

create view public.flview_unitsmaster with (security_invoker = true) as
select company_id, fname as name, fmasterid as id, fcode as code from public.fl_unitsmaster;

create view public.flview_usermaster with (security_invoker = true) as
select company_id, fname as name, email, mobile, phone, fmasterid as id from public.fl_user where fmasterid <> 0;

create view public.flview_voucherno with (security_invoker = true) as
select h.company_id, h.hid, h.vno as voucherno, d.ffinid, d.fvchindex, to_char(d.fdate, 'DD/MM/YYYY') as date,
       da.fname as customer, ca.fname as salesaccount, d.fdebitacc as customerid, d.fcreditacc as accountid,
       d.ffirstrowflag as firstrowflag, d.fcostcenter as fcostcenterid
from public.fl_header h
join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid
left join public.fl_customermaster da on da.company_id = d.company_id and da.fmasterid = d.fdebitacc
left join public.fl_customermaster ca on ca.company_id = d.company_id and ca.fmasterid = d.fcreditacc;

create view public.flview_datareport with (security_invoker = true) as
select f.company_id as company_id,
    d.fvoucherno as invoiceno,
    to_char(d.fdate, 'DD/MM/YYYY') as date,
    da.fname as fdebitacc,
    d.fdebitacc as fdebitacc1,
    da.faddress as fdebitaccaddress,
    dacity.fname as fdebitacccity,
    da.fpincode as fdebitaccpincode,
    da.fmobile as fdebitaccmobile,
    dastate.fname as fdebitaccstate,
    (select x.fscreenid from public.fl_screendata x where x.company_id = d.company_id and x.fscreenid = d.fscreenid) as dscreenid,
    p.fname as fprodid,
    d.fprodid as fprodid1,
    d.ffirstrowflag as firstrowflg,
    case d.fsuspendflg when 0 then 'Approved' when 1 then 'Suspended' when 2 then '2' when 3 then 'transaction import' else 'unknown' end as suspendflg,
    tx.fname as ftax,
    un.fname as funit,
    d.fqty,
    d.fpostqty,
    d.frate,
    d.fgross,
    s.fdisper,
    s.fdisval,
    s.fdisvalueper,
    s.fdisvalueval,
    s.fpackingper,
    s.fpackingval,
    s.ffreightper,
    s.ffrieightval,
    s.fbeforetaxper0,
    s.fbeforetaxval0,
    s.fbeforetaxper1,
    s.fbeforetaxval1,
    s.fbeforetaxper2,
    s.fbeforetaxval2,
    s.fbeforetaxper3,
    s.fbeforetaxval3,
    s.fbeforetaxper4,
    s.fbeforetaxval4,
    s.fbeforetaxper5,
    s.fbeforetaxval5,
    s.fbeforetaxper6,
    s.fbeforetaxval6,
    s.fbeforetaxper7,
    s.fbeforetaxval7,
    s.fbeforetaxper8,
    s.fbeforetaxval8,
    s.fbeforetaxper9,
    s.fbeforetaxval9,
    s.fbeforetaxper10,
    s.fbeforetaxval10,
    s.fbeforetaxper11,
    s.fbeforetaxval11,
    s.fbeforetaxper12,
    s.fbeforetaxval12,
    s.fbeforetaxper13,
    s.fbeforetaxval13,
    s.fbeforetaxper14,
    s.fbeforetaxval14,
    s.fbeforetaxper15,
    s.fbeforetaxval15,
    s.fbeforetaxper16,
    s.fbeforetaxval16,
    s.fbeforetaxper17,
    s.fbeforetaxval17,
    s.fbeforetaxper18,
    s.fbeforetaxval18,
    s.fbeforetaxper19,
    s.fbeforetaxval19,
    s.fbeforetaxper20,
    s.fbeforetaxval20,
    s.ftaxableper,
    s.ftaxableval,
    s.fcgstper,
    s.fcgstval,
    s.fsgstper,
    s.fsgstval,
    s.figstper,
    s.figstval,
    s.fcessper,
    s.fcessval,
    s.ftaxper1,
    s.ftaxval1,
    s.ftaxper2,
    s.ftaxval2,
    s.ftaxper3,
    s.ftaxval3,
    s.ftaxper4,
    s.ftaxval4,
    s.ftaxper5,
    s.ftaxval5,
    s.ftaxper6,
    s.ftaxval6,
    s.ftaxper7,
    s.ftaxval7,
    s.ftaxper8,
    s.ftaxval8,
    s.ftaxper9,
    s.ftaxval9,
    s.ftaxper10,
    s.ftaxval10,
    s.faftertaxper1,
    s.faftertaxval1,
    s.faftertaxper2,
    s.faftertaxval2,
    s.faftertaxper3,
    s.faftertaxval3,
    s.faftertaxper4,
    s.faftertaxval4,
    s.faftertaxper5,
    s.faftertaxval5,
    s.faftertaxper6,
    s.faftertaxval6,
    s.faftertaxper7,
    s.faftertaxval7,
    s.faftertaxper8,
    s.faftertaxval8,
    s.faftertaxper9,
    s.faftertaxval9,
    s.faftertaxper10,
    s.faftertaxval10,
    s.faftertaxper11,
    s.faftertaxval11,
    s.faftertaxper12,
    s.faftertaxval12,
    s.faftertaxper13,
    s.faftertaxval13,
    s.faftertaxper14,
    s.faftertaxval14,
    s.faftertaxper15,
    s.faftertaxval15,
    s.fnettotalper,
    s.fnettotalval,
    da.fgstin as fdebitaccgstin,
    ca.fname as fcreditacc,
    d.fcreditacc as fcreditacc1,
    ca.faddress as fcreditaccaddress,
    cacity.fname as fcreditacccity,
    ca.fpincode as fcreditaccpincode,
    ca.fmobile as fcreditaccmobile,
    castate.fname as fcreditaccstate,
    ca.fgstin as fcreditaccgstin,
    st.fname as fshipto,
    st.faddress as fshiptoaddress,
    st.fgstin as fshiptogstin,
    ststate.fname as fshiptostate,
    stcity.fname as fshiptocity,
    st.fmobile as fshiptomobile,
    p.fhsncode as fhsncode,
    p.fprintname as fdesc,
    f.fscreenper0,
    f.fscreenvalue0,
    f.fscreenper1,
    f.fscreenvalue1,
    f.fscreenper2,
    f.fscreenvalue2,
    f.fscreenper3,
    f.fscreenvalue3,
    f.fscreenper4,
    f.fscreenvalue4,
    f.fscreenper5,
    f.fscreenvalue5,
    f.fscreenper6,
    f.fscreenvalue6,
    f.fscreenper7,
    f.fscreenvalue7,
    f.fscreenper8,
    f.fscreenvalue8,
    f.fscreenper9,
    f.fscreenvalue9,
    f.fscreenper10,
    f.fscreenvalue10,
    f.fscreenper11,
    f.fscreenvalue11,
    f.fscreenper12,
    f.fscreenvalue12,
    f.fscreenper13,
    f.fscreenvalue13,
    f.fscreenper14,
    f.fscreenvalue14,
    f.fscreenper15,
    f.fscreenvalue15,
    f.fscreenper16,
    f.fscreenvalue16,
    cur.currname as fcurrencyname,
    cur.change as fcurrencychange,
    cur.faccdecimal as fcurrencyaccdecimal,
    to_char(d.fduedate, 'DD/MM/YYYY') as fduedate,
    pb.fname as fpricebookid,
    cc.fname as fcostcenter,
    d.fcostcenter as fcostcenter1,
    wh.fname as fwarehouse,
    d.fwarehouse as fwarehouse1,
    pt.fname as fpaymentterms,
    d.fconv,
    bu.fname as fbaseunit,
    d.fmrp,
    d.fbid,
    d.ffinid,
    d.fvchindex,
    d.fhid,
    d.fdebitamount,
    d.fcreditamount,
    h.fcustomerorderno
from public.fl_header h
    join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid
    join public.fl_screendata s on s.company_id = d.company_id and s.fscreenid = d.fbid
    right join public.fl_screenfooter f on f.company_id = h.company_id and f.fscreenid = h.hid
    left join public.fl_customermaster da on da.company_id = f.company_id and da.fmasterid = d.fdebitacc
    left join public.fl_city dacity on dacity.company_id = f.company_id and dacity.fmasterid = da.fcity
    left join public.fl_state dastate on dastate.company_id = f.company_id and dastate.fmasterid = da.fstate
    left join public.fl_customermaster ca on ca.company_id = f.company_id and ca.fmasterid = d.fcreditacc
    left join public.fl_city cacity on cacity.company_id = f.company_id and cacity.fmasterid = ca.fcity
    left join public.fl_state castate on castate.company_id = f.company_id and castate.fmasterid = ca.fstate
    left join public.fl_shiptomaster st on st.company_id = f.company_id and st.fmasterid = d.fshipto
    left join public.fl_city stcity on stcity.company_id = f.company_id and stcity.fmasterid = st.fcity
    left join public.fl_state ststate on ststate.company_id = f.company_id and ststate.fmasterid = st.fstate
    left join public.fl_productmaster p on p.company_id = f.company_id and p.fmasterid = d.fprodid
    left join public.fl_taxmaster tx on tx.company_id = f.company_id and tx.fmasterid = d.ftax
    left join public.fl_unitsmaster un on un.company_id = f.company_id and un.fmasterid = d.funit
    left join public.fl_unitsmaster bu on bu.company_id = f.company_id and bu.fmasterid = d.fbaseunit
    left join public.fl_currency cur on cur.company_id = f.company_id and cur.currid = h.fcurrency
    left join public.fl_productpricebook pb on pb.company_id = f.company_id and pb.fmasterid = d.fpricebookid
    left join public.fl_costcentermaster cc on cc.company_id = f.company_id and cc.fmasterid = d.fcostcenter
    left join public.fl_warehouse wh on wh.company_id = f.company_id and wh.fmasterid = d.fwarehouse
    left join public.fl_paymentterms pt on pt.company_id = f.company_id and pt.fmasterid = d.fpaymentterms;

create view public.flview_printsettings with (security_invoker = true) as
select h.company_id as company_id,
    d.fvoucherno as invoiceno,
    to_char(d.fdate, 'DD/MM/YYYY') as date,
    da.fname as fdebitacc,
    da.faddress as fdebitaccaddress,
    dacity.fname as fdebitacccity,
    da.fpincode as fdebitaccpincode,
    da.fmobile as fdebitaccmobile,
    dastate.fname as fdebitaccstate,
    p.fname as fprodid,
    tx.fname as ftax,
    un.fname as funit,
    d.fqty,
    d.frate,
    d.fgross,
    s.fdisper,
    s.fdisval,
    s.fdisvalueper,
    s.fdisvalueval,
    s.fpackingper,
    s.fpackingval,
    s.ffreightper,
    s.ffrieightval,
    s.fbeforetaxper0,
    s.fbeforetaxval0,
    s.fbeforetaxper1,
    s.fbeforetaxval1,
    s.fbeforetaxper2,
    s.fbeforetaxval2,
    s.fbeforetaxper3,
    s.fbeforetaxval3,
    s.fbeforetaxper4,
    s.fbeforetaxval4,
    s.fbeforetaxper5,
    s.fbeforetaxval5,
    s.fbeforetaxper6,
    s.fbeforetaxval6,
    s.fbeforetaxper7,
    s.fbeforetaxval7,
    s.fbeforetaxper8,
    s.fbeforetaxval8,
    s.fbeforetaxper9,
    s.fbeforetaxval9,
    s.fbeforetaxper10,
    s.fbeforetaxval10,
    s.fbeforetaxper11,
    s.fbeforetaxval11,
    s.fbeforetaxper12,
    s.fbeforetaxval12,
    s.fbeforetaxper13,
    s.fbeforetaxval13,
    s.fbeforetaxper14,
    s.fbeforetaxval14,
    s.fbeforetaxper15,
    s.fbeforetaxval15,
    s.fbeforetaxper16,
    s.fbeforetaxval16,
    s.fbeforetaxper17,
    s.fbeforetaxval17,
    s.fbeforetaxper18,
    s.fbeforetaxval18,
    s.fbeforetaxper19,
    s.fbeforetaxval19,
    s.fbeforetaxper20,
    s.fbeforetaxval20,
    s.ftaxableper,
    s.ftaxableval,
    s.fcgstper,
    s.fcgstval,
    s.fsgstper,
    s.fsgstval,
    s.figstper,
    s.figstval,
    s.fcessper,
    s.fcessval,
    s.ftaxper1,
    s.ftaxval1,
    s.ftaxper2,
    s.ftaxval2,
    s.ftaxper3,
    s.ftaxval3,
    s.ftaxper4,
    s.ftaxval4,
    s.ftaxper5,
    s.ftaxval5,
    s.ftaxper6,
    s.ftaxval6,
    s.ftaxper7,
    s.ftaxval7,
    s.ftaxper8,
    s.ftaxval8,
    s.ftaxper9,
    s.ftaxval9,
    s.ftaxper10,
    s.ftaxval10,
    s.faftertaxper1,
    s.faftertaxval1,
    s.faftertaxper2,
    s.faftertaxval2,
    s.faftertaxper3,
    s.faftertaxval3,
    s.faftertaxper4,
    s.faftertaxval4,
    s.faftertaxper5,
    s.faftertaxval5,
    s.faftertaxper6,
    s.faftertaxval6,
    s.faftertaxper7,
    s.faftertaxval7,
    s.faftertaxper8,
    s.faftertaxval8,
    s.faftertaxper9,
    s.faftertaxval9,
    s.faftertaxper10,
    s.faftertaxval10,
    s.faftertaxper11,
    s.faftertaxval11,
    s.faftertaxper12,
    s.faftertaxval12,
    s.faftertaxper13,
    s.faftertaxval13,
    s.faftertaxper14,
    s.faftertaxval14,
    s.faftertaxper15,
    s.faftertaxval15,
    s.fnettotalper,
    s.fnettotalval,
    da.fgstin as fdebitaccgstin,
    ca.fname as fcreditacc,
    ca.faddress as fcreditaccaddress,
    cacity.fname as fcreditacccity,
    ca.fpincode as fcreditaccpincode,
    ca.fmobile as fcreditaccmobile,
    castate.fname as fcreditaccstate,
    ca.fgstin as fcreditaccgstin,
    st.fname as fshipto,
    st.faddress as fshiptoaddress,
    st.fgstin as fshiptogstin,
    ststate.fname as fshiptostate,
    stcity.fname as fshiptocity,
    st.fmobile as fshiptomobile,
    p.fhsncode as fhsncode,
    p.fprintname as fdesc,
    f.fscreenper0,
    f.fscreenvalue0,
    f.fscreenper1,
    f.fscreenvalue1,
    f.fscreenper2,
    f.fscreenvalue2,
    f.fscreenper3,
    f.fscreenvalue3,
    f.fscreenper4,
    f.fscreenvalue4,
    f.fscreenper5,
    f.fscreenvalue5,
    f.fscreenper6,
    f.fscreenvalue6,
    f.fscreenper7,
    f.fscreenvalue7,
    f.fscreenper8,
    f.fscreenvalue8,
    f.fscreenper9,
    f.fscreenvalue9,
    f.fscreenper10,
    f.fscreenvalue10,
    f.fscreenper11,
    f.fscreenvalue11,
    f.fscreenper12,
    f.fscreenvalue12,
    f.fscreenper13,
    f.fscreenvalue13,
    f.fscreenper14,
    f.fscreenvalue14,
    f.fscreenper15,
    f.fscreenvalue15,
    f.fscreenper16,
    f.fscreenvalue16,
    cur.currname as fcurrencyname,
    cur.change as fcurrencychange,
    cur.faccdecimal as fcurrencyaccdecimal,
    to_char(d.fduedate, 'DD/MM/YYYY') as fduedate,
    pb.fname as fpricebookid,
    cc.fname as fcostcenter,
    wh.fname as fwarehouse,
    pt.fname as fpaymentterms,
    d.fconv,
    bu.fname as fbaseunit,
    d.fmrp,
    us.fname as fuserid,
    ro.frolename as frole,
    h.creationdate,
    h.creationtime,
    h.lasteditdate,
    h.lastedittime,
    h.fcustomerorderno,
    h.fcustomerorderdate,
    d.fbid,
    d.ffinid,
    d.fvchindex,
    dastate.fcode as fdebitaccstatecode,
    ststate.fcode as fshiptocode,
    case when stcity.fmasterid is not null then st.fpincode end as fshiptopincode
from public.fl_header h
    join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid
    join public.fl_screendata s on s.company_id = d.company_id and s.fscreenid = d.fbid
    join public.fl_screenfooter f on f.company_id = h.company_id and f.fscreenid = h.hid
    left join public.fl_customermaster da on da.company_id = h.company_id and da.fmasterid = d.fdebitacc
    left join public.fl_city dacity on dacity.company_id = h.company_id and dacity.fmasterid = da.fcity
    left join public.fl_state dastate on dastate.company_id = h.company_id and dastate.fmasterid = da.fstate
    left join public.fl_customermaster ca on ca.company_id = h.company_id and ca.fmasterid = d.fcreditacc
    left join public.fl_city cacity on cacity.company_id = h.company_id and cacity.fmasterid = ca.fcity
    left join public.fl_state castate on castate.company_id = h.company_id and castate.fmasterid = ca.fstate
    left join public.fl_shiptomaster st on st.company_id = h.company_id and st.fmasterid = d.fshipto
    left join public.fl_city stcity on stcity.company_id = h.company_id and stcity.fmasterid = st.fcity
    left join public.fl_state ststate on ststate.company_id = h.company_id and ststate.fmasterid = st.fstate
    left join public.fl_productmaster p on p.company_id = h.company_id and p.fmasterid = d.fprodid
    left join public.fl_taxmaster tx on tx.company_id = h.company_id and tx.fmasterid = d.ftax
    left join public.fl_unitsmaster un on un.company_id = h.company_id and un.fmasterid = d.funit
    left join public.fl_unitsmaster bu on bu.company_id = h.company_id and bu.fmasterid = d.fbaseunit
    left join public.fl_currency cur on cur.company_id = h.company_id and cur.currid = h.fcurrency
    left join public.fl_productpricebook pb on pb.company_id = h.company_id and pb.fmasterid = d.fpricebookid
    left join public.fl_costcentermaster cc on cc.company_id = h.company_id and cc.fmasterid = d.fcostcenter
    left join public.fl_warehouse wh on wh.company_id = h.company_id and wh.fmasterid = d.fwarehouse
    left join public.fl_paymentterms pt on pt.company_id = h.company_id and pt.fmasterid = d.fpaymentterms
    left join public.fl_user us on us.company_id = h.company_id and us.fmasterid = h.fuserid
    left join public.fl_role ro on ro.company_id = h.company_id and ro.froleid = h.frole;

-- Read-only for signed-in users (Supabase's default privileges would grant every privilege).
do $$
declare v record;
begin
    for v in select table_name from information_schema.views where table_schema = 'public' and table_name like 'flview\_%' loop
        execute format('revoke all on public.%I from anon, authenticated', v.table_name);
        execute format('grant select on public.%I to authenticated', v.table_name);
    end loop;
end
$$;
