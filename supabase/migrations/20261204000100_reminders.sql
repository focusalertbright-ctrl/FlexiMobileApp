-- Reminders (Master › Reminder: frm_remainders / the web's ReminderService; fl_remainder) for the app, and the due list
-- behind its notification bell (Form1's dgv_remender: GetRemenderData, and its button: dgv_remender_CellClick).
--
-- save_reminder: rights Reminder add / edit, Name required (70), no duplicate among live reminders, Description (1000),
-- Reminder Date, Periodic 1-5 (Weekly, Monthly, Quarterly, Annually, Biannually: cmb_periodic's index), Reminder
-- Before (whole days, no negatives). As the desktop: fperiodicremainderdate is the day of saving, fflags 1, flastdate 31.
--
-- due_reminders: the live reminders whose date is at most Reminder Before days away (overdue ones too), oldest first.
--
-- reminder_done moves a reminder to its next date, as the desktop's button, with its slips put right:
--   - Weekly adds 7 days (the desktop added 6, so a weekly reminder crept a day earlier every week);
--   - an overdue reminder goes to its first date after today (the desktop stopped at today, so it stayed due);
--   - months are counted from the reminder's own date, so the 31st stays the month's last day (31 Jan, 28 Feb, 31 Mar).

create or replace function app.next_reminder_date(p_date date, p_periodic integer, p_today date)
returns date
language plpgsql
immutable
set search_path = ''
as $$
declare
    step interval := case p_periodic when 1 then interval '7 days' when 2 then interval '1 month' when 3 then interval '3 months'
                                     when 4 then interval '1 year' when 5 then interval '6 months' end;
    n    integer := 1;
    d    date;
begin
    if step is null then
        return p_date;
    end if;
    loop
        d := (p_date + step * n)::date;
        exit when d > p_today;
        n := n + 1;
    end loop;
    return d;
end
$$;

create or replace function app.company_today(p_company uuid)
returns date
language sql
stable
set search_path = ''
as $$
    select (now() at time zone coalesce(nullif(time_zone, ''), 'Asia/Kolkata'))::date from public.companies where id = p_company
$$;

create or replace function public.save_reminder(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c      uuid := app.require_company(p_company_id);
    i      jsonb := coalesce(p_input, '{}');
    errs   jsonb := '{}';
    id_    integer := coalesce((i ->> 'id')::integer, 0);
    name_  text := btrim(coalesce(i ->> 'name', ''));
    descr  text := coalesce(i ->> 'description', '');
    date_  date;
    period integer := case when btrim(coalesce(i ->> 'periodic', '')) ~ '^[0-9]+$' then (i ->> 'periodic')::integer else 0 end;
    before numeric;
begin
    if id_ > 0 and not exists (select 1 from public.fl_remainder where company_id = c and fmasterid = id_ and fmasterid <> 0) then
        return jsonb_build_object('ok', false, 'message', 'Reminder not found. It may have been deleted.');
    end if;
    if not app.has_right(c, 'Reminder', case when id_ > 0 then 'edit' else 'add' end) then
        return jsonb_build_object('ok', false, 'message', case when id_ > 0 then 'You don''t have rights to edit this Name.' else 'You don''t have rights to save this Name.' end);
    end if;

    if name_ = '' then
        errs := app.err(errs, 'name', 'Enter Name');
    elsif length(name_) > 70 then
        errs := app.err(errs, 'name', 'Maximum length is 70 characters.');
    elsif exists (select 1 from public.fl_remainder where company_id = c and fflags = 1 and lower(btrim(fname)) = lower(name_) and fmasterid <> id_) then
        errs := app.err(errs, 'name', 'Duplicate Name Found.');
    end if;
    if length(descr) > 1000 then errs := app.err(errs, 'description', 'Maximum length is 1000 characters.'); end if;
    begin
        date_ := nullif(btrim(coalesce(i ->> 'date', '')), '')::date;
    exception when others then
        date_ := null;
    end;
    if date_ is null then errs := app.err(errs, 'date', 'Enter Reminder Date'); end if;
    if period not between 1 and 5 then errs := app.err(errs, 'periodic', 'Please Enter Periodic days'); end if;
    before := case when btrim(coalesce(i ->> 'remindBefore', '')) = '' then 0
                   when btrim(i ->> 'remindBefore') ~ '^-?[0-9]+(\.[0-9]+)?$' then (i ->> 'remindBefore')::numeric end;
    if before is null or before <> trunc(before) then
        errs := app.err(errs, 'remindBefore', 'Enter whole days.');
    elsif before < 0 then
        errs := app.err(errs, 'remindBefore', 'Negative values are not allowed');
    elsif before > 3650 then
        errs := app.err(errs, 'remindBefore', 'At most 3650 days.');
    end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;

    if id_ = 0 then
        id_ := app.next_company_id(c, 'fl_remainder');
        insert into public.fl_remainder (company_id, fmasterid, fname, fdescription, fremainderdate, fperiodicremainderdate, fflags,
                                         fperiodicdays, fperiodicbefore, flastdate)
        values (c, id_, name_, descr, date_, app.company_today(c), 1, period, before::integer, 31);
    else
        update public.fl_remainder set fname = name_, fdescription = descr, fremainderdate = date_, fperiodicremainderdate = app.company_today(c),
               fflags = 1, fperiodicdays = period, fperiodicbefore = before::integer, flastdate = 31
        where company_id = c and fmasterid = id_;
    end if;
    return jsonb_build_object('ok', true, 'id', id_);
end
$$;

create or replace function public.delete_reminder(p_company_id uuid, p_id integer)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    if not exists (select 1 from public.fl_remainder where company_id = c and fmasterid = p_id and fmasterid <> 0) then
        return jsonb_build_object('ok', false, 'message', 'Reminder not found. It may have been deleted.');
    end if;
    if not app.has_right(c, 'Reminder', 'delete') then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to delete this Name.');
    end if;
    delete from public.fl_remainder where company_id = c and fmasterid = p_id;
    return jsonb_build_object('ok', true);
end
$$;

create or replace function public.due_reminders(p_company_id uuid)
returns table (id integer, name text, description text, reminder_date date, periodic integer, days_left integer)
language sql
stable
set search_path = ''
as $$
    select r.fmasterid, r.fname::text, coalesce(r.fdescription, ''), r.fremainderdate, r.fperiodicdays,
           r.fremainderdate - app.company_today(r.company_id)
    from public.fl_remainder r
    where r.company_id = app.require_company(p_company_id) and r.fmasterid <> 0 and r.fflags = 1
      and r.fremainderdate - app.company_today(r.company_id) <= r.fperiodicbefore
    order by r.fremainderdate, r.fname
$$;

create or replace function public.reminder_done(p_company_id uuid, p_id integer)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c    uuid := app.require_company(p_company_id);
    r    record;
    next date;
begin
    select fremainderdate, fperiodicdays into r from public.fl_remainder where company_id = c and fmasterid = p_id and fmasterid <> 0;
    if not found then
        return jsonb_build_object('ok', false, 'message', 'Reminder not found. It may have been deleted.');
    end if;
    if not app.has_right(c, 'Reminder', 'edit') then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to edit this Name.');
    end if;
    next := app.next_reminder_date(r.fremainderdate, r.fperiodicdays, app.company_today(c));
    update public.fl_remainder set fremainderdate = next where company_id = c and fmasterid = p_id;
    return jsonb_build_object('ok', true, 'id', p_id, 'date', next);
end
$$;

revoke all on function public.save_reminder(uuid, jsonb), public.delete_reminder(uuid, integer), public.due_reminders(uuid),
    public.reminder_done(uuid, integer) from public, anon;
grant execute on function public.save_reminder(uuid, jsonb), public.delete_reminder(uuid, integer), public.due_reminders(uuid),
    public.reminder_done(uuid, integer) to authenticated;
