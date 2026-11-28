-- An Exempted Purchase account, as Exempted Sales on the sales side: in every company without one and the template (new
-- companies copy it). A copy of the company's purchase account (the first of type Purchase, 16) under its group, as
-- save_account adds an account: master row, header, custom and attach rows, and its place in the group's sequence.
-- The app gives a voucher on it the Exempted tax on every line.

do $$
declare
    p    record;
    id_  integer;
    now_ timestamp;
begin
    for p in
        select distinct on (m.company_id) m.company_id, to_jsonb(m) as row_, m.fmasterid, m.fgrpid
        from public.fl_customermaster m
        where m.fisgrp = 0 and m.faccountype = 16 and m.fmasterid > 0
          and not exists (select 1 from public.fl_customermaster x
                          where x.company_id = m.company_id and lower(btrim(x.fname)) = 'exempted purchase')
        order by m.company_id, m.fmasterid
    loop
        select (now() at time zone time_zone)::timestamp into now_ from public.companies where id = p.company_id;
        id_ := app.next_company_id(p.company_id, 'fl_customermaster');
        perform app.insert_row('fl_customermaster', p.row_ || jsonb_build_object(
            'fmasterid', id_, 'fheaderid', id_, 'fcustomid', id_, 'fattid', id_, 'fname', 'Exempted Purchase', 'fcode', '',
            'fprintname', 'Exempted Purchase', 'fdefaultacc', 0));
        perform app.insert_row('fl_customerheader', jsonb_build_object('company_id', p.company_id, 'fheaderid', id_, 'fuser', 1, 'fuserc', 1,
            'fstatus', 1, 'fcreationdt', now_::date, 'fcreationtime', now_, 'flasteditdt', now_::date, 'flastedittime', now_));
        perform app.insert_row('fl_customermastercustom', jsonb_build_object('company_id', p.company_id, 'fcustomid', id_));
        perform app.insert_row('fl_customermasterattach', jsonb_build_object('company_id', p.company_id, 'fattid', id_));
        perform app.insert_in_sequence(p.company_id, 'fl_customermaster', id_, p.fgrpid);
    end loop;
end
$$;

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
