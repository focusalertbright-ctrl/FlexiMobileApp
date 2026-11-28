-- A save sent twice makes one voucher. The app gives every voucher it is making a request id (once per form or POS
-- payment) and sends it with each try; save_voucher_once / save_pos_bill_once remember the answer of a save that worked
-- under (company, kind, request id). The same request again (a second tap, or a retry after the answer was lost on a
-- bad connection) gets the first answer back instead of a second voucher. Two copies arriving at the same moment are
-- taken one after the other (an advisory lock on the request): the second sees the first's answer.
--
-- A voucher's request sent again with other content (the save worked, the answer was lost, the user changed the form
-- and saved again) is applied as an edit of the voucher it made, so the change is kept and still no second voucher is
-- made. A POS bill cannot be edited: its request again always answers with the bill already saved.
--
-- save_voucher and save_pos_bill are unchanged (other functions call them, an older app still does); answers that did
-- not save (errors, a stock question) are not remembered, so the same request may be tried again. Answers are kept two
-- days.

create table app_private.saved_requests (
    company_id  uuid not null references public.companies (id) on delete cascade,
    kind        text not null,               -- 'voucher' / 'pos_bill'
    request_id  uuid not null,
    input_hash  text not null,               -- what was sent (without the stock-question flag)
    result      jsonb not null,
    created_at  timestamptz not null default now(),
    primary key (company_id, kind, request_id)
);
alter table app_private.saved_requests enable row level security;
revoke all on app_private.saved_requests from public, anon, authenticated;

-- The answer saved for this request ({hash, result}), or null. Waits first for a copy of the same request still
-- running (the lock is held to the end of the transaction, so the copy's answer is there when it is let go).
create or replace function app.request_answer(p_company uuid, p_kind text, p_request uuid)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
begin
    perform app.require_company(p_company);
    perform pg_advisory_xact_lock(hashtextextended(p_company::text || '/' || p_kind || '/' || p_request::text, 0));
    return (select jsonb_build_object('hash', r.input_hash, 'result', r.result) from app_private.saved_requests r
            where r.company_id = p_company and r.kind = p_kind and r.request_id = p_request);
end
$$;

-- Remembers the answer of a request that saved (and lets go of answers older than two days).
create or replace function app.remember_answer(p_company uuid, p_kind text, p_request uuid, p_hash text, p_result jsonb)
returns void
language plpgsql
security definer
set search_path = ''
as $$
begin
    perform app.require_company(p_company);
    insert into app_private.saved_requests (company_id, kind, request_id, input_hash, result)
    values (p_company, p_kind, p_request, p_hash, p_result)
    on conflict (company_id, kind, request_id) do update set input_hash = excluded.input_hash, result = excluded.result, created_at = now();
    delete from app_private.saved_requests where company_id = p_company and created_at < now() - interval '2 days';
end
$$;

revoke all on function app.request_answer(uuid, text, uuid), app.remember_answer(uuid, text, uuid, text, jsonb) from public, anon;
grant execute on function app.request_answer(uuid, text, uuid), app.remember_answer(uuid, text, uuid, text, jsonb) to authenticated;

-- public.save_voucher, once per request (p_request_id null: as save_voucher).
create or replace function public.save_voucher_once(p_company_id uuid, p_type integer, p_input jsonb, p_suspend boolean default false,
    p_request_id uuid default null)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    prev  jsonb;
    input jsonb := coalesce(p_input, '{}');
    hash_ text := md5((input - 'confirmNegativeStock')::text || '/' || p_type || '/' || coalesce(p_suspend, false)::text);
    r     jsonb;
begin
    if p_request_id is null then
        return public.save_voucher(p_company_id, p_type, input, p_suspend);
    end if;
    prev := app.request_answer(p_company_id, 'voucher', p_request_id);
    if prev is not null then
        if prev ->> 'hash' = hash_ then
            return (prev -> 'result') || jsonb_build_object('repeated', true);
        end if;
        -- Saved before, then changed: an edit of the voucher it made.
        input := input || jsonb_build_object('id', (prev -> 'result' ->> 'id')::integer);
    end if;
    r := public.save_voucher(p_company_id, p_type, input, p_suspend);
    if coalesce((r ->> 'ok')::boolean, false) then
        perform app.remember_answer(p_company_id, 'voucher', p_request_id, hash_, r);
    end if;
    return r;
end
$$;

-- public.save_pos_bill, once per request.
create or replace function public.save_pos_bill_once(p_company_id uuid, p_input jsonb, p_request_id uuid default null)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    prev jsonb;
    r    jsonb;
begin
    if p_request_id is null then
        return public.save_pos_bill(p_company_id, p_input);
    end if;
    prev := app.request_answer(p_company_id, 'pos_bill', p_request_id);
    if prev is not null then
        return (prev -> 'result') || jsonb_build_object('repeated', true);
    end if;
    r := public.save_pos_bill(p_company_id, p_input);
    if coalesce((r ->> 'ok')::boolean, false) then
        perform app.remember_answer(p_company_id, 'pos_bill', p_request_id, md5(coalesce(p_input, '{}')::text), r);
    end if;
    return r;
end
$$;

revoke all on function public.save_voucher_once(uuid, integer, jsonb, boolean, uuid), public.save_pos_bill_once(uuid, jsonb, uuid) from public, anon;
grant execute on function public.save_voucher_once(uuid, integer, jsonb, boolean, uuid), public.save_pos_bill_once(uuid, jsonb, uuid) to authenticated;
