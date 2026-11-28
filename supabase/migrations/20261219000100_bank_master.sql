-- Bank Master on the phone (Masters › Banks): the company's bank accounts, and the one printed on Sales Invoices.
--
-- fl_bankmaster as the desktop / web keep it (Name, Account Number, IFSC Code, Bank Name, Bank Branch, Address),
-- with "Print on Sales Invoice" (fprintoninvoice 1): at most one bank has it, and the A4 Sales Invoice prints its
-- details (the only bank prints when none is marked). Rights: "Bank Master" add / edit / delete.

alter table public.fl_bankmaster add column if not exists fprintoninvoice integer not null default 0;

-- p_input: {id (0: new), name, accountNo, ifsc, bankName, branch, address, printOnInvoice}. Returns {ok, id} or
-- {ok: false, errors / message}.
create or replace function public.save_bank_master(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c      uuid := app.require_company(p_company_id);
    i      jsonb := coalesce(p_input, '{}');
    id_    integer := coalesce((i ->> 'id')::integer, 0);
    name_  text := btrim(coalesce(i ->> 'name', ''));
    acc    text := upper(regexp_replace(coalesce(i ->> 'accountNo', ''), '\s', '', 'g'));
    ifsc   text := upper(btrim(coalesce(i ->> 'ifsc', '')));
    bank   text := btrim(coalesce(i ->> 'bankName', ''));
    branch text := btrim(coalesce(i ->> 'branch', ''));
    addr   text := btrim(coalesce(i ->> 'address', ''));
    print_ boolean := coalesce((i ->> 'printOnInvoice')::boolean, false);
    errs   jsonb := '{}';
    me     record;
    now_   timestamp := (now() at time zone 'Asia/Kolkata');
begin
    if not app.has_right(c, 'Bank Master', case when id_ > 0 then 'edit' else 'add' end) then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to ' || case when id_ > 0 then 'edit' else 'add' end || ' banks.');
    end if;
    if name_ = '' then errs := errs || jsonb_build_object('name', 'Enter Name');
    elsif length(name_) > 100 then errs := errs || jsonb_build_object('name', 'Maximum length is 100 characters.');
    elsif exists (select 1 from public.fl_bankmaster where company_id = c and fmasterid <> id_ and fmasterid <> 0 and lower(btrim(fname)) = lower(name_)) then
        errs := errs || jsonb_build_object('name', 'Duplicate Name Found.');
    end if;
    if acc = '' then errs := errs || jsonb_build_object('accountNo', 'Enter Account Number');
    elsif acc !~ '^[A-Z0-9]{6,30}$' then errs := errs || jsonb_build_object('accountNo', 'Enter the account number: 6 to 30 letters or digits.');
    end if;
    if ifsc = '' then errs := errs || jsonb_build_object('ifsc', 'Enter IFSC Code');
    elsif ifsc !~ '^[A-Z]{4}0[A-Z0-9]{6}$' then errs := errs || jsonb_build_object('ifsc', 'An IFSC code has 11 characters, like SBIN0001234.');
    end if;
    if bank = '' then errs := errs || jsonb_build_object('bankName', 'Enter Bank Name'); end if;
    if length(bank) > 100 then errs := errs || jsonb_build_object('bankName', 'Maximum length is 100 characters.'); end if;
    if branch = '' then errs := errs || jsonb_build_object('branch', 'Enter Bank Branch'); end if;
    if length(branch) > 100 then errs := errs || jsonb_build_object('branch', 'Maximum length is 100 characters.'); end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;
    select * into me from app.manishee_user(c);
    if id_ > 0 then
        update public.fl_bankmaster set fname = name_, faccno = acc, fifsccode = ifsc, fbkname = bank, fbkbranch = branch, fbkaddress = addr,
            fprintoninvoice = case when print_ then 1 else 0 end, flasteditdt = now_::date, flastedittime = now_
        where company_id = c and fmasterid = id_;
        if not found then
            return jsonb_build_object('ok', false, 'message', 'Bank not found.');
        end if;
    else
        insert into public.fl_bankmaster (company_id, fmasterid, fname, faccno, fifsccode, fbkname, fbkbranch, fbkaddress, fuser, fcreationdt, fcreationtime,
                                          flasteditdt, flastedittime, fprintoninvoice)
        values (c, null, name_, acc, ifsc, bank, branch, addr, coalesce(me.user_id, 1), now_::date, now_, now_::date, now_, case when print_ then 1 else 0 end)
        returning fmasterid into id_;
    end if;
    -- One bank prints on invoices.
    if print_ then
        update public.fl_bankmaster set fprintoninvoice = 0 where company_id = c and fmasterid <> id_ and fprintoninvoice <> 0;
    end if;
    return jsonb_build_object('ok', true, 'id', id_);
end
$$;

create or replace function public.delete_bank_master(p_company_id uuid, p_id integer)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not app.has_right(c, 'Bank Master', 'delete') then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to delete banks.');
    end if;
    delete from public.fl_bankmaster where company_id = c and fmasterid = p_id and fmasterid <> 0;
    if not found then
        return jsonb_build_object('ok', false, 'message', 'Bank not found.');
    end if;
    return jsonb_build_object('ok', true);
end
$$;

revoke all on function public.save_bank_master(uuid, jsonb), public.delete_bank_master(uuid, integer) from public, anon;
grant execute on function public.save_bank_master(uuid, jsonb), public.delete_bank_master(uuid, integer) to authenticated;

-- The zero-value template of fl_bankmaster now has the new column (app.insert_row).
select app.refresh_zero_rows();
