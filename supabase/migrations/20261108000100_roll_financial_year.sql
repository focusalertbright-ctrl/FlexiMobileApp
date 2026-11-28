-- The next financial year is created when it arrives. When the company's today (its time zone) is past the end of
-- its latest financial year, the years that follow are created up to the one holding today (each 12 months from the
-- day after the last one ends, named and coded as the existing ones: "(01/04/2027) - (31/03/2028)", 2027) and that
-- year becomes the working year (fl_companydetails.ffyear). Only then: a working year switched back by hand stays.
-- Voucher numbering follows by itself (app.voucher_numbering rolls it forward).

-- Returns {ok: true, created: [names], yearId, year} (created empty when nothing was due).
create or replace function public.roll_financial_year(p_company_id uuid)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c       uuid := app.require_company(p_company_id);
    today   date;
    last_   record;
    st      date;
    en      date;
    id_     integer;
    made    jsonb := '[]';
    me      record;
    now_    timestamp;
begin
    select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = c;
    today := now_::date;
    select fmasterid, fstdate, fenddt into last_ from public.fl_finacialyear where company_id = c and fmasterid <> 0 order by fenddt desc limit 1;
    if last_.fmasterid is not null and today > last_.fenddt then
        select * into me from app.manishee_user(c);
        en := last_.fenddt;
        while today > en and jsonb_array_length(made) < 20 loop
            st := en + 1;
            en := (st + interval '1 year')::date - 1;
            id_ := app.next_company_id(c, 'fl_finacialyear');
            insert into public.fl_finacialyear (company_id, fmasterid, fseqid, fname, fcode, fgrpid, fstdate, fenddt, fopenended, fuser, fstatus,
                                                fcreationdt, fcreationtime, flasteditdt, flastedittime)
            values (c, id_, coalesce((select max(fseqid) from public.fl_finacialyear where company_id = c), 0) + 1,
                    format('(%s) - (%s)', to_char(st, 'DD/MM/YYYY'), to_char(en, 'DD/MM/YYYY')), to_char(st, 'YYYY'), 1, st, en, 1,
                    coalesce(me.user_id, 1), 1, today, now_, today, now_);
            made := made || to_jsonb(format('(%s) - (%s)', to_char(st, 'DD/MM/YYYY'), to_char(en, 'DD/MM/YYYY')));
        end loop;
        update public.fl_companydetails set ffyear = id_ where company_id = c and fmasterid = 1;
    end if;
    return jsonb_build_object('ok', true, 'created', made,
        'yearId', (select ffyear from public.fl_companydetails where company_id = c and fmasterid = 1),
        'year', (select f.fname from public.fl_finacialyear f join public.fl_companydetails d on d.company_id = f.company_id and d.ffyear = f.fmasterid
                 where f.company_id = c and d.fmasterid = 1));
end
$$;

revoke all on function public.roll_financial_year(uuid) from public, anon;
grant execute on function public.roll_financial_year(uuid) to authenticated;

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
