-- Sales Order -> Sales Invoice on the phone (Supply Chain Settings flow 2, "Sales Order into Sales Invoice", as the web's
-- VoucherLinkFlows: link column flink1). Turned on in Supply Chain Settings (fl_supplychainsetting, fcol1 = 2, fcol2 = 0),
-- with its rules: Customer Only, Mandatory (every invoice line from an order), Link Cannot Exceed (no more than is
-- pending, plus the tolerance).
--
-- * A Sales Order line gets its own link id (flink1 = MAX + 1, as ICommonFunctions.UpdateSupplyLink); a Sales Invoice
--   line made from it holds that id. What an order line still has pending = its quantity less the invoice lines on it.
-- * fl_salesorderstatus: an order marked Delivered (no stock moves: the user's choice) and closed by hand (what is still
--   pending is no longer offered), both undone by the same buttons.
-- * save_voucher (as 20270123000100_sales_account_per_line.sql): new Sales Orders only while the flow is on; invoices
--   keep their links on edit; an order an invoice is made from cannot be changed; links checked
--   (app.check_sales_order_links).
-- * delete_voucher (as 20261019000100_vouchers.sql): an invoice made from an order may be deleted (its quantity is
--   pending again); an order an invoice is made from may not.
-- * voucher_input (as 20270123000100): each invoice line's link and its order number.
-- * report_sales_orders (each order with its status), sales_order_pending (lines still to invoice),
--   set_sales_order_state (deliver / undeliver / close / reopen), supply_chain_settings / save_supply_chain_settings.

-- ---------------------------------------------------------------- order status (Delivered / Closed)
create table public.fl_salesorderstatus (
    company_id   uuid not null default app.current_company_id() references public.companies (id) on delete cascade,
    fhid         integer not null,
    fdelivered   boolean not null default false,
    fdeliveredon date,
    fclosed      boolean not null default false,
    fclosedon    date,
    fuser        uuid default auth.uid(),
    fupdated     timestamptz not null default now(),
    constraint fl_salesorderstatus_pkey primary key (company_id, fhid)
);
alter table public.fl_salesorderstatus enable row level security;
revoke all on public.fl_salesorderstatus from anon, authenticated;
grant select, insert, update, delete on public.fl_salesorderstatus to authenticated;
create policy fl_salesorderstatus_select on public.fl_salesorderstatus for select to authenticated using (company_id = (select app.current_company_id()));
create policy fl_salesorderstatus_insert on public.fl_salesorderstatus for insert to authenticated with check (company_id = (select app.current_company_id()));
create policy fl_salesorderstatus_update on public.fl_salesorderstatus for update to authenticated
    using (company_id = (select app.current_company_id())) with check (company_id = (select app.current_company_id()));
create policy fl_salesorderstatus_delete on public.fl_salesorderstatus for delete to authenticated using (company_id = (select app.current_company_id()));
insert into app.tenant_tables (table_name, kind) values ('fl_salesorderstatus', 'transaction') on conflict do nothing;
create trigger subscription_guard before insert or update or delete on public.fl_salesorderstatus
    for each statement execute function app.guard_company_write();

-- ---------------------------------------------------------------- helpers
-- Supply Chain Settings' Sales Order into Sales Invoice row (none: never set, so off).
create or replace function app.sales_link_setting(p_company_id uuid)
returns public.fl_supplychainsetting
language sql
stable
set search_path = ''
as $$
    select s.* from public.fl_supplychainsetting s where s.company_id = p_company_id and s.fcol1 = 2 and s.fcol2 = 0 order by s.fmasterid limit 1
$$;

-- A Sales Invoice line is made from one of this Sales Order's lines.
create or replace function app.sales_order_linked(p_company_id uuid, p_hid integer)
returns boolean
language sql
stable
set search_path = ''
as $$
    select exists (select 1 from public.fl_data o join public.fl_data i on i.company_id = o.company_id and i.flink1 = o.flink1
                   where o.company_id = p_company_id and o.fhid = p_hid and o.fvchindex = 3301 and o.flink1 <> 0 and o.fsuspendflg <> 2
                     and i.fvchindex = 3000 and i.fsuspendflg <> 2)
$$;

-- The next link id (the company's highest flink1 + 1), one writer at a time.
create or replace function app.next_sales_link(p_company_id uuid)
returns integer
language plpgsql
set search_path = ''
as $$
begin
    perform pg_advisory_xact_lock(hashtextextended(p_company_id::text || ':flink1', 0));
    return coalesce((select max(flink1) from public.fl_data where company_id = p_company_id), 0) + 1;
end
$$;

-- What each order line (link id) still has pending: its quantity less the Sales Invoice lines on it, leaving out the
-- invoice p_exclude (being edited).
create or replace function app.sales_order_lines(p_company_id uuid, p_exclude integer default 0)
returns table (link integer, hid integer, vno text, fdate date, party integer, product integer, unit integer, tax integer, rate double precision,
               ordered double precision, invoiced double precision, pending double precision, closed boolean, bid integer)
language sql
stable
set search_path = ''
as $$
    select o.flink1, o.fhid, o.fvoucherno::text, o.fdate, o.fdebitacc, o.fprodid, o.funit, o.ftax, o.frate, abs(o.fqty),
           coalesce(x.qty, 0), greatest(abs(o.fqty) - coalesce(x.qty, 0), 0), coalesce(st.fclosed, false), o.fbid
    from public.fl_data o
    left join lateral (select sum(abs(i.fqty)) as qty from public.fl_data i
                       where i.company_id = o.company_id and i.fvchindex = 3000 and i.flink1 = o.flink1 and i.fsuspendflg <> 2
                         and i.fhid <> p_exclude) x on true
    left join public.fl_salesorderstatus st on st.company_id = o.company_id and st.fhid = o.fhid
    where o.company_id = p_company_id and o.fvchindex = 3301 and o.fprodid <> 0 and o.flink1 <> 0 and o.fsuspendflg <> 2
$$;

-- save_voucher's check: new Sales Orders only while the flow is on; each invoice line's order line exists, is the same
-- product, open, of the customer (Customer Only) and not over what is pending (Link Cannot Exceed + tolerance); with
-- Mandatory, every invoice line comes from an order.
create or replace function app.check_sales_order_links(p_company_id uuid, p_type integer, p_hid integer, p_party integer, p_lines jsonb, p_errs jsonb)
returns jsonb
language plpgsql
stable
set search_path = ''
as $$
declare
    s     public.fl_supplychainsetting := app.sales_link_setting(p_company_id);
    on_   boolean := coalesce(s.fenable = 1, false);
    errs  jsonb := p_errs;
    li    integer;
    l     jsonb;
    lk    integer;
    o     record;
    taken double precision;
begin
    if p_type = 3301 then
        if not on_ and p_hid = 0 then
            errs := app.err(errs, 'lines', 'Sales Orders are off: turn on Sales Order into Sales Invoice in Supply Chain Settings.');
        end if;
        return errs;
    end if;
    for li in 0 .. jsonb_array_length(p_lines) - 1 loop
        l := p_lines -> li;
        lk := coalesce((l ->> 'link')::integer, 0);
        if lk = 0 then
            if on_ and s.fmandatory = 1 then
                errs := app.err(errs, format('lines.%s.productId', li), format('Line %s: take it from a Sales Order (Supply Chain Settings: Mandatory).', li + 1));
            end if;
            continue;
        end if;
        if not on_ then
            errs := app.err(errs, format('lines.%s.productId', li), format('Line %s: Sales Order into Sales Invoice is off in Supply Chain Settings.', li + 1));
            continue;
        end if;
        select * into o from app.sales_order_lines(p_company_id, p_hid) x where x.link = lk;
        if o.link is null then
            errs := app.err(errs, format('lines.%s.productId', li), format('Line %s: the Sales Order line it came from is no longer there.', li + 1));
            continue;
        end if;
        if o.product <> (l ->> 'product')::integer then
            errs := app.err(errs, format('lines.%s.productId', li), format('Line %s: the product must be the one ordered on Sales Order %s.', li + 1, o.vno));
        end if;
        if s.fcustomeronly = 1 and o.party <> p_party then
            errs := app.err(errs, format('lines.%s.productId', li), format('Line %s: Sales Order %s is another customer''s (Supply Chain Settings: Customer Only).', li + 1, o.vno));
        end if;
        -- An order closed by hand takes no new invoices (one already on it may still be edited).
        if o.closed and not exists (select 1 from public.fl_data x where x.company_id = p_company_id and x.fhid = p_hid and x.fvchindex = 3000
                                                                     and x.flink1 = lk and x.fsuspendflg <> 2) then
            errs := app.err(errs, format('lines.%s.productId', li), format('Line %s: Sales Order %s is closed.', li + 1, o.vno));
        end if;
        if s.flinkex = 1 then
            select coalesce(sum((e ->> 'qty')::float8), 0) into taken from jsonb_array_elements(p_lines) e where coalesce((e ->> 'link')::integer, 0) = lk;
            if taken > o.pending + coalesce(s.ftolerance, 0) + 1e-9 then
                errs := app.err(errs, format('lines.%s.quantity', li),
                    format('Line %s: only %s pending on Sales Order %s.', li + 1, trim(trailing '.' from to_char(o.pending, 'FM999999999990.999')), o.vno));
            end if;
        end if;
    end loop;
    return errs;
end
$$;

-- ---------------------------------------------------------------- settings
-- Supply Chain Settings on the phone: the Sales Order into Sales Invoice flow and its rules.
create or replace function public.supply_chain_settings(p_company_id uuid)
returns jsonb
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
    s public.fl_supplychainsetting := app.sales_link_setting(c);
begin
    return jsonb_build_object(
        'salesOrders', coalesce(s.fenable = 1, false),
        'customerOnly', coalesce(s.fcustomeronly = 1, true),
        'mandatory', coalesce(s.fmandatory = 1, false),
        'cannotExceed', coalesce(s.flinkex = 1, true),
        'tolerance', coalesce(s.ftolerance, 0),
        'canEdit', app.can_manage_users() or app.has_right(c, 'Transaction Settings', 'view'));
end
$$;

create or replace function public.save_supply_chain_settings(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c   uuid := app.require_company(p_company_id);
    i   jsonb := coalesce(p_input, '{}');
    tol double precision := coalesce((i ->> 'tolerance')::float8, 0);
    id_ integer;
begin
    if not (app.can_manage_users() or app.has_right(c, 'Transaction Settings', 'view')) then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to the Supply Chain Settings.');
    end if;
    if tol < 0 or tol > 1e9 then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('tolerance', 'Enter a tolerance of 0 or more.'));
    end if;
    perform pg_advisory_xact_lock(hashtextextended(c::text || ':supplychain', 0));
    select fmasterid into id_ from public.fl_supplychainsetting where company_id = c and fcol1 = 2 and fcol2 = 0 order by fmasterid limit 1;
    if id_ is null then
        insert into public.fl_supplychainsetting (company_id, fmasterid, fcustomeronly, fcostcenteronly, fwarehouseonly, fdocumenteenable, flinkval, ftolerance,
            fmandatory, flinkex, fenable, fcol1, fcol2, fcol3, fcol4, fcol5, fcol6, fcol7, fcol8, fcol9, fcol10, fproductonly)
        values (c, coalesce((select max(fmasterid) from public.fl_supplychainsetting where company_id = c), 0) + 1, 0, 0, 0, 1, 'fqty', 0,
            0, 0, 0, 2, 0, 0, 0, 0, '', '', '', '', '', 0)
        returning fmasterid into id_;
    end if;
    update public.fl_supplychainsetting set
        fenable = case when coalesce((i ->> 'salesOrders')::boolean, false) then 1 else 0 end,
        fcustomeronly = case when coalesce((i ->> 'customerOnly')::boolean, true) then 1 else 0 end,
        fmandatory = case when coalesce((i ->> 'mandatory')::boolean, false) then 1 else 0 end,
        flinkex = case when coalesce((i ->> 'cannotExceed')::boolean, true) then 1 else 0 end,
        ftolerance = tol, fdocumenteenable = 1, flinkval = 'fqty'
    where company_id = c and fmasterid = id_;
    return jsonb_build_object('ok', true);
end
$$;

-- ---------------------------------------------------------------- reports and actions
-- Each Sales Order of a period: its customer and value, ordered / invoiced / pending quantities, its status (closed by
-- hand, invoiced: nothing pending, part: some invoiced, open), whether it is marked delivered, and its invoices.
create or replace function public.report_sales_orders(p_company_id uuid, p_from date, p_to date)
returns table (hid integer, vno text, fdate date, party integer, customer text, net double precision, ordered double precision,
               invoiced double precision, pending double precision, status text, delivered boolean, delivered_on date, closed_on date, invoices text)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not (app.has_right(c, 'Sales Order', 'view') or app.has_right(c, 'Sales Order', 'add') or app.has_right(c, 'Sales Order Report', 'view')) then
        raise exception 'You don''t have rights to the Sales Orders.' using errcode = '42501';
    end if;
    return query
    with orders as (
        select h.hid, h.vno::text as vno, min(d.fdate) as fdate, max(case when d.ffirstrowflag = 0 then d.fdebitacc end) as party, abs(max(h.finvoicetot)) as net
        from public.fl_header h join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid and d.fvchindex = 3301 and d.fsuspendflg <> 2
        where h.company_id = c and h.vind = 3301
        group by h.hid, h.vno
        having min(d.fdate) between p_from and p_to
    ), q as (
        select l.hid, sum(l.ordered) as ordered, sum(least(l.invoiced, l.ordered)) as invoiced, sum(l.pending) as pending
        from app.sales_order_lines(c) l where l.hid in (select o.hid from orders o) group by l.hid
    )
    select o.hid, o.vno, o.fdate, o.party, coalesce(a.fname, '')::text, o.net, coalesce(q.ordered, 0), coalesce(q.invoiced, 0), coalesce(q.pending, 0),
           case when coalesce(st.fclosed, false) then 'closed' when coalesce(q.pending, 0) <= 1e-9 and coalesce(q.ordered, 0) > 0 then 'invoiced'
                when coalesce(q.invoiced, 0) > 0 then 'part' else 'open' end,
           coalesce(st.fdelivered, false), st.fdeliveredon, case when st.fclosed then st.fclosedon end,
           coalesce((select string_agg(distinct i.fvoucherno, ', ') from public.fl_data i join public.fl_data ol on ol.company_id = i.company_id and ol.flink1 = i.flink1
                     where i.company_id = c and i.fvchindex = 3000 and i.fsuspendflg <> 2 and i.flink1 <> 0
                       and ol.fvchindex = 3301 and ol.fhid = o.hid and ol.fsuspendflg <> 2), '')::text
    from orders o
    left join q on q.hid = o.hid
    left join public.fl_salesorderstatus st on st.company_id = c and st.fhid = o.hid
    left join public.fl_customermaster a on a.company_id = c and a.fmasterid = o.party
    order by o.fdate desc, o.vno desc;
end
$$;

-- Order lines still to invoice: of open orders, a customer's (p_party 0: everyone's) or one order's (p_order), leaving
-- out the invoice being edited (p_exclude: its own lines count as pending again).
create or replace function public.sales_order_pending(p_company_id uuid, p_party integer default 0, p_exclude integer default 0, p_order integer default 0)
returns table (link integer, hid integer, vno text, fdate date, party integer, customer text, product integer, product_name text, unit integer,
               tax integer, rate double precision, ordered double precision, pending double precision, entries jsonb)
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not (app.has_right(c, 'Sales Invoice', 'add') or app.has_right(c, 'Sales Invoice', 'edit') or app.has_right(c, 'Sales Order', 'view')) then
        raise exception 'You don''t have rights to the Sales Orders.' using errcode = '42501';
    end if;
    return query
    select l.link, l.hid, l.vno, l.fdate, l.party, coalesce(a.fname, '')::text, l.product, coalesce(p.fname, '')::text, l.unit, l.tax, l.rate,
           l.ordered, l.pending,
           (select coalesce(jsonb_object_agg(k, (to_jsonb(s) ->> k)::float8), '{}')
            from unnest(array['fdisper', 'fdisvalueper', 'fpackingper', 'ffreightper']) k where coalesce((to_jsonb(s) ->> k)::float8, 0) <> 0)
    from app.sales_order_lines(c, p_exclude) l
    left join public.fl_screendata s on s.company_id = c and s.fscreenid = l.bid
    left join public.fl_customermaster a on a.company_id = c and a.fmasterid = l.party
    left join public.fl_productmaster p on p.company_id = c and p.fmasterid = l.product
    where l.pending > 1e-9 and not l.closed and (p_party = 0 or l.party = p_party) and (p_order = 0 or l.hid = p_order)
    order by l.fdate, l.vno, l.bid;
