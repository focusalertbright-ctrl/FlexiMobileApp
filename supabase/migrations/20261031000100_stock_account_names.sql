-- The trading accounts Opening Stock P/L and Closing Stock P/L (default accounts 21 / 22) are named Opening Stock and
-- Closing Stock, in every company and the template (new companies copy it). Opening / Closing Stock B/S keep their names.
-- A company that renamed them, or already has an account of the new name, is left as it is.

update public.fl_customermaster m set fname = n.new_name
from (values (21, 'Opening Stock P/L', 'Opening Stock'), (22, 'Closing Stock P/L', 'Closing Stock')) n (id, old_name, new_name)
where m.fmasterid = n.id and m.fdefaultacc <> 0 and m.fname = n.old_name
  and not exists (select 1 from public.fl_customermaster x where x.company_id = m.company_id and lower(btrim(x.fname)) = lower(n.new_name));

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
