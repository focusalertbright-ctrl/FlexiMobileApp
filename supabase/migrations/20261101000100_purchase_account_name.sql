-- The purchase account PA/C is named Purchase A/c, in every company that has it and the template (new companies copy
-- it). A company that already has an account of the new name is left as it is.

update public.fl_customermaster m set fname = 'Purchase A/c'
where m.fisgrp = 0 and upper(btrim(m.fname)) = 'PA/C'
  and not exists (select 1 from public.fl_customermaster x where x.company_id = m.company_id and lower(btrim(x.fname)) = 'purchase a/c');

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