end
$$;

-- Delivered / not delivered, closed / reopened (the Sales Order Edit right).
create or replace function public.set_sales_order_state(p_company_id uuid, p_hid integer, p_action text)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c     uuid := app.require_company(p_company_id);
    today date;
begin
    if not app.has_right(c, 'Sales Order', 'edit') then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to change Sales Orders.');
    end if;
    if p_action is null or p_action not in ('deliver', 'undeliver', 'close', 'reopen') then
        return jsonb_build_object('ok', false, 'message', 'Unknown action.');
    end if;
    if not exists (select 1 from public.fl_header where company_id = c and hid = p_hid and vind = 3301) then
        return jsonb_build_object('ok', false, 'message', 'Sales Order not found. It may have been deleted.');
    end if;
    select (now() at time zone time_zone)::date into today from public.companies where id = c;
    insert into public.fl_salesorderstatus (company_id, fhid) values (c, p_hid) on conflict do nothing;
    update public.fl_salesorderstatus set
        fdelivered = case p_action when 'deliver' then true when 'undeliver' then false else fdelivered end,
        fdeliveredon = case p_action when 'deliver' then today when 'undeliver' then null else fdeliveredon end,
        fclosed = case p_action when 'close' then true when 'reopen' then false else fclosed end,
        fclosedon = case p_action when 'close' then today when 'reopen' then null else fclosedon end,
        fuser = auth.uid(), fupdated = now()
    where company_id = c and fhid = p_hid;
    return jsonb_build_object('ok', true);
end
$$;

revoke all on function app.sales_link_setting(uuid), app.sales_order_linked(uuid, integer), app.next_sales_link(uuid),
    app.sales_order_lines(uuid, integer), app.check_sales_order_links(uuid, integer, integer, integer, jsonb, jsonb) from public, anon;
grant execute on function app.sales_link_setting(uuid), app.sales_order_linked(uuid, integer), app.next_sales_link(uuid),
    app.sales_order_lines(uuid, integer), app.check_sales_order_links(uuid, integer, integer, integer, jsonb, jsonb) to authenticated;
revoke all on function public.supply_chain_settings(uuid), public.save_supply_chain_settings(uuid, jsonb), public.report_sales_orders(uuid, date, date),
    public.sales_order_pending(uuid, integer, integer, integer), public.set_sales_order_state(uuid, integer, text) from public, anon;
grant execute on function public.supply_chain_settings(uuid), public.save_supply_chain_settings(uuid, jsonb), public.report_sales_orders(uuid, date, date),
    public.sales_order_pending(uuid, integer, integer, integer), public.set_sales_order_state(uuid, integer, text) to authenticated;

-- ---------------------------------------------------------------- save / delete / load
-- As 20270123000100_sales_account_per_line.sql, with the Sales Order links.
create or replace function public.save_voucher(p_company_id uuid, p_type integer, p_input jsonb, p_suspend boolean default false)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c          uuid := app.require_company(p_company_id);
    t          app.voucher_definitions;
    s          jsonb;
    sv         jsonb;
    cols       jsonb;
    i          jsonb := coalesce(p_input, '{}');
    errs       jsonb := '{}';
    now_       timestamp;
    today      date;
    is_edit    boolean;
    v_hid        integer;
    number     text;
    year       integer;
    fy         record;
    stored     record;
    kind       text;
    journal    boolean;
    inventory  boolean;
    account_in_body boolean := false;   -- Transaction Settings fcreditaccview 2: each product line its own account
    line_acc   integer;
    line_body  double precision;
    v_date     date;
    v_due      date;
    party      record;
    party_id   integer;
    account_id integer;
    pos        integer;
    ship_to    integer;
    terms      integer;
    price_book integer;
    cost_center integer;
    warehouse  integer;
    currency   integer;
    update_stock boolean;
    update_finance boolean;
    order_no   text;
    order_date date;
    company_state integer;
    inter_state boolean;
    allowed_parties integer[];
    allowed_accounts integer[];
    lines      jsonb := '[]';      -- the calculated lines: {product, unit, conv, qty, tax, values, net, description, extras, account, journalAmount}
    l          jsonb;
    li         integer;
    prod       record;
    unit       record;
    tax        record;
    entries    jsonb;
    calc       jsonb;
    user_entries text[];
    footer     jsonb := '[]';
    fi         jsonb;
    raw        text;
    fval       double precision;
    footer_to_net double precision := 0;
    auto_roff  boolean;
    total      double precision := 0;
    body       double precision;
    roundoff   double precision;
    net        double precision;
    taxable    double precision := 0;
    bill_wise  boolean := false;
    journal_bill jsonb;
    bill_party integer;
    bill_side  integer;
    adjustments jsonb := '[]';
    a          jsonb;
    ob         record;
    remainder  double precision;
    keep_ref   bigint;
    line_bills jsonb := '[]';   -- Journal / Opening Balance: the other customer / supplier lines' bills {bid, account, side, amount}
    old_refs   jsonb := '{}';   -- Journal / Opening Balance edit: each account's bill number, kept
    lb         jsonb;
    lref       bigint;
    ref_type   integer;
    old_bids   integer[] := '{}';
    old_keys   jsonb := '[]';
    sent_whatsapp integer := 0;
    sent_email integer := 0;
    first_bid  integer;
    bid        integer;
    row_       jsonb;
    common     jsonb;
    key_       record;
    me         record;
    roff_account integer;
    stock_value_formula text;
    d          double precision;
    cr         double precision;
    debits     double precision := 0;
    credits    double precision := 0;
    k          text;
    extras     jsonb;
    custom     jsonb := '{}';
    cf         jsonb;
    x          text;
    available  double precision;
    needed     double precision;
