-- Voucher e-mail to the customer (the desktop's Email Print Settings and Report.btn_send_Click), voucher-wise:
--
--  * Settings per voucher type in public.fl_emailprintsettings (the desktop's table): fusername = the Gmail address it is
--    sent from, factive = on, femailtype 1, fcol1 = 1 ask "Do you want to send a mail to the customer?" after saving,
--    0 send at once; fcol7 subject, fcol8 message ({type} {number} {date} {amount} {customer} {company}). The Gmail app
--    password is a company secret ('fl_emailprintsettings.fpassword:<type>'), never readable through the API.
--  * Every mail of a voucher in public.fl_vouchermail: fstatus 0 not sent (the user said No, or there was no e-mail),
--    1 sent, 2 failed (ferror). Not-sent and failed ones stay to be sent later (More › Mails not sent).
--  * A sent mail counts on the voucher as the desktop does (fl_data.faddition5 + 1), and voucher_page gives the
--    register a mail flag: 1 sent, 2 not sent / failed, 0 never asked.
--
-- The mail itself goes from the voucher-mail Edge Function (Gmail SMTP 465): it calls voucher_mail_job with the
-- user's token (rights checked here), then voucher_mail_secret / voucher_mail_result with the service key.

-- ---------------------------------------------------------------- the mails of a voucher

create table public.fl_vouchermail (
    company_id  uuid not null default app.current_company_id() references public.companies (id) on delete cascade,
    fid         integer not null,
    fvchindex   integer not null,
    fhid        integer not null,
    fvno        text not null default '',
    fparty      text not null default '',
    fto         text not null default '',
    fstatus     smallint not null default 0 check (fstatus in (0, 1, 2)),
    ferror      text not null default '',
    fcreated    timestamptz not null default now(),
    fsent       timestamptz,
    fuser       uuid default auth.uid(),
    constraint fl_vouchermail_pkey primary key (company_id, fid)
);
create trigger fl_vouchermail_id before insert on public.fl_vouchermail for each row execute function app.assign_company_id_seq('fid');
create index fl_vouchermail_voucher_idx on public.fl_vouchermail (company_id, fvchindex, fhid);
create index fl_vouchermail_open_idx on public.fl_vouchermail (company_id, fcreated desc) where fstatus <> 1;

alter table public.fl_vouchermail enable row level security;
revoke all on public.fl_vouchermail from anon, authenticated;
grant select, insert, update, delete on public.fl_vouchermail to authenticated;
create policy fl_vouchermail_select on public.fl_vouchermail for select to authenticated using (company_id = (select app.current_company_id()));
create policy fl_vouchermail_insert on public.fl_vouchermail for insert to authenticated with check (company_id = (select app.current_company_id()));
create policy fl_vouchermail_update on public.fl_vouchermail for update to authenticated
    using (company_id = (select app.current_company_id())) with check (company_id = (select app.current_company_id()));
create policy fl_vouchermail_delete on public.fl_vouchermail for delete to authenticated using (company_id = (select app.current_company_id()));
insert into app.tenant_tables (table_name, kind) values ('fl_vouchermail', 'transaction') on conflict do nothing;
-- Read-only (plan ended) companies do not write here either, as every fl_ table.
create trigger subscription_guard before insert or update or delete on public.fl_vouchermail
    for each statement execute function app.guard_company_write();

-- ---------------------------------------------------------------- settings

create or replace function app.mail_secret_key(p_type integer)
returns text
language sql
immutable
set search_path = ''
as $$
    select 'fl_emailprintsettings.fpassword:' || p_type
$$;

-- The e-mail settings of every voucher type that has any: [{type, from, active, ask, subject, body, hasPassword}].
create or replace function public.voucher_mail_settings(p_company_id uuid)
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return coalesce((
        select jsonb_agg(jsonb_build_object(
                   'type', s.fvoucherindex,
                   'from', s.fusername,
                   'active', s.factive = 1,
                   'ask', s.fcol1 = 1,
                   'subject', s.fcol7,
                   'body', s.fcol8,
                   'hasPassword', exists (select 1 from app_private.company_secrets k
                                          where k.company_id = c and k.key = app.mail_secret_key(s.fvoucherindex) and k.value <> ''))
               order by s.fvoucherindex)
        from public.fl_emailprintsettings s
        where s.company_id = c and s.femailtype = 1
    ), '[]'::jsonb);
end
$$;

-- Saves a voucher type's e-mail settings (owner or admin). p_password null or blank keeps the one stored.
create or replace function public.save_voucher_mail_setting(p_company_id uuid, p_type integer, p_from text, p_password text,
                                                            p_active boolean, p_ask boolean, p_subject text, p_body text)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c     uuid := app.require_company(p_company_id);
    addr  text := lower(btrim(coalesce(p_from, '')));
    pass  text := replace(btrim(coalesce(p_password, '')), ' ', '');
begin
    if app.current_company_role() not in ('owner', 'admin') then
        return jsonb_build_object('ok', false, 'message', 'Only the owner or an admin changes e-mail settings.');
    end if;
    if not exists (select 1 from app.voucher_definitions d where d.vindex = p_type) then
        return jsonb_build_object('ok', false, 'message', 'Unknown voucher type.');
    end if;
    if coalesce(p_active, false) and addr !~ '^[^@\s]+@[^@\s]+\.[^@\s]+$' then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('from', 'Enter the Gmail address mails are sent from'));
    end if;
    if coalesce(p_active, false) and pass = '' and not exists (
        select 1 from app_private.company_secrets k where k.company_id = c and k.key = app.mail_secret_key(p_type) and k.value <> '') then
        return jsonb_build_object('ok', false, 'errors', jsonb_build_object('password', 'Enter the Gmail app password'));
    end if;
    update public.fl_emailprintsettings
    set fusername = addr, factive = case when coalesce(p_active, false) then 1 else 0 end, fcol1 = case when coalesce(p_ask, true) then 1 else 0 end,
        fcol7 = left(coalesce(p_subject, ''), 200), fcol8 = left(coalesce(p_body, ''), 4000)
    where company_id = c and fvoucherindex = p_type and femailtype = 1;
    if not found then
        insert into public.fl_emailprintsettings (company_id, fvoucherindex, fusername, factive, femailtype, fcol1, fcol2, fcol3, fcol4, fcol5,
                                                  fcol6, fcol7, fcol8, fcol9, fcol10)
        values (c, p_type, addr, case when coalesce(p_active, false) then 1 else 0 end, 1, case when coalesce(p_ask, true) then 1 else 0 end,
                0, 0, 0, 0, '', left(coalesce(p_subject, ''), 200), left(coalesce(p_body, ''), 4000), '', '');
    end if;
    if pass <> '' then
        insert into app_private.company_secrets (company_id, key, value, updated_at) values (c, app.mail_secret_key(p_type), pass, now())
        on conflict (company_id, key) do update set value = excluded.value, updated_at = now();
    end if;
    return jsonb_build_object('ok', true);
end
$$;

-- ---------------------------------------------------------------- not sent

-- Records a voucher's mail as not sent (the user said No, or there is no address yet): one open row a voucher.
create or replace function public.voucher_mail_later(p_company_id uuid, p_type integer, p_id integer, p_to text default '')
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c     uuid := app.require_company(p_company_id);
    item  text := (select d.rights_item from app.voucher_definitions d where d.vindex = p_type);
    vno   text;
    party text;
begin
    if item is null or not (app.has_right(c, item, 'add') or app.has_right(c, item, 'edit') or app.has_right(c, item, 'print')) then
        raise exception 'You don''t have rights to %.', coalesce(item, 'this voucher') using errcode = '42501';
    end if;
    select v.vno, v.party into vno, party from public.flview_voucherlist v where v.company_id = c and v.vind = p_type and v.hid = p_id;
    if vno is null then
        return jsonb_build_object('ok', false, 'message', 'The voucher was not found.');
    end if;
    if exists (select 1 from public.fl_vouchermail m where m.company_id = c and m.fvchindex = p_type and m.fhid = p_id and m.fstatus <> 1) then
        update public.fl_vouchermail m set fto = coalesce(nullif(btrim(p_to), ''), m.fto), fvno = vno, fparty = coalesce(party, '')
        where m.company_id = c and m.fvchindex = p_type and m.fhid = p_id and m.fstatus <> 1;
    else
        insert into public.fl_vouchermail (company_id, fvchindex, fhid, fvno, fparty, fto, fstatus)
        values (c, p_type, p_id, vno, coalesce(party, ''), btrim(coalesce(p_to, '')), 0);
    end if;
    return jsonb_build_object('ok', true);
end
$$;

-- Mails not sent or failed, of vouchers still there, newest first.
create or replace function public.voucher_mails_open(p_company_id uuid)
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return coalesce((
        select jsonb_agg(jsonb_build_object(
                   'id', m.fid, 'type', m.fvchindex, 'voucherId', m.fhid, 'number', v.vno, 'party', coalesce(v.party, ''),
                   'date', v.fdate, 'net', v.net, 'to', m.fto, 'status', m.fstatus, 'error', m.ferror, 'at', m.fcreated)
               order by m.fcreated desc)
        from public.fl_vouchermail m
        join public.flview_voucherlist v on v.company_id = m.company_id and v.vind = m.fvchindex and v.hid = m.fhid
        where m.company_id = c and m.fstatus <> 1
          and app.has_right(c, (select d.rights_item from app.voucher_definitions d where d.vindex = m.fvchindex), 'view')
    ), '[]'::jsonb);
end
$$;

-- Drops a not-sent mail from the list (it is not going to be sent).
create or replace function public.voucher_mail_dismiss(p_company_id uuid, p_mail_id integer)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    delete from public.fl_vouchermail m where m.company_id = c and m.fid = p_mail_id and m.fstatus <> 1;
    return jsonb_build_object('ok', found);
end
$$;

-- ---------------------------------------------------------------- sending (the Edge Function)

-- With the user's token: checks the voucher type's Print right and its settings, and makes (or takes) the voucher's open
-- mail row. p_test: a test mail of the type's settings to its own address (owner / admin; no voucher).
-- {send: true, mailId, from, to, subject, body, number, party} or {send: false, message}.
create or replace function public.voucher_mail_job(p_company_id uuid, p_type integer, p_id integer, p_to text, p_test boolean default false)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    c      uuid := app.require_company(p_company_id);
    def    record;
    s      public.fl_emailprintsettings;
    v      record;
    addr   text := lower(btrim(coalesce(p_to, '')));
    mail   integer;
    cname  text;
begin
    select d.rights_item, d.title into def from app.voucher_definitions d where d.vindex = p_type;
    if def.rights_item is null then
        return jsonb_build_object('send', false, 'message', 'Unknown voucher type.');
    end if;
    select * into s from public.fl_emailprintsettings e where e.company_id = c and e.fvoucherindex = p_type and e.femailtype = 1;
    if s.fusername is null or s.fusername = '' or not exists (
        select 1 from app_private.company_secrets k where k.company_id = c and k.key = app.mail_secret_key(p_type) and k.value <> '') then
        return jsonb_build_object('send', false, 'message', 'E-mail is not set up for this voucher (More › Company › E-mail settings).');
    end if;
    select coalesce(nullif(d.fname, ''), co.name) into cname
    from public.companies co left join public.fl_companydetails d on d.company_id = co.id where co.id = c limit 1;
    if coalesce(p_test, false) then
        if app.current_company_role() not in ('owner', 'admin') then
            return jsonb_build_object('send', false, 'message', 'Only the owner or an admin sends a test mail.');
        end if;
        return jsonb_build_object('send', true, 'test', true, 'from', s.fusername, 'to', s.fusername, 'company', cname,
                                  'subject', cname || ': test e-mail', 'body', 'E-mail for ' || def.title || ' works.');
    end if;
    if s.factive <> 1 then
        return jsonb_build_object('send', false, 'message', 'E-mail is turned off for this voucher (More › Company › E-mail settings).');
    end if;
    if not app.has_right(c, def.rights_item, 'print') and not app.has_right(c, def.rights_item, 'add') then
        raise exception 'You don''t have rights to %.', def.rights_item using errcode = '42501';
    end if;
    if addr !~ '^[^@\s]+@[^@\s]+\.[^@\s]+$' then
        return jsonb_build_object('send', false, 'message', 'Enter a valid e-mail address.');
    end if;
    select x.vno, x.party, x.fdate, x.net into v from public.flview_voucherlist x where x.company_id = c and x.vind = p_type and x.hid = p_id;
    if v.vno is null then
        return jsonb_build_object('send', false, 'message', 'The voucher was not found.');
    end if;
    select m.fid into mail from public.fl_vouchermail m
    where m.company_id = c and m.fvchindex = p_type and m.fhid = p_id and m.fstatus <> 1 order by m.fid limit 1;
    if mail is null then
        insert into public.fl_vouchermail (company_id, fvchindex, fhid, fvno, fparty, fto, fstatus)
        values (c, p_type, p_id, v.vno, coalesce(v.party, ''), addr, 0) returning fid into mail;
    else
        update public.fl_vouchermail m set fto = addr, fvno = v.vno, fparty = coalesce(v.party, '') where m.company_id = c and m.fid = mail;
    end if;
    return jsonb_build_object('send', true, 'mailId', mail, 'from', s.fusername, 'to', addr, 'company', cname,
                              'type', def.title, 'number', v.vno, 'party', coalesce(v.party, ''), 'date', v.fdate, 'net', v.net,
                              'subject', s.fcol7, 'body', s.fcol8);
end
$$;

-- Service key only: the Gmail app password of the type.
create or replace function public.voucher_mail_secret(p_company_id uuid, p_type integer)
returns text
language sql
stable
security definer
set search_path = ''
as $$
    select k.value from app_private.company_secrets k where k.company_id = p_company_id and k.key = app.mail_secret_key(p_type)
$$;

-- Service key only: the outcome of a send. Sent: the row is flagged and the voucher's e-mail count (faddition5) goes up.
create or replace function public.voucher_mail_result(p_company_id uuid, p_mail_id integer, p_ok boolean, p_error text default '')
returns void
language plpgsql
security definer
set search_path = ''
as $$
declare
    m public.fl_vouchermail;
begin
    update public.fl_vouchermail x
    set fstatus = case when p_ok then 1 else 2 end, ferror = case when p_ok then '' else left(coalesce(p_error, ''), 500) end,
        fsent = case when p_ok then now() else x.fsent end
    where x.company_id = p_company_id and x.fid = p_mail_id
    returning * into m;
    if p_ok and m.fid is not null then
        update public.fl_data d set faddition5 = coalesce(d.faddition5, 0) + 1
        where d.company_id = p_company_id and d.fhid = m.fhid and d.fvchindex = m.fvchindex;
    end if;
end
$$;

revoke all on function app.mail_secret_key(integer) from public, anon;
revoke all on function public.voucher_mail_settings(uuid), public.save_voucher_mail_setting(uuid, integer, text, text, boolean, boolean, text, text),
    public.voucher_mail_later(uuid, integer, integer, text), public.voucher_mails_open(uuid), public.voucher_mail_dismiss(uuid, integer),
    public.voucher_mail_job(uuid, integer, integer, text, boolean),
    public.voucher_mail_secret(uuid, integer), public.voucher_mail_result(uuid, integer, boolean, text) from public, anon, authenticated;
grant execute on function public.voucher_mail_settings(uuid), public.save_voucher_mail_setting(uuid, integer, text, text, boolean, boolean, text, text),
    public.voucher_mail_later(uuid, integer, integer, text), public.voucher_mails_open(uuid), public.voucher_mail_dismiss(uuid, integer),
    public.voucher_mail_job(uuid, integer, integer, text, boolean) to authenticated;
grant execute on function public.voucher_mail_secret(uuid, integer), public.voucher_mail_result(uuid, integer, boolean, text) to service_role;

-- ---------------------------------------------------------------- the register's mail flag

drop function if exists public.voucher_page(uuid, integer, integer, text, text, integer, integer);
create function public.voucher_page(p_company_id uuid, p_type integer, p_year integer, p_query text default '',
    p_after_key text default null, p_after_id integer default null, p_limit integer default 40)
returns table (id integer, number text, fdate date, party text, net double precision, status integer, sort_key text, mail integer)
language plpgsql
stable
set search_path = ''
as $$
declare
    c          uuid := app.require_company(p_company_id);
    item       text := (select d.rights_item from app.voucher_definitions d where d.vindex = p_type);
    q          text := btrim(coalesce(p_query, ''));
    pat        text := case when q = '' then null else '%' || replace(replace(replace(q, '\', '\\'), '%', '\%'), '_', '\_') || '%' end;
    lim        integer := least(greatest(coalesce(p_limit, 40), 1), 200);
    after_date date;
    after_sort text;
begin
    if item is null then
        raise exception 'Unknown voucher type %.', p_type using errcode = '22023';
    end if;
    if not (app.has_right(c, item, 'view') or app.has_right(c, item, 'add')) then
        raise exception 'You don''t have rights to %.', item using errcode = '42501';
    end if;
    if p_after_key is not null then
        if p_after_key !~ '^\d{4}-\d{2}-\d{2}\|' then
            raise exception 'Bad page cursor.' using errcode = '22023';
        end if;
        after_date := left(p_after_key, 10)::date;
        after_sort := substr(p_after_key, 12);
    end if;
    return query
    select v.hid::integer, v.vno::text, v.fdate::date, v.party::text, v.net::double precision, v.status::integer,
           (to_char(v.fdate, 'YYYY-MM-DD') || '|' || v.sort_key)::text,
           coalesce((select case when bool_or(m.fstatus = 1) then 1 else 2 end from public.fl_vouchermail m
                     where m.company_id = c and m.fvchindex = p_type and m.fhid = v.hid), 0)::integer
    from public.flview_voucherlist v
    where v.company_id = c and v.vind = p_type and v.ffinid = p_year
      and (pat is null or v.vno ilike pat or v.party ilike pat)
      and (after_date is null or (v.fdate, v.sort_key, v.hid) < (after_date, after_sort, p_after_id))
    order by v.fdate desc, v.sort_key desc, v.hid desc
    limit lim;
end
$$;

revoke all on function public.voucher_page(uuid, integer, integer, text, text, integer, integer) from public, anon;
grant execute on function public.voucher_page(uuid, integer, integer, text, text, integer, integer) to authenticated;

-- The isolation guard after every migration.
do $$
declare
    problems text;
begin
    select string_agg(object || ': ' || problem, E'\n') into problems from app.tenant_isolation_problems() where object like 'fl_vouchermail%';
    if problems is not null then
        raise exception E'Company isolation check failed:\n%', problems;
    end if;
end
$$;