begin
    select * into t from app.voucher_definitions where vindex = p_type;
    if t.vindex is null then
        return jsonb_build_object('ok', false, 'message', format('Unknown voucher type %s', p_type));
    end if;
    kind := t.kind;
    journal := kind = 'journal';
    inventory := kind = 'inventory';
    select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;
    today := now_::date;
    is_edit := coalesce((i ->> 'id')::integer, 0) > 0;

    -- Rights ("You dont have rights to save / edit this"; Suspend has its own).
    if not app.has_right(c, t.rights_item, case when is_edit then 'edit' else 'add' end) then
        return jsonb_build_object('ok', false, 'message', format('You don''t have rights to %s this %s.', case when is_edit then 'edit' else 'save' end, t.title));
    end if;

    s := public.voucher_settings(c, p_type);
    sv := s -> 'values';
    cols := s -> 'columns';
    if journal and exists (select 1 from jsonb_array_elements(s -> 'footerInputs') f where f ->> 'label' <> '' and lower(f ->> 'view') <> 'hidden') then
        return jsonb_build_object('ok', false, 'message', format('This voucher has footer boxes in Transaction Settings; footer charges do not apply to %s vouchers. Hide them to save here.', t.title));
    end if;
    -- Not handled here yet.
    if inventory and not t.stock_only and sv ->> 'fdebitaccview' = '2'
       or inventory and (sv ->> 'fcostcenterview' = '3' or sv ->> 'fwarehouseview' = '3') then
        return jsonb_build_object('ok', false, 'message', 'Transaction Settings choose the party, cost center or warehouse on each line; save this voucher in the web app.');
    end if;
    if exists (select 1 from jsonb_array_elements(cols) col where col ->> 'preload' like '$%') then
        return jsonb_build_object('ok', false, 'message', 'Transaction Settings refresh rates from Rate Master on save ("$" preload); save this voucher in the web app.');
    end if;

    -- ---- the stored voucher / the number
    if is_edit then
        select h.hid, h.vno, d.ffinid, d.fsuspendflg into stored
        from public.fl_header h join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid and d.ffirstrowflag = 0
        where h.company_id = c and h.hid = (i ->> 'id')::integer and h.vind = p_type and d.fsuspendflg <> 2;
        if stored.hid is null then
            return jsonb_build_object('ok', false, 'message', format('%s not found. It may have been deleted.', t.title));
        end if;
        if stored.fsuspendflg = 3 then
            return jsonb_build_object('ok', false, 'message', 'Imported vouchers cannot be edited here.');
        end if;
        -- flink1 is the app's own Sales Order -> Sales Invoice link: an invoice keeps its links on edit; an order an invoice
        -- is made from is not changed. The web's other links and serial numbers stay with the web app.
        if exists (select 1 from public.fl_data where company_id = c and fhid = stored.hid and fvchindex = p_type
                   and (flink <> 0 or (flink1 <> 0 and p_type not in (3000, 3301)) or flink2 <> 0 or flink3 <> 0 or flink4 <> 0 or flink5 <> 0 or flink6 <> 0
                        or flink7 <> 0 or flink8 <> 0 or flink9 <> 0 or coalesce(fserialnoid, 0) <> 0)) then
            return jsonb_build_object('ok', false, 'message', 'This voucher has supply chain links or serial numbers; edit it in the web app.');
        end if;
        if p_type = 3301 and app.sales_order_linked(c, stored.hid) then
            return jsonb_build_object('ok', false, 'message', 'A Sales Invoice is made from this Sales Order: it cannot be changed. Close it, or delete those invoices first.');
        end if;
        -- BillWiseValidation: another voucher adjusted this voucher's bill.
        select vt.fvoucherabr || ' No:' || od.fvoucherno into x
        from public.fl_billadjust b
        join public.fl_data dd on dd.company_id = b.company_id and dd.fbid = b.frefid and dd.fhid = stored.hid and dd.fvchindex = p_type
        join public.fl_billadjust o on o.company_id = b.company_id and o.fref = b.fref + 432147483648 and o.frefid <> b.frefid
        join public.fl_data od on od.company_id = o.company_id and od.fbid = o.frefid
        left join public.fl_vouchertypes vt on vt.company_id = od.company_id and vt.fvouchertype = od.fvchindex
        where b.company_id = c and b.fref < 0 limit 1;
        if x is not null then
            return jsonb_build_object('ok', false, 'message', format('This Bill No already adjusted with %s.', x));
        end if;
        if p_suspend and stored.fsuspendflg <> 1 and not app.has_right(c, t.rights_item, 'suspend') then
            return jsonb_build_object('ok', false, 'message', format('You don''t have rights to suspend this %s.', t.title));
        end if;
        year := stored.ffinid;
        number := stored.vno;
        v_hid := stored.hid;
    else
        if p_suspend and not app.has_right(c, t.rights_item, 'suspend') then
            return jsonb_build_object('ok', false, 'message', format('You don''t have rights to suspend this %s.', t.title));
        end if;
        year := coalesce(nullif((i ->> 'financialYearId')::integer, 0),
                         (select ffyear from public.fl_companydetails where company_id = c and fmasterid = 1));
        number := nullif(upper(btrim(coalesce(i ->> 'number', ''))), '');
        -- With a series the number is assigned at save time; typed only without one, or by "Allow User".
        if not (coalesce((i ->> 'userNumber')::boolean, false) and app.has_right(c, t.rights_item, 'allowusercontrol'))
           and app.next_voucher_number(c, p_type, year) is not null then
            number := null;
        elsif number is null then
            errs := app.err(errs, 'number', format('Enter the %s: no starting number is set for this voucher in FinancialYear Setting.', t.number_label));
        end if;
        if number is not null and number !~ '^[A-Za-z0-9/.-]{1,50}$' then
            errs := app.err(errs, 'number', 'Use letters, digits, ''/'', ''-'' or ''.'' only.');
        end if;
    end if;
    select fmasterid, fname, fstdate, fenddt into fy from public.fl_finacialyear where company_id = c and fmasterid = year and fmasterid <> 0;
    if fy.fmasterid is null then
        return jsonb_build_object('ok', false, 'message', 'No working financial year is set (Financial Master).');
    end if;

    -- ---- header
    v_date := coalesce((i ->> 'date')::date, today);
    v_due := coalesce((i ->> 'dueDate')::date, v_date);
    if sv ->> 'finvoicedate' = '1' and not t.fixed_opening_date then
        v_date := case when is_edit then (select fdate from public.fl_data where company_id = c and fhid = v_hid and ffirstrowflag = 0 limit 1)
                       else least(greatest(today, fy.fstdate), fy.fenddt) end;
    end if;
    order_no := btrim(coalesce(i ->> 'customerOrderNo', ''));
    order_date := coalesce((i ->> 'customerOrderDate')::date, today);
    update_stock := coalesce((i ->> 'updateStock')::boolean, true) and not t.stock_off;
    if t.fixed_opening_date then v_date := fy.fstdate - 1; end if;
    if t.stock_only or journal then v_due := v_date; end if;
    if not t.fixed_opening_date and (v_date < fy.fstdate or v_date > fy.fenddt) then
        errs := app.err(errs, 'date', format('Date must be within the financial year %s.', fy.fname));
    end if;
    if v_date > today then
        errs := app.err(errs, 'date', format('%s cannot be a future date.',
            case when t.number_label like '% No' then left(t.number_label, length(t.number_label) - 3) || ' Date' else 'Date' end));
    end if;
    if v_due < v_date then
        errs := app.err(errs, 'dueDate', 'Duedate Error: the due date cannot be before the invoice date.');
    end if;

    party_id := coalesce((i ->> 'partyId')::integer, 0);
    account_id := coalesce((i ->> 'accountId')::integer, 0);
    if t.stock_only or journal then
        party_id := 0;
        account_id := 0;
    else
        allowed_parties := app.journal_accounts(c, p_type, array(select app.account_choices(c, nullif(sv ->> 'fdebitaccdef', '')::integer, t.cash_bank_accounts_only)));
        allowed_accounts := array(select app.account_choices(c, nullif(sv ->> 'fcreditaccdef', '')::integer, kind = 'cashbank'));
        if party_id = 0 or not party_id = any (allowed_parties) then
            errs := app.err(errs, 'partyId', format('Please Select Values: %s', t.party_label));
        end if;
        account_in_body := inventory and sv ->> 'fcreditaccview' = '2';
        if account_in_body then
            account_id := 0;   -- the first line's (below), as the desktop keeps it on the header
        else
            if account_id = 0 or not account_id = any (allowed_accounts) then
                errs := app.err(errs, 'accountId', format('Please Select Values: %s', t.account_label));
            end if;
            if party_id <> 0 and party_id = account_id then
                errs := app.err(errs, 'accountId', format('Please change %s or %s', t.account_label, t.party_label));
            end if;
        end if;
    end if;
    select fmasterid as id, fname as name, coalesce(faccountype, 0) as account_type, coalesce(ftypeoftexpayer, 0) as tax_payer,
           coalesce(fbusinesstype, 0) as business_type, coalesce(fstate, 0) as state, coalesce(fcreditlimit, 0) as credit_limit
    into party from public.fl_customermaster where company_id = c and fmasterid = party_id and fmasterid <> 0;

    pos := coalesce((i ->> 'placeOfSupplyId')::integer, 0);
    terms := coalesce((i ->> 'paymentTermsId')::integer, 0);
    price_book := coalesce((i ->> 'priceBookId')::integer, 0);
    cost_center := coalesce((i ->> 'costCenterId')::integer, 0);
    warehouse := coalesce((i ->> 'warehouseId')::integer, 0);
    currency := coalesce((i ->> 'currencyId')::integer, 0);
    if t.stock_only or journal then
        if t.stock_only then pos := 0; end if;
        terms := 0;
        if not exists (select 1 from public.fl_currency where company_id = c and currid = currency and currid <> 0) then
            currency := coalesce((select min(currid) from public.fl_currency where company_id = c and currid <> 0), 1);
        end if;
    end if;
    -- Add Shipping: one of the customer's ship-to records, or none.
    ship_to := case when t.add_shipping and coalesce((i ->> 'addShipping')::boolean, false) then coalesce((i ->> 'shipToId')::integer, 0) else 0 end;
    if t.add_shipping and coalesce((i ->> 'addShipping')::boolean, false) then
        if ship_to <= 0 then
            errs := app.err(errs, 'shipToId', 'Please select shipto');
        elsif not exists (select 1 from public.fl_shiptomaster where company_id = c and fmasterid = ship_to and fcustid = party_id and fisgrp = 0) then
            errs := app.err(errs, 'shipToId', format('Select a ship to configured for this %s in Ship To Master.', lower(t.party_label)));
        end if;
    end if;
    if not t.stock_only then
        if pos <> 0 and not exists (select 1 from public.fl_state where company_id = c and fmasterid = pos and fstatus <> 0 and fmasterid <> 0) then
            errs := app.err(errs, 'placeOfSupplyId', 'Select a valid place of supply.');
        end if;
        if terms <> 0 and not exists (select 1 from public.fl_paymentterms where company_id = c and fmasterid = terms and fmasterid <> 0) then
            errs := app.err(errs, 'paymentTermsId', 'Select a valid payment terms.');
        end if;
    end if;
    if cost_center <> 0 and not cost_center = any (array(select app.chain_records(c, 'fl_costcentermaster', nullif(sv ->> 'fcostcenterdef', '')::integer))) then
        errs := app.err(errs, 'costCenterId', 'Select a valid cost center.');
    end if;
    if warehouse <> 0 and not warehouse = any (array(select app.chain_records(c, 'fl_warehouse', nullif(sv ->> 'fwarehousedef', '')::integer))) then
        errs := app.err(errs, 'warehouseId', 'Select a valid warehouse.');
    end if;
    if price_book <> 0 and not exists (select 1 from public.fl_productpricebook where company_id = c and fmasterid = price_book) then
        errs := app.err(errs, 'priceBookId', 'Select a valid price book.');
    end if;
    if not t.stock_only and not journal then
        if not exists (select 1 from public.fl_currency where company_id = c and currid = currency and currid <> 0) then
            errs := app.err(errs, 'currencyId', 'Please Select currency');
        elsif (select abs(coalesce(fconvrate, 1) - 1) > 1e-9 and coalesce(fconvrate, 0) <> 0 from public.fl_currency where company_id = c and currid = currency) then
            errs := app.err(errs, 'currencyId', 'This currency has a conversion rate: enter vouchers in a converted currency in the desktop app for now.');
        end if;
    end if;
    if p_type = 1 then
        if order_no = '' then
            errs := app.err(errs, 'customerOrderNo', 'Enter Bill No');
        elsif exists (select 1 from public.fl_header h join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid
                      where h.company_id = c and h.fcustomerorderno = order_no and d.fdebitacc = party_id and d.fvoucherno <> coalesce(case when is_edit then number end, '')
                        and d.ffinid = year and d.fvchindex = p_type and d.fsuspendflg <> 2) then
            errs := app.err(errs, 'customerOrderNo', 'Already Bill No Exists');
        end if;
    end if;
    if length(order_no) > 100 then
        errs := app.err(errs, 'customerOrderNo', 'At most 100 characters.');
    end if;

    -- Custom header fields, checked per data type.
    for cf in select * from jsonb_array_elements(s -> 'customFields') loop
        if lower(cf ->> 'view') = 'hidden' or lower(cf ->> 'dtype') = 'image' then continue; end if;
        x := btrim(coalesce(i -> 'custom' ->> (cf ->> 'slot'), ''));
        if lower(cf ->> 'dtype') = 'combobox' and x = '0' then x := ''; end if;
        if x = '' and lower(cf ->> 'dtype') = 'date' then x := to_char(today, 'YYYY-MM-DD'); end if;
        if x = '' then
            if cf ->> 'view' ilike '%mandatory%' then
                errs := app.err(errs, 'custom.' || (cf ->> 'slot'), format('Enter %s', cf ->> 'label'));
            end if;
        elsif lower(cf ->> 'dtype') = 'number' and x !~ '^[+-]?\d+$' then
            errs := app.err(errs, 'custom.' || (cf ->> 'slot'), format('%s: enter a whole number.', cf ->> 'label'));
        elsif lower(cf ->> 'dtype') = 'decimal' and x !~ '^[+-]?(\d+\.?\d*|\.\d+)([eE][+-]?\d+)?$' then
            errs := app.err(errs, 'custom.' || (cf ->> 'slot'), format('%s: enter a number.', cf ->> 'label'));
        elsif lower(cf ->> 'dtype') in ('date', 'masked date') and x !~ '^\d{4}-\d{2}-\d{2}$' then
            errs := app.err(errs, 'custom.' || (cf ->> 'slot'), format('%s: enter a date.', cf ->> 'label'));
        elsif lower(cf ->> 'dtype') = 'combobox' and not exists (
                select 1 from public.fl_customcomboboxvoucher o where o.company_id = c and o.fvoucherindex = p_type::text
                and o.fcolumnindex = cf ->> 'slot' and o.fmasterid::text = x and coalesce(o.fview, '') <> 'Hidden' and o.fmasterid <> 0) then
            errs := app.err(errs, 'custom.' || (cf ->> 'slot'), format('%s: select one of its values.', cf ->> 'label'));
        elsif length(x) > (case when lower(cf ->> 'dtype') in ('multiline text', 'multiline') then 1000 else 100 end) then
            errs := app.err(errs, 'custom.' || (cf ->> 'slot'), format('%s: too long.', cf ->> 'label'));
        end if;
        -- As the desktop stores them: numbers / comboboxes '0' when empty, dates the 1950 marker.
        custom := custom || jsonb_build_object('fcustom' || (cf ->> 'slot'),
            case when lower(cf ->> 'dtype') in ('number', 'combobox', 'decimal') and x = '' then '0'
                 when lower(cf ->> 'dtype') in ('date', 'masked date') and x = '' then '1950-01-01'
                 else x end);
    end loop;
    -- Mandatory attachments: pictures are added in the web app for now.
    if exists (select 1 from jsonb_array_elements(s -> 'attachments') att where att ->> 'label' <> '' and lower(att ->> 'view') <> 'hidden'
               and att ->> 'view' ilike '%mandatory%') then
        errs := app.err(errs, 'attachments', 'Transaction Settings make an attachment mandatory; add the picture in the web app.');
    end if;

    if pos = 0 and party.id is not null then pos := party.state; end if;
    -- A cash or bank party (a cash sale / purchase) has no state: the company's own.
    if pos = 0 and party.id is not null and party.account_type in (4, 5) then
        pos := coalesce((select fstate from public.fl_companydetails where company_id = c and fmasterid = 1), 0);
    end if;
    if pos = 0 and inventory and not t.stock_only then
        errs := app.err(errs, 'placeOfSupplyId', 'Please select place of supply');
    end if;
    if party.id is null and not (t.stock_only or journal) then
        errs := app.err(errs, 'partyId', format('Please Select Values: %s', t.party_label));
    end if;

    -- ---- lines
    if kind = 'cashbank' then
        if price_book = 0 then price_book := coalesce((select min(fmasterid) from public.fl_productpricebook where company_id = c and fmasterid <> 0), 0); end if;
        v_due := v_date;
        update_stock := false;
        d := app.fx_round(coalesce((i ->> 'amount')::float8, 0), 2);
        if d <= 0 or d > 1e12 then
            errs := app.err(errs, 'amount', 'Enter the amount.');
        end if;
        lines := jsonb_build_array(jsonb_build_object('product', 0, 'values', jsonb_build_object('fgross', d), 'net', d,
            'extras', coalesce(i -> 'extras', '{}'), 'qty', 0, 'conv', 1, 'unit', 0, 'tax', 0));
    elsif journal then
        if price_book = 0 then price_book := coalesce((select min(fmasterid) from public.fl_productpricebook where company_id = c and fmasterid <> 0), 0); end if;
        update_stock := false;
        warehouse := 0;
        allowed_parties := app.journal_accounts(c, p_type, array(select app.account_choices(c, nullif(sv ->> 'fdebitaccdef', '')::integer, t.cash_bank_accounts_only)));
        li := 0;
        for l in select e from jsonb_array_elements(coalesce(i -> 'lines', '[]')) e
                 where coalesce((e ->> 'partyId')::integer, 0) <> 0 or coalesce((e ->> 'debit')::float8, 0) <> 0 or coalesce((e ->> 'credit')::float8, 0) <> 0 loop
            li := li + 1;
            select fmasterid as id, fname as name, coalesce(faccountype, 0) as account_type, coalesce(ftypeoftexpayer, 0) as tax_payer,
                   coalesce(fbusinesstype, 0) as business_type, coalesce(fcreditlimit, 0) as credit_limit
            into prod from public.fl_customermaster where company_id = c and fmasterid = coalesce((l ->> 'partyId')::integer, 0) and fmasterid <> 0;
            if prod.id is null or not prod.id = any (allowed_parties) then
                errs := app.err(errs, format('lines.%s.partyId', li - 1), format('Line %s: Please Select Account', li));
            end if;
            d := app.fx_round(coalesce((l ->> 'debit')::float8, 0), 2);
            cr := app.fx_round(coalesce((l ->> 'credit')::float8, 0), 2);
            if d < 0 or cr < 0 or d > 1e12 or cr > 1e12 then
                errs := app.err(errs, format('lines.%s.debit', li - 1), format('Line %s: enter a valid amount.', li));
            elsif d = 0 and cr = 0 then
                errs := app.err(errs, format('lines.%s.debit', li - 1), format('Line %s: Please Enter Debit Amount Or Credit Amount', li));
            elsif d <> 0 and cr <> 0 then
                errs := app.err(errs, format('lines.%s.debit', li - 1), format('Line %s: enter the debit or the credit, not both.', li));
            end if;
            debits := debits + d;
            credits := credits + cr;
            if prod.id is not null then
                lines := lines || jsonb_build_array(jsonb_build_object('product', 0, 'values', '{}'::jsonb, 'net', 0, 'qty', 0, 'conv', 1, 'unit', 0, 'tax', 0,
                    'extras', coalesce(l -> 'extras', '{}'), 'partyId', prod.id, 'accountType', prod.account_type, 'taxPayer', prod.tax_payer,
                    'businessType', prod.business_type, 'creditLimit', prod.credit_limit, 'journalAmount', app.fx_round(cr - d, 2)));
            end if;
        end loop;
        if li = 0 then
            errs := app.err(errs, 'lines', 'Enter at least one account with its debit or credit amount.');
        end if;
        if t.must_balance and li > 0 and abs(app.fx_round(debits - credits, 2)) >= 0.005 then
            errs := app.err(errs, 'lines', format('Debit Does Not Equal to Credit Amount (debit %s, credit %s).', to_char(debits, 'FM999999999990.00'), to_char(credits, 'FM999999999990.00')));
        end if;
        -- The other side: the balancing account, else the first row against the second row's account, the rest against the first's.
        select coalesce(jsonb_agg(e || jsonb_build_object('account',
                   case when t.balancing_account <> 0 then t.balancing_account
                        when n = 1 then coalesce((lines -> 1 ->> 'partyId')::integer, 0) else (lines -> 0 ->> 'partyId')::integer end) order by n), '[]')
        into lines from jsonb_array_elements(lines) with ordinality as x (e, n);
        if jsonb_array_length(lines) > 0 and (lines -> 0 ->> 'accountType')::integer in (7, 8, 9) and (lines -> 0 ->> 'journalAmount')::float8 <> 0
           and not t.finance_off and sv ->> 'fupdatefinance' = '1' then
            journal_bill := jsonb_build_object('account', (lines -> 0 ->> 'partyId')::integer, 'side', sign((lines -> 0 ->> 'journalAmount')::float8),
                                               'amount', abs((lines -> 0 ->> 'journalAmount')::float8));
        end if;
    else
        company_state := coalesce((select fstate from public.fl_companydetails where company_id = c and fmasterid = 1), 0);
        inter_state := pos <> 0 and company_state <> 0 and pos <> company_state;
        user_entries := array(select col ->> 'db' from jsonb_array_elements(cols) col
                              where lower(col ->> 'view') <> 'hidden' and col ->> 'db' not in ('fcgstper', 'fsgstper', 'figstper', 'fcessper', 'ftaxableper')
                                and (col ->> 'db' ~ '^f(dis|disvalue|packing|freight)per$' or col ->> 'db' ~ '^f(beforetax|tax|aftertax)per\d+$'));
        if update_stock and not p_suspend and coalesce((select fenableserialno from public.fl_inventorysettings where company_id = c limit 1), 0) = 1 then
            return jsonb_build_object('ok', false, 'message', 'Serial number tracking is on (Inventory Settings); save this voucher in the web app.');
        end if;
        li := 0;
        for l in select e from jsonb_array_elements(coalesce(i -> 'lines', '[]')) e
                 where coalesce((e ->> 'productId')::integer, 0) <> 0 or coalesce((e ->> 'quantity')::float8, 0) <> 0 or coalesce((e ->> 'rate')::float8, 0) <> 0 loop
            li := li + 1;
            select p.fmasterid as id, p.fname as name, coalesce(p.fprintname, '') as print_name, coalesce(p.ftax, 0) as tax_id,
                   coalesce(p.faccountype, 0) as product_type, coalesce(p.fproductcategory, 0) as category, coalesce(p.fvaluationmethod, 0) as valuation,
                   coalesce(p.fcounter, 0) as counter, coalesce(p.fbrand, 0) as brand, coalesce(p.fproductloc, 0) as location,
                   coalesce(p.fmedicalorrestcategory, 0) as medical, coalesce(p.fschedule, 0) as schedule, coalesce(p.fpharmcology, 0) as pharmacology,
                   coalesce(p.fformulation, 0) as formulation, coalesce(p.fmanufacturer, 0) as manufacturer, coalesce(u.funit1, 0) as base_unit, u.*
            into prod from public.fl_productmaster p left join public.fl_unitconversion u on u.company_id = p.company_id and u.fproductid = p.fmasterid
            where p.company_id = c and p.fmasterid = coalesce((l ->> 'productId')::integer, 0) and p.fmasterid <> 0 and p.fisgrp = 0;
            if prod.id is null then
                errs := app.err(errs, format('lines.%s.productId', li - 1), format('Line %s: select a product from the list.', li));
                continue;
            end if;
            if prod.valuation in (2, 3, 4) and not t.rate_from_stock_value then
                errs := app.err(errs, format('lines.%s.productId', li - 1), format('Line %s: %s uses FIFO/LIFO valuation, which cannot be saved here yet.', li, prod.name));
                continue;
            end if;
            -- The unit: funit1-3 convert 1:1, funit4-6 by their rate.
            select x.unit_id, x.conv into unit from (values (prod.funit1, 1::float8, 1), (prod.funit2, 1, 2), (prod.funit3, 1, 3),
                (prod.funit4, nullif(prod.funit4rate, 0), 4), (prod.funit5, nullif(prod.funit5rate, 0), 5), (prod.funit6, nullif(prod.funit6rate, 0), 6)) x (unit_id, conv, n)
            where x.unit_id = coalesce((l ->> 'unitId')::integer, 0) and x.unit_id <> 0 order by n limit 1;
            if unit.unit_id is null then
                errs := app.err(errs, format('lines.%s.unitId', li - 1), format('Line %s: select the unit of %s.', li, prod.name));
                continue;
            end if;
            d := coalesce((l ->> 'quantity')::float8, 0);
            if d = 0 or abs(d) > 1e9 then
                errs := app.err(errs, format('lines.%s.quantity', li - 1), format('Line %s: enter a quantity.', li));
            elsif d < 0 then
                errs := app.err(errs, format('lines.%s.quantity', li - 1), format('Line %s: the quantity cannot be negative.', li));
            end if;
            if coalesce((l ->> 'rate')::float8, 0) = 0 and not t.stock_only and not t.rate_from_stock_value
               and exists (select 1 from jsonb_array_elements(cols) col where col ->> 'db' = 'frate' and lower(col ->> 'view') = 'mandatory') then
                errs := app.err(errs, format('lines.%s.rate', li - 1), format('Line %s: enter the rate.', li));
            elsif coalesce((l ->> 'rate')::float8, 0) < 0 or coalesce((l ->> 'rate')::float8, 0) > 1e12 then
                errs := app.err(errs, format('lines.%s.rate', li - 1), format('Line %s: enter a valid rate.', li));
            end if;
            select fmasterid as id, coalesce(fcgst, 0) as cgst, coalesce(figst, 0) as igst, coalesce(fcess, 0) as cess into tax
            from public.fl_taxmaster where company_id = c and fmasterid <> 0
              and fmasterid = case when coalesce((l ->> 'taxId')::integer, 0) = 0 then prod.tax_id else (l ->> 'taxId')::integer end;
            if coalesce((l ->> 'taxId')::integer, 0) <> 0 and tax.id is null then
                errs := app.err(errs, format('lines.%s.taxId', li - 1), format('Line %s: select a valid tax.', li));
            end if;
            -- The entries the user may type, plus the tax rates (LoadSGSTCGSTIGST: CGST read into both CGST and SGST).
            select coalesce(jsonb_object_agg(e.key, abs((e.value #>> '{}')::float8)), '{}') into entries
            from jsonb_each(coalesce(l -> 'entries', '{}')) e where e.key = any (user_entries) and jsonb_typeof(e.value) = 'number';
            if tax.id is not null then
                if inter_state then
                    entries := entries || jsonb_build_object('figstper', tax.igst);
                else
                    entries := entries || jsonb_build_object('fcgstper', tax.cgst, 'fsgstper', tax.cgst);
                end if;
                if tax.cess <> 0 then entries := entries || jsonb_build_object('fcessper', tax.cess); end if;
            end if;
            calc := app.calc_line(cols, d, coalesce((l ->> 'rate')::float8, 0), entries, 2);
            x := coalesce(nullif(btrim(coalesce(l ->> 'description', '')), ''), prod.print_name);
            if account_in_body then
                line_acc := coalesce((l ->> 'accountId')::integer, 0);
                if line_acc = 0 or not line_acc = any (allowed_accounts) then
                    errs := app.err(errs, format('lines.%s.accountId', li - 1), format('Line %s: Please Select %s', li, t.account_label));
                elsif party_id <> 0 and line_acc = party_id then
                    errs := app.err(errs, format('lines.%s.accountId', li - 1), format('Line %s: Please change %s or %s', li, t.account_label, t.party_label));
                end if;
                if account_id = 0 then account_id := line_acc; end if;
            end if;
            lines := lines || jsonb_build_array(jsonb_build_object(
                'product', prod.id, 'productName', prod.name, 'productType', prod.product_type, 'category', prod.category, 'valuation', prod.valuation,
                'counter', prod.counter, 'brand', prod.brand, 'location', prod.location, 'medical', prod.medical, 'schedule', prod.schedule,
                'pharmacology', prod.pharmacology, 'formulation', prod.formulation, 'manufacturer', prod.manufacturer, 'baseUnit', prod.base_unit,
                'unit', unit.unit_id, 'conv', unit.conv, 'qty', d, 'tax', coalesce(tax.id, 0), 'description', x,
                'extras', coalesce(l -> 'extras', '{}'), 'values', calc -> 'values', 'net', (calc ->> 'net')::float8,
                'link', case when p_type = 3000 then greatest(coalesce((l ->> 'link')::integer, 0), 0) else 0 end));
            if account_in_body then
                lines := jsonb_set(lines, array[(jsonb_array_length(lines) - 1)::text, 'lineAccount'], to_jsonb(line_acc));
            end if;
        end loop;
        if li = 0 then
            errs := app.err(errs, 'lines', 'Add at least one product line.');
        end if;
        -- Maintain warehouse-wise stock: each line needs a warehouse (and without it none).
        if update_stock and not p_suspend and li > 0 then
            if coalesce((select fenablewarehousestock from public.fl_inventorysettings where company_id = c limit 1), 0) = 1 and warehouse = 0 then
                errs := app.err(errs, 'warehouseId', 'Please select Warehouse');
            elsif coalesce((select fenablewarehousestock from public.fl_inventorysettings where company_id = c limit 1), 0) <> 1 and warehouse <> 0 then
                errs := app.err(errs, 'warehouseId', 'Please unselect Warehouse');
            end if;
        end if;
    end if;

    -- Line extra fields (fextra2..15; fextra1 holds the description of product lines), by field type.
    for li in 0 .. jsonb_array_length(lines) - 1 loop
        extras := '{}';
        for fi in select col from jsonb_array_elements(cols) col
                  where col ->> 'db' ~ '^fextra\d+$' and lower(col ->> 'view') in ('normal', 'readonly', 'mandatory')
                    and not (col ->> 'db' = 'fextra1' and (inventory or (journal and p_type <> 3901))) loop
            x := btrim(coalesce(lines -> li -> 'extras' ->> (fi ->> 'db'), ''));
            if lower(fi ->> 'view') = 'mandatory' and (x = '' or lower(fi ->> 'fieldtype') in ('number', 'decimal', 'combobox') and x = '0') then
                errs := app.err(errs, format('lines.%s.%s', li, fi ->> 'db'), format('Line %s: Please Give the Values in %s', li + 1, fi ->> 'caption'));
                continue;
            end if;
            if lower(fi ->> 'fieldtype') in ('date', 'masked date') then
                if x = '' then x := '1950-01-01';
                elsif x ~ '^\d{2}[/-]\d{2}[/-]\d{4}$' then x := substr(x, 7, 4) || '-' || substr(x, 4, 2) || '-' || substr(x, 1, 2);
                elsif x !~ '^\d{4}-\d{2}-\d{2}$' then
                    errs := app.err(errs, format('lines.%s.%s', li, fi ->> 'db'), format('%s: enter a date.', fi ->> 'caption'));
                end if;
            elsif lower(fi ->> 'fieldtype') in ('number', 'combobox') then
                if x = '' then x := '0'; elsif x !~ '^[+-]?\d+$' then
                    errs := app.err(errs, format('lines.%s.%s', li, fi ->> 'db'), format('%s: enter a whole number.', fi ->> 'caption'));
                end if;
            elsif lower(fi ->> 'fieldtype') = 'decimal' then
                if x = '' then x := '0'; elsif x !~ '^[+-]?(\d+\.?\d*|\.\d+)$' then
                    errs := app.err(errs, format('lines.%s.%s', li, fi ->> 'db'), format('%s: enter a number.', fi ->> 'caption'));
                end if;
            elsif length(x) > (case when lower(fi ->> 'fieldtype') in ('multiline text', 'multiline') then 1000 else 100 end) then
                errs := app.err(errs, format('lines.%s.%s', li, fi ->> 'db'), format('%s: too long.', fi ->> 'caption'));
            end if;
            extras := extras || jsonb_build_object(fi ->> 'db', x);
        end loop;
        -- Opening Balance: the line's Bill No (the customer's / supplier's own number), the bill's reference (app.open_bills).
        if journal and t.fixed_opening_date then
            x := btrim(coalesce(lines -> li -> 'extras' ->> 'fextra1', ''));
            if length(x) > 100 then
                errs := app.err(errs, format('lines.%s.fextra1', li), 'Bill No: at most 100 characters.');
            end if;
            extras := extras || jsonb_build_object('fextra1', left(x, 100));
        end if;
        lines := jsonb_set(lines, array[li::text, 'extras'], extras);
    end loop;

    -- ---- footer inputs (FooterCalculation); an add-to-net amount without its own account posts to the voucher's account
    for fi in select f from jsonb_array_elements(s -> 'footerInputs') f where f ->> 'label' <> '' loop
        if lower(fi ->> 'view') = 'hidden' or (not (fi ->> 'special')::boolean and fi ->> 'view' in ('ReadOnly', 'ReadOnly and Mandatory')) then
            raw := case when is_edit then (select (to_jsonb(f) ->> ('fscreenper' || (fi ->> 'slot'))) from public.fl_screenfooter f
                                           where f.company_id = c and f.fscreenid = v_hid) end;
        else
            raw := i -> 'footer' ->> (fi ->> 'slot');
        end if;
        raw := replace(btrim(coalesce(raw, '')), ',', '');
        if raw <> '' and raw !~ '^[+-]?(\d+\.?\d*|\.\d+)([eE][+-]?\d+)?$' then
            errs := app.err(errs, 'footer.' || (fi ->> 'slot'), format('%s: enter a number.', fi ->> 'label'));
            continue;
        end if;
        fval := app.fx_round(coalesce(nullif(raw, '')::float8, 0), 2);
        if fi ->> 'view' in ('Mandatory', 'ReadOnly and Mandatory') and fval = 0 then
            errs := app.err(errs, 'footer.' || (fi ->> 'slot'), format('Enter %s', fi ->> 'label'));
        end if;
        d := app.footer_value(fi, fval, lines, 2);
        footer := footer || jsonb_build_array(jsonb_build_object('slot', (fi ->> 'slot')::integer, 'input', fval, 'value', d,
            'account', case when (fi ->> 'addtonet')::boolean and (fi ->> 'account')::integer = 0 then account_id else (fi ->> 'account')::integer end,
            'addtonet', (fi ->> 'addtonet')::boolean));
        if (fi ->> 'addtonet')::boolean then footer_to_net := footer_to_net + d; end if;
    end loop;

    -- Sales Order -> Sales Invoice (Supply Chain Settings): the order lines an invoice is made from, and whether orders are on.
    if inventory and p_type in (3000, 3301) then
        errs := app.check_sales_order_links(c, p_type, case when is_edit then (i ->> 'id')::integer else 0 end, party_id, lines, errs);
    end if;

    roundoff := case when t.stock_only or journal or kind = 'cashbank' then 0 else coalesce((i ->> 'roundOff')::float8, 0) end;
    if abs(roundoff) >= 100 then
        errs := app.err(errs, 'roundOff', 'Round off must be less than 100.');
    end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    -- ---- stock check (Inventory Settings: the check is on with fdisablestockcheck 1)
    if not p_suspend and update_stock and t.sign < 0 and inventory
       and coalesce((select fdisablestockcheck from public.fl_inventorysettings where company_id = c limit 1), 0) = 1 then
        for key_ in select (e ->> 'product')::integer as product, max(e ->> 'productName') as name, sum((e ->> 'qty')::float8 * (e ->> 'conv')::float8) as qty
                    from jsonb_array_elements(lines) e where not app.stock_free_type(c, (e ->> 'productType')::integer) group by 1 loop
            select coalesce(sum(fpostqty), 0) into available from public.fl_data
            where company_id = c and fprodid = key_.product and fdate <= v_date and fwarehouse = warehouse and finvupdate = 1 and fsuspendflg = 0
              and (fvoucherno <> coalesce(case when is_edit then number end, '') or ffinid <> year or fvchindex <> p_type);
            if key_.qty > available + 1e-9 then
                x := format('You do not have enough stock for %s. You have %s stock left.', key_.name, trim(trailing '.' from to_char(available, 'FM999999999990.99')));
                if (select fmasterid from public.fl_user where company_id = c and auth_user_id = auth.uid()) is distinct from 1
                   and auth.uid() is not null and app.current_company_role() not in ('owner', 'admin')
                   and app.has_right(c, t.rights_item, 'alownegativestock') then
                    return jsonb_build_object('ok', false, 'errors', jsonb_build_object('lines', x));
                end if;
                if not coalesce((i ->> 'confirmNegativeStock')::boolean, false) then
                    return jsonb_build_object('ok', false, 'confirm', x || ' Do you want to continue?');
                end if;
            end if;
        end loop;
    end if;

    -- ---- bills: saved (not suspended) vouchers that post to accounts for a customer / supplier, and cash vouchers
    update_finance := not t.stock_only and not t.finance_off and sv ->> 'fupdatefinance' = '1';
    bill_wise := case when journal then journal_bill is not null
                      else kind = 'cashbank' or (update_finance and party.account_type in (7, 8, 9)) end;
    bill_party := coalesce((journal_bill ->> 'account')::integer, party_id);
    bill_side := coalesce((journal_bill ->> 'side')::integer, t.sign);
    if not p_suspend and bill_wise and not t.fixed_opening_date then   -- an opening balance adjusts nothing
        for a in select e from jsonb_array_elements(coalesce(i -> 'adjustments', '[]')) e where coalesce((e ->> 'amount')::float8, 0) <> 0 loop
            select * into ob from app.open_bills(c, bill_party, coalesce(v_hid, 0)) b where b.billno = (a ->> 'billNo')::bigint and sign(b.balance) = -bill_side;
            d := app.fx_round((a ->> 'amount')::float8, 2);
            if ob.billno is null then
                return jsonb_build_object('ok', false, 'errors', jsonb_build_object('adjustments', format('Bill %s is not an open bill of this %s.', a ->> 'billNo', case when journal then 'account' else lower(t.party_label) end)));
            end if;
            if d <= 0 or d > abs(ob.balance) + 0.005 then
                return jsonb_build_object('ok', false, 'errors', jsonb_build_object('adjustments', format('Invalid Bill Adjustment: %s has %s pending.', ob.voucher, to_char(abs(ob.balance), 'FM999999999990.00'))));
            end if;
            if exists (select 1 from jsonb_array_elements(adjustments) x2 where (x2 ->> 'billNo')::bigint = ob.billno) then
                return jsonb_build_object('ok', false, 'errors', jsonb_build_object('adjustments', format('%s is adjusted twice.', ob.voucher)));
            end if;
            adjustments := adjustments || jsonb_build_array(jsonb_build_object('billNo', ob.billno, 'amount', d, 'dueDate', ob.duedate));
        end loop;
    end if;

    -- ---- totals (GetBodyTotal + footers, then Roundoff: automatic = banker's rounding of the total)
    auto_roff := sv ->> 'froundoffauto' = '1' and not journal;
    select coalesce(sum(coalesce((e ->> (col ->> 'db'))::float8, 0)), 0) into total
    from jsonb_array_elements(cols) col, jsonb_array_elements(lines) l2, lateral (select l2 -> 'values' as e) z
    where (col ->> 'addtonet')::boolean;
    total := total + footer_to_net;
    if auto_roff then
        net := round(total);                                  -- double precision round(): half to even, as .NET Math.Round
        roundoff := app.fx_round(net - total, 2);
    else
        roundoff := app.fx_round(roundoff, 2);
        net := app.fx_round(total + roundoff, 2);
    end if;
    body := total - footer_to_net;
    select coalesce(sum(coalesce((l2 -> 'values' ->> 'ftaxableval')::float8, 0)), 0) into taxable from jsonb_array_elements(lines) l2;
    if (select coalesce(sum((x2 ->> 'amount')::float8), 0) from jsonb_array_elements(adjustments) x2)
       > coalesce((journal_bill ->> 'amount')::float8, net) + 0.005 then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('adjustments', 'The adjusted amount is more than the net amount.'));
    end if;
    roff_account := coalesce(nullif(case when sv ->> 'froundoffaccpost' ~ '^-?\d+$' then (sv ->> 'froundoffaccpost')::integer end, 0), account_id);
    stock_value_formula := lower(coalesce(sv ->> 'fstockvalue', ''));
    select * into me from app.manishee_user(c);
    -- Journal / Opening Balance: a customer's / supplier's balance is always a new reference (a bill to adjust later);
    -- only receipts and payments may keep what they do not adjust on account.
    ref_type := case when kind = 'cashbank' and coalesce((i ->> 'remainderOnAccount')::boolean, true) then 2 else 1 end;

    -- ================================================================ write
    -- One writer per voucher type and year (numbering), and per company for the shared ids.
    perform pg_advisory_xact_lock(hashtextextended(c::text || ':' || p_type || ':' || year, 0));

    if is_edit then
        old_bids := array(select fbid from public.fl_data where company_id = c and fhid = v_hid and fvchindex = p_type);
        select coalesce(jsonb_agg(jsonb_build_object('p', fprodid, 'd', fdate, 'w', fwarehouse)), '[]') into old_keys
        from (select distinct fprodid, fdate, fwarehouse from public.fl_data where company_id = c and fhid = v_hid and fvchindex = p_type and fprodid <> 0) z;
        -- The bill keeps its number when the party is unchanged.
        select b.fref into keep_ref from public.fl_billadjust b join public.fl_data dd on dd.company_id = b.company_id and dd.fbid = b.frefid
        where b.company_id = c and dd.fhid = v_hid and dd.fvchindex = p_type and b.faccid = bill_party and b.freftype = ref_type and b.fref < 0 limit 1;
        select coalesce(jsonb_object_agg(z.acc, z.ref), '{}') into old_refs
        from (select b.faccid::text as acc, min(b.fref) as ref from public.fl_billadjust b
              join public.fl_data dd on dd.company_id = b.company_id and dd.fbid = b.frefid
              where b.company_id = c and dd.fhid = v_hid and dd.fvchindex = p_type and b.fref < 0 and b.fref is distinct from keep_ref
              group by b.faccid) z;
        select coalesce(faddition4, 0), coalesce(faddition5, 0) into sent_whatsapp, sent_email
        from public.fl_data where company_id = c and fhid = v_hid and fvchindex = p_type and ffirstrowflag = 0 limit 1;
        update public.fl_header set fcurrency = currency, fuserid = me.user_id, frole = me.role_id, lasteditdate = today, lastedittime = now_,
               fgross = body, ftaxable = taxable, finvoicetot = t.sign * net, computername = 'Manishee Mobile', ffinid = year,
               fcustomerorderno = order_no, fcustomerorderdate = order_date
        where company_id = c and hid = v_hid;
        -- The old rows leave the stock ledger before the new rows are valued.
        update public.fl_data set fsuspendflg = 2 where company_id = c and fbid = any (old_bids);
    else
        if number is null then
            number := app.next_voucher_number(c, p_type, year);
            if number is null then
                return jsonb_build_object('ok', false, 'errors', jsonb_build_object('number',
                    format('Enter the %s: no starting number is set for this voucher in FinancialYear Setting.', t.number_label)));
            end if;
        end if;
        if exists (select 1 from public.fl_header where company_id = c and vno = number and vind = p_type and ffinid = year) then
            return jsonb_build_object('ok', false, 'errors', jsonb_build_object('number', format('Already Bill No Exists: %s', number)));
        end if;
        v_hid := app.next_company_id(c, 'fl_header');
        perform app.insert_row('fl_header', jsonb_build_object('company_id', c, 'hid', v_hid, 'version', 'Manishee 1.1', 'fcurrency', currency,
            'fuserid', me.user_id, 'frole', me.role_id, 'creationdate', today, 'creationtime', now_, 'lasteditdate', today, 'lastedittime', now_,
            'vind', p_type, 'vno', number, 'fgross', body, 'ftaxable', taxable, 'finvoicetot', t.sign * net, 'computername', 'Manishee Mobile',
            'ffinid', year, 'fcustomerorderno', order_no, 'fcustomerorderdate', order_date));
    end if;

    -- Lines (new fbids above the old ones, as the desktop inserts before it deletes).
    for li in 0 .. jsonb_array_length(lines) - 1 loop
        l := lines -> li;
        bid := app.next_company_id(c, 'fl_data');
        if li = 0 then first_bid := bid; end if;
        -- Journal / Opening Balance: every customer / supplier line after the first (journal_bill) is a bill of its own.
        if journal and li > 0 and (l ->> 'accountType')::integer in (7, 8, 9)
           and coalesce((l ->> 'journalAmount')::float8, 0) <> 0 then
            line_bills := line_bills || jsonb_build_array(jsonb_build_object('bid', bid, 'account', (l ->> 'partyId')::integer,
                'side', sign((l ->> 'journalAmount')::float8), 'amount', abs((l ->> 'journalAmount')::float8)));
        end if;
        common := jsonb_build_object('company_id', c, 'fbid', bid, 'ffinid', year, 'fvchindex', p_type, 'fvoucherno', number, 'fdate', v_date, 'fduedate', v_due,
            'fshipto', ship_to, 'fstate', pos, 'fpricebookid', price_book, 'fcostcenter', cost_center, 'fwarehouse', warehouse, 'fpaymentterms', terms,
            'ffinupdate', case when update_finance then 1 else 0 end, 'finvupdate', case when update_stock then 1 else 0 end,
            'fsuspendflg', case when p_suspend then 1 else 0 end, 'fexchangrate', 1,
            'fcustomid', bid, 'fscreenid', bid, 'fcustombid', bid, 'fbatchid', bid, 'fhid', v_hid, 'fcreatedate', now_,
            'fseqid', li + 1, 'ffirstrowflag', case when li = 0 then 0 else 1 end);
        if journal then
            row_ := common || jsonb_build_object('fdebitacc', (l ->> 'partyId')::integer, 'fcreditacc', (l ->> 'account')::integer,
                'facctype', (l ->> 'accountType')::integer, 'ftaxpayer', (l ->> 'taxPayer')::integer, 'fbusinesstype', (l ->> 'businessType')::integer,
                'flimit', (l ->> 'creditLimit')::float8, 'fcreddays', trunc((l ->> 'creditLimit')::float8)::integer,
                'fdebitamount', (l ->> 'journalAmount')::float8,
                'fcreditamount', case when t.balancing_account <> 0 then -(l ->> 'journalAmount')::float8 else 0 end,
                'fprodtype', -1, 'fconv', 1, 'faddition3', 1);
        else
            row_ := common || jsonb_build_object(
                'fdebitacc', case when t.party_is_debit then party.id else coalesce((l ->> 'lineAccount')::integer, account_id) end,
                'fcreditacc', case when t.party_is_debit then coalesce((l ->> 'lineAccount')::integer, account_id) else party.id end,
                'facctype', coalesce(party.account_type, -1), 'ftaxpayer', coalesce(party.tax_payer, 0), 'fbusinesstype', coalesce(party.business_type, 0),
                'flimit', coalesce(party.credit_limit, 0), 'fcreddays', trunc(coalesce(party.credit_limit, 0))::integer);
            if account_in_body then
                -- Each line's account carries -Sign x that line's body (its add-to-net columns); the party's side Sign x
                -- net on the first line only.
                select coalesce(sum(coalesce((l -> 'values' ->> (col ->> 'db'))::float8, 0)), 0) into line_body
                from jsonb_array_elements(cols) col where (col ->> 'addtonet')::boolean;
                row_ := row_ || jsonb_build_object(
                    'fdebitamount', case when t.party_is_debit then case when li = 0 then t.sign * net else 0 end else -t.sign * line_body end,
                    'fcreditamount', case when t.party_is_debit then -t.sign * line_body else case when li = 0 then t.sign * net else 0 end end);
            elsif li = 0 then
                -- The party's side carries Sign x net, the account's side -Sign x the body total.
                row_ := row_ || jsonb_build_object(
                    'fdebitamount', case when t.party_is_debit then t.sign * net else -t.sign * body end,
                    'fcreditamount', case when t.party_is_debit then -t.sign * body else t.sign * net end);
            end if;
            if kind = 'cashbank' then
                row_ := row_ || jsonb_build_object('fprodtype', -1, 'fconv', 1, 'fgross', (l -> 'values' ->> 'fgross')::float8);
            else
                row_ := row_ || jsonb_build_object('fprodid', (l ->> 'product')::integer, 'fprodtype', (l ->> 'productType')::integer,
                    'fprodcategory', (l ->> 'category')::integer, 'fvaluationmethod', (l ->> 'valuation')::integer, 'fcounter', (l ->> 'counter')::integer,
                    'fbrand', (l ->> 'brand')::integer, 'fprodloc', (l ->> 'location')::integer, 'fmedicalcategory', (l ->> 'medical')::integer,
                    'fschedule', (l ->> 'schedule')::integer, 'fpharmacology', (l ->> 'pharmacology')::integer, 'fformulation', (l ->> 'formulation')::integer,
                    'fmanufacturer', (l ->> 'manufacturer')::integer, 'faddition3', 1, 'ftax', (l ->> 'tax')::integer,
                    'funit', (l ->> 'unit')::integer, 'fconv', (l ->> 'conv')::float8, 'fbaseunit', (l ->> 'baseUnit')::integer,
                    'fqty', (l ->> 'qty')::float8, 'fqty2', t.sign * (l ->> 'qty')::float8, 'fpostqty', t.sign * (l ->> 'qty')::float8 * (l ->> 'conv')::float8,
                    'frate', (l -> 'values' ->> 'frate')::float8, 'fgross', (l -> 'values' ->> 'fgross')::float8,
                    'fstockvalue', case when t.stock_value_from_formula and stock_value_formula <> '' then app.formula_sum(stock_value_formula, l -> 'values') else 0 end);
                -- A Sales Order line gets its own link id; a Sales Invoice line holds the id of the order line it is made from.
                if p_type = 3301 then
                    row_ := row_ || jsonb_build_object('flink1', app.next_sales_link(c));
                elsif p_type = 3000 and coalesce((l ->> 'link')::integer, 0) > 0 then
                    row_ := row_ || jsonb_build_object('flink1', (l ->> 'link')::integer);
                end if;
            end if;
        end if;
        perform app.insert_row('fl_data', row_);
        -- Screen data: the line's amounts, by column.
        perform app.insert_row('fl_screendata', jsonb_build_object('company_id', c, 'fscreenid', bid) || coalesce(l -> 'values', '{}') - 'fqty' - 'frate' - 'fgross');
        -- Extra body: fextra1 = the description of product lines; dates not given 1950-01-01, numbers 0.
        extras := jsonb_build_object('company_id', c, 'feid', bid);
        for k in select 'fextra' || g from generate_series(1, 15) g loop
            extras := extras || jsonb_build_object(k, '');
        end loop;
        for fi in select col from jsonb_array_elements(cols) col where col ->> 'db' ~ '^fextra\d+$' loop
            extras := extras || jsonb_build_object(fi ->> 'db', case when lower(fi ->> 'fieldtype') in ('date', 'masked date') then '1950-01-01'
                                                                     when lower(fi ->> 'fieldtype') in ('number', 'decimal', 'combobox') then '0' else '' end);
        end loop;
        if inventory then extras := extras || jsonb_build_object('fextra1', l ->> 'description'); end if;
        extras := extras || coalesce(l -> 'extras', '{}');
        perform app.insert_row('fl_extrabody' || p_type, extras);
        -- Weighted-average products: the stock value from the ledger (Stock Excess / Shortage: every method, then rate = value / qty).
        if not p_suspend and update_stock and t.average_cost and inventory and ((l ->> 'valuation')::integer = 1 or t.rate_from_stock_value) then
            d := abs((l ->> 'qty')::float8 * (l ->> 'conv')::float8);
            perform app.average_cost(c, (l ->> 'product')::integer, warehouse, v_date, number, p_type, year, d, bid);
            if t.rate_from_stock_value and d > 0 then
                update public.fl_data set frate = coalesce(fstockvalue, 0) / d, fgross = coalesce(fstockvalue, 0) where company_id = c and fbid = bid;
            end if;
        end if;
    end loop;

    -- Add-to-net footer amounts post on their own rows, then the round-off row (shaped alike: flag 2, no price book).
    for fi in select f from jsonb_array_elements(footer) f where (f ->> 'addtonet')::boolean and (f ->> 'value')::float8 <> 0
              union all select jsonb_build_object('account', roff_account, 'value', roundoff) where roundoff <> 0 loop
        bid := app.next_company_id(c, 'fl_data');
        row_ := jsonb_build_object('company_id', c, 'fbid', bid, 'ffinid', year, 'fvchindex', p_type, 'fvoucherno', number, 'fdate', v_date, 'fduedate', v_due,
            'fdebitacc', case when t.party_is_debit then party_id else (fi ->> 'account')::integer end,
            'fcreditacc', case when t.party_is_debit then (fi ->> 'account')::integer else party_id end,
            'fshipto', ship_to, 'facctype', coalesce(party.account_type, -1), 'ftaxpayer', coalesce(party.tax_payer, 0), 'fbusinesstype', coalesce(party.business_type, 0),
            'fstate', pos, 'flimit', coalesce(party.credit_limit, 0), 'fcreddays', trunc(coalesce(party.credit_limit, 0))::integer,
            'fpricebookid', 0, 'fcostcenter', cost_center, 'fwarehouse', warehouse, 'fpaymentterms', terms,
            'ffinupdate', case when update_finance then 1 else 0 end, 'finvupdate', case when update_stock then 1 else 0 end,
            'fsuspendflg', case when p_suspend then 1 else 0 end, 'fexchangrate', 1,
            'fcustomid', bid, 'fscreenid', bid, 'fcustombid', bid, 'fbatchid', bid, 'fhid', v_hid, 'fcreatedate', now_, 'ffirstrowflag', 2,
            'fcreditamount', -t.sign * (fi ->> 'value')::float8,
            'frate', case when kind = 'cashbank' then 0 else -t.sign * (fi ->> 'value')::float8 end);
        perform app.insert_row('fl_data', row_);
    end loop;

    if is_edit and cardinality(old_bids) > 0 then
        delete from public.fl_screendata where company_id = c and fscreenid = any (old_bids);
        execute format('delete from public.%I where company_id = $1 and feid = any ($2)', 'fl_extrabody' || p_type) using c, old_bids;
        delete from public.fl_billadjust where company_id = c and frefid = any (old_bids);
        delete from public.fl_data where company_id = c and fbid = any (old_bids);
    end if;
    if coalesce(sent_whatsapp, 0) <> 0 or coalesce(sent_email, 0) <> 0 then
        update public.fl_data set faddition4 = sent_whatsapp, faddition5 = sent_email where company_id = c and fhid = v_hid and fvchindex = p_type;
    end if;

    -- Footer: round-off slot 15, net slot 16, the named inputs 0-14.
    delete from public.fl_screenfooter where company_id = c and fscreenid = v_hid;
    row_ := jsonb_build_object('company_id', c, 'fscreenid', v_hid, 'fscreenper15', roundoff, 'fscreenvalue15', roundoff, 'fscreenaccpost15', roff_account,
                               'fscreenper16', net, 'fscreenvalue16', net);
    for fi in select f from jsonb_array_elements(footer) f where (f ->> 'slot')::integer between 0 and 14 loop
        row_ := row_ || jsonb_build_object('fscreenper' || (fi ->> 'slot'), (fi ->> 'input')::float8, 'fscreenvalue' || (fi ->> 'slot'), (fi ->> 'value')::float8,
                                           'fscreenaccpost' || (fi ->> 'slot'), (fi ->> 'account')::integer);
    end loop;
    perform app.insert_row('fl_screenfooter', row_);
    execute format('delete from public.%I where company_id = $1 and fcustomid = $2', 'fl_customheader' || p_type) using c, v_hid;
    perform app.insert_row('fl_customheader' || p_type, jsonb_build_object('company_id', c, 'fcustomid', v_hid) || custom);
    if not is_edit then
        perform app.insert_row('fl_attachheader', jsonb_build_object('company_id', c, 'fattid', v_hid));
        perform app.insert_row('fl_headerpost', jsonb_build_object('company_id', c, 'fhid', v_hid));
    end if;

    -- Bills: the part not adjusted is a new reference (or on account), then one row per adjusted bill; amounts signed.
    if not p_suspend and bill_wise then
        remainder := app.fx_round(coalesce((journal_bill ->> 'amount')::float8, net)
                                  - (select coalesce(sum((x2 ->> 'amount')::float8), 0) from jsonb_array_elements(adjustments) x2), 2);
        if abs(remainder) >= 0.005 then
            if keep_ref is null then
                select coalesce(max(fref), -432147483648) + 1 into keep_ref from public.fl_billadjust where company_id = c and fref < 0;
            end if;
            insert into public.fl_billadjust (company_id, frefid, fref, fdate_, faccid, fcostid, famount, fduedate, freftype)
            values (c, first_bid, keep_ref, v_date, bill_party, cost_center, bill_side * remainder, v_due, ref_type);
        end if;
        insert into public.fl_billadjust (company_id, frefid, fref, fdate_, faccid, fcostid, famount, fduedate, freftype)
        select c, first_bid, (x2 ->> 'billNo')::bigint, v_date, bill_party, cost_center, bill_side * (x2 ->> 'amount')::float8, (x2 ->> 'dueDate')::date, 3
        from jsonb_array_elements(adjustments) x2;
    end if;
    -- Journal / Opening Balance: the other customer / supplier lines, each its whole amount as a bill (new reference, or on account
    -- as chosen), keeping the account's bill number on edit.
    if not p_suspend and update_finance then
        for lb in select e from jsonb_array_elements(line_bills) e loop
            lref := (old_refs ->> (lb ->> 'account'))::bigint;
            old_refs := old_refs - (lb ->> 'account');
            if lref is null then
                select coalesce(max(fref), -432147483648) + 1 into lref from public.fl_billadjust where company_id = c and fref < 0;
            end if;
            insert into public.fl_billadjust (company_id, frefid, fref, fdate_, faccid, fcostid, famount, fduedate, freftype)
            values (c, (lb ->> 'bid')::integer, lref, v_date, (lb ->> 'account')::integer, cost_center,
                    (lb ->> 'side')::integer * (lb ->> 'amount')::float8, v_due, ref_type);
        end loop;
    end if;

    -- fl_stock: every (product, date, warehouse) the old or the new rows touch.
    for key_ in select distinct (e ->> 'p')::integer as p, (e ->> 'd')::date as d, (e ->> 'w')::integer as w
                from (select e from jsonb_array_elements(old_keys) e
                      union all select jsonb_build_object('p', (l2 ->> 'product')::integer, 'd', v_date, 'w', warehouse)
                      from jsonb_array_elements(lines) l2 where (l2 ->> 'product')::integer > 0) z loop
        perform app.update_stock(c, key_.p, key_.d, key_.w);
    end loop;

    return jsonb_build_object('ok', true, 'id', v_hid, 'number', number);
end
$$;

-- As 20261019000100_vouchers.sql, with the Sales Order links.
create or replace function public.delete_voucher(p_company_id uuid, p_type integer, p_id integer)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c    uuid := app.require_company(p_company_id);
    t    app.voucher_definitions;
    h    record;
    me   record;
    now_ timestamp;
    x    text;
    key_ record;
    keys jsonb;
begin
    select * into t from app.voucher_definitions where vindex = p_type;
    if t.vindex is null then
        return jsonb_build_object('ok', false, 'message', format('Unknown voucher type %s', p_type));
    end if;
    if not app.has_right(c, t.rights_item, 'delete') then
        return jsonb_build_object('ok', false, 'message', format('You don''t have rights to delete this %s.', t.title));
    end if;
    select hid, ffinid into h from public.fl_header where company_id = c and hid = p_id and vind = p_type;
    if h.hid is null then
        return jsonb_build_object('ok', false, 'message', format('%s not found. It may have already been deleted.', t.title));
    end if;
    if exists (select 1 from public.fl_data where company_id = c and fhid = p_id and fvchindex = p_type
               and (flink <> 0 or (flink1 <> 0 and p_type not in (3000, 3301)) or flink2 <> 0 or flink3 <> 0 or flink4 <> 0 or coalesce(fserialnoid, 0) <> 0)) then
        return jsonb_build_object('ok', false, 'message', 'This voucher has supply chain links or serial numbers; delete it in the web app.');
    end if;
    -- A Sales Order an invoice is made from stays (its invoices would lose their order); an invoice made from one may go.
    if p_type = 3301 and app.sales_order_linked(c, p_id) then
        return jsonb_build_object('ok', false, 'message', 'A Sales Invoice is made from this Sales Order: delete those invoices first, or close the order.');
    end if;
    select vt.fvoucherabr || ' No:' || od.fvoucherno into x
    from public.fl_billadjust b
    join public.fl_data dd on dd.company_id = b.company_id and dd.fbid = b.frefid and dd.fhid = p_id and dd.fvchindex = p_type
    join public.fl_billadjust o on o.company_id = b.company_id and o.fref = b.fref + 432147483648 and o.frefid <> b.frefid
    join public.fl_data od on od.company_id = o.company_id and od.fbid = o.frefid
    left join public.fl_vouchertypes vt on vt.company_id = od.company_id and vt.fvouchertype = od.fvchindex
    where b.company_id = c and b.fref < 0 limit 1;
    if x is not null then
        return jsonb_build_object('ok', false, 'message', format('This Bill No already adjusted with %s.', x));
    end if;
    perform pg_advisory_xact_lock(hashtextextended(c::text || ':' || p_type || ':' || h.ffinid, 0));
    select * into me from app.manishee_user(c);
    select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;
    select coalesce(jsonb_agg(jsonb_build_object('p', fprodid, 'd', fdate, 'w', fwarehouse)), '[]') into keys
    from (select distinct fprodid, fdate, fwarehouse from public.fl_data where company_id = c and fhid = p_id and fvchindex = p_type and fprodid <> 0) z;

    -- Archive the header (with the user, role and time of deletion), footer, rows and screen data, then remove everything.
    perform app.insert_row('fl_headerdelete', to_jsonb(hh) || jsonb_build_object('fuserid', me.user_id, 'frole', me.role_id,
                'creationdate', now_::date, 'creationtime', date_trunc('second', now_), 'lasteditdate', now_::date, 'lastedittime', date_trunc('second', now_)))
    from public.fl_header hh where hh.company_id = c and hh.hid = p_id;
    perform app.insert_row('fl_screenfooterdelete', to_jsonb(f)) from public.fl_screenfooter f where f.company_id = c and f.fscreenid = p_id;
    perform app.insert_row('fl_datadelete', to_jsonb(d)) from public.fl_data d where d.company_id = c and d.fhid = p_id and d.fvchindex = p_type;
    perform app.insert_row('fl_screendatadelete', to_jsonb(s))
    from public.fl_screendata s where s.company_id = c and s.fscreenid in (select fbid from public.fl_data where company_id = c and fhid = p_id and fvchindex = p_type);

    delete from public.fl_header where company_id = c and hid = p_id;
    delete from public.fl_headerpost where company_id = c and fhid = p_id;
    delete from public.fl_screenfooter where company_id = c and fscreenid = p_id;
    execute format('delete from public.%I where company_id = $1 and fcustomid = $2', 'fl_customheader' || p_type) using c, p_id;
    delete from public.fl_attachheader where company_id = c and fattid = p_id;
    delete from public.fl_screendata where company_id = c and fscreenid in (select fbid from public.fl_data where company_id = c and fhid = p_id and fvchindex = p_type);
    execute format('delete from public.%I where company_id = $1 and feid in (select fbid from public.fl_data where company_id = $1 and fhid = $2 and fvchindex = $3)',
                   'fl_extrabody' || p_type) using c, p_id, p_type;
    delete from public.fl_billadjust where company_id = c and frefid in (select fbid from public.fl_data where company_id = c and fhid = p_id and fvchindex = p_type);
    delete from public.fl_data where company_id = c and fhid = p_id and fvchindex = p_type;
    if p_type = 3301 then
        delete from public.fl_salesorderstatus where company_id = c and fhid = p_id;
    end if;
    for key_ in select (e ->> 'p')::integer as p, (e ->> 'd')::date as d, (e ->> 'w')::integer as w from jsonb_array_elements(keys) e loop
        perform app.update_stock(c, key_.p, key_.d, key_.w);
    end loop;
    return jsonb_build_object('ok', true);
end
$$;

-- As 20270123000100_sales_account_per_line.sql, with each invoice line's link.
create or replace function public.voucher_input(p_company_id uuid, p_type integer, p_id integer)
returns jsonb
language plpgsql
stable
set search_path = ''
as $$
declare
    c     uuid := app.require_company(p_company_id);
    t     app.voucher_definitions;
    fr record;
    lines jsonb;
    custom jsonb;
    footer jsonb;
    extra jsonb;
    entry_cols text[] := array(select entry from app.calc_pairs() where entry not in ('ftaxableper', 'fcgstper', 'fsgstper', 'figstper', 'fcessper'));
begin
    select * into t from app.voucher_definitions where vindex = p_type;
    select d.*, h.fcurrency as h_currency, h.fcustomerorderno as h_orderno, h.fcustomerorderdate as h_orderdate,
           (select f.fscreenvalue15 from public.fl_screenfooter f where f.company_id = h.company_id and f.fscreenid = h.hid) as h_roundoff
    into fr
    from public.fl_header h join public.fl_data d on d.company_id = h.company_id and d.fhid = h.hid and d.ffirstrowflag <> 2 and d.fsuspendflg <> 2
    where h.company_id = c and h.hid = p_id and h.vind = p_type order by d.fseqid limit 1;
    if fr.fbid is null then
        return null;
    end if;
    -- Lines: entries (non-zero), description (fextra1), extras (non-empty, dates yyyy-MM-dd, the 1950 marker dropped).
    execute format($q$
        select coalesce(jsonb_agg(jsonb_build_object(
                   'productId', d.fprodid, 'unitId', d.funit, 'quantity', d.fqty, 'rate', d.frate, 'taxId', d.ftax,
                   'description', coalesce(e.fextra1, ''),
                   'entries', (select coalesce(jsonb_object_agg(k, (to_jsonb(s) ->> k)::float8), '{}') from unnest($3) k where coalesce((to_jsonb(s) ->> k)::float8, 0) <> 0),
                   'extras', (select coalesce(jsonb_object_agg(x.key, x.value #>> '{}'), '{}') from jsonb_each(to_jsonb(e) - 'company_id' - 'feid') x
                              where coalesce(x.value #>> '{}', '') not in ('', '0') and x.value #>> '{}' not like '1950-01-01%%' and x.value #>> '{}' not like '1900-01-01%%'),
                   'lineDebitAcc', d.fdebitacc, 'lineCreditAcc', d.fcreditacc,
                   'link', case when d.fvchindex = 3000 then d.flink1 else 0 end,
                   'linkOrder', case when d.fvchindex = 3000 and d.flink1 <> 0 then (select o.fvoucherno from public.fl_data o
                                     where o.company_id = d.company_id and o.fvchindex = 3301 and o.flink1 = d.flink1 and o.fsuspendflg <> 2 limit 1) end,
                   'partyId', d.fdebitacc, 'debit', case when d.fdebitamount < 0 then -d.fdebitamount else 0 end,
                   'credit', case when d.fdebitamount > 0 then d.fdebitamount else 0 end) order by d.fseqid), '[]')
        from public.fl_data d
        left join public.fl_screendata s on s.company_id = d.company_id and s.fscreenid = d.fbid
        left join public.%I e on e.company_id = d.company_id and e.feid = d.fbid
        where d.company_id = $1 and d.fhid = $2 and d.ffirstrowflag <> 2 and d.fsuspendflg <> 2 $q$, 'fl_extrabody' || p_type)
    into lines using c, p_id, entry_cols;
    execute format('select to_jsonb(x) - ''company_id'' - ''fcustomid'' from public.%I x where company_id = $1 and fcustomid = $2', 'fl_customheader' || p_type)
    into custom using c, p_id;
    -- (A date custom field reads back as yyyy-MM-dd, also when it was stored with a time.)
    select coalesce(jsonb_object_agg(regexp_replace(k.key, '^fcustom', ''),
               case when k.value #>> '{}' ~ '^\d{4}-\d{2}-\d{2}[T ]\d{2}:' then left(k.value #>> '{}', 10) else k.value #>> '{}' end), '{}') into custom
    from jsonb_each(coalesce(custom, '{}')) k where coalesce(k.value #>> '{}', '') not in ('', '0') and k.value #>> '{}' not like '1950-01-01%';
    select coalesce(jsonb_object_agg(g::text, (to_jsonb(f) ->> ('fscreenper' || g))::float8), '{}') into footer
    from public.fl_screenfooter f, generate_series(0, 14) g
    where f.company_id = c and f.fscreenid = p_id and coalesce((to_jsonb(f) ->> ('fscreenper' || g))::float8, 0) <> 0;
    if t.kind = 'inventory' then
        -- Each line's own account (the Sales / Purchase A/c side), for vouchers that choose it on each line.
        select coalesce(jsonb_agg(l - 'partyId' - 'debit' - 'credit' - 'lineDebitAcc' - 'lineCreditAcc'
                                  || jsonb_build_object('extras', (l -> 'extras') - 'fextra1',
                                                        'accountId', case when t.party_is_debit then l -> 'lineCreditAcc' else l -> 'lineDebitAcc' end)), '[]')
        into lines from jsonb_array_elements(lines) l;
    elsif t.kind = 'journal' then
        select coalesce(jsonb_agg(jsonb_build_object('partyId', l -> 'partyId', 'debit', l -> 'debit', 'credit', l -> 'credit', 'extras', l -> 'extras')), '[]')
        into lines from jsonb_array_elements(lines) l;
    else
        extra := lines -> 0 -> 'extras';
        lines := '[]';
    end if;
    return jsonb_build_object(
        'status', fr.fsuspendflg, 'financialYearId', fr.ffinid,
        'input', jsonb_build_object(
            'id', p_id, 'number', fr.fvoucherno, 'date', fr.fdate, 'dueDate', fr.fduedate,
            'partyId', case when t.party_is_debit then fr.fdebitacc else fr.fcreditacc end,
            'accountId', case when t.party_is_debit then fr.fcreditacc else fr.fdebitacc end,
            'placeOfSupplyId', fr.fstate, 'shipToId', fr.fshipto, 'addShipping', fr.fshipto > 0, 'paymentTermsId', fr.fpaymentterms,
            'priceBookId', fr.fpricebookid, 'costCenterId', fr.fcostcenter, 'warehouseId', fr.fwarehouse, 'currencyId', fr.h_currency,
            'updateStock', fr.finvupdate = 1, 'roundOff', coalesce(fr.h_roundoff, 0), 'customerOrderNo', coalesce(fr.h_orderno, ''),
            'customerOrderDate', fr.h_orderdate, 'custom', custom, 'footer', footer, 'lines', lines,
            'amount', case when t.kind = 'cashbank' then fr.fgross else 0 end, 'extras', coalesce(extra, '{}'),
            'adjustments', (select coalesce(jsonb_agg(jsonb_build_object('billNo', b.fref, 'amount', abs(b.famount)) order by b.fref), '[]')
                            from public.fl_billadjust b join public.fl_data d on d.company_id = b.company_id and d.fbid = b.frefid
                            where b.company_id = c and d.fhid = p_id and d.fvchindex = p_type and b.freftype = 3),
            'remainderOnAccount', case when t.kind = 'inventory' then true else not exists (
                select 1 from public.fl_billadjust b join public.fl_data d on d.company_id = b.company_id and d.fbid = b.frefid
                where b.company_id = c and d.fhid = p_id and d.fvchindex = p_type and b.freftype = 1) end));
end
$$;
