-- POS Settings › Print: the paper a POS bill prints on: a 3, 4 or 5 inch thermal roll, or A4. 4 inch unless changed.

alter table public.fl_possettings add column if not exists fpaper text not null default '4in';
alter table public.fl_possettings drop constraint if exists fl_possettings_fpaper_check;
alter table public.fl_possettings add constraint fl_possettings_fpaper_check check (fpaper in ('3in', '4in', '5in', 'a4'));

-- As 20261217000100_pos_split_coupon_credit.sql, with the paper.
create or replace function public.pos_settings(p_company_id uuid)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c  uuid := app.require_company(p_company_id);
    s  public.fl_possettings;
    walk integer;
begin
    insert into public.fl_possettings (company_id, fmasterid) values (c, 1) on conflict do nothing;
    walk := app.pos_walkin(c);
    select * into s from public.fl_possettings where company_id = c and fmasterid = 1;
    return jsonb_build_object(
        'walkInId', walk,
        'walkInName', (select fname from public.fl_customermaster where company_id = c and fmasterid = walk),
        'cash', jsonb_build_object('id', s.fcashacc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fcashacc)),
        'upi', jsonb_build_object('id', s.fupiacc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fupiacc)),
        'card', jsonb_build_object('id', s.fcardacc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fcardacc)),
        'other', jsonb_build_object('id', s.fotheracc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fotheracc)),
        'coupon', jsonb_build_object('id', s.fcouponacc, 'name', (select fname from public.fl_customermaster where company_id = c and fmasterid = s.fcouponacc)),
        'pointsPer', s.fpointsper, 'pointValue', s.fpointvalue, 'redeem', s.fredeem, 'inclusive', s.fincltax, 'paper', s.fpaper,
        'canEdit', app.has_right(c, 'Pos', 'edit') or app.can_manage_users());
end
$$;

-- p_input: {cash, upi, card, other, coupon (account ids; 0: not taken), pointsPer, pointValue, redeem, inclusive,
--           paper: 3in | 4in | 5in | a4}.
create or replace function public.save_pos_settings(p_company_id uuid, p_input jsonb)
returns jsonb
language plpgsql
set search_path = ''
as $$
declare
    c     uuid := app.require_company(p_company_id);
    i     jsonb := coalesce(p_input, '{}');
    errs  jsonb := '{}';
    k     text;
    acc   integer;
    paper text := coalesce(nullif(i ->> 'paper', ''), '4in');
begin
    if not (app.has_right(c, 'Pos', 'edit') or app.can_manage_users()) then
        return jsonb_build_object('ok', false, 'message', 'You don''t have rights to the POS Settings.');
    end if;
    if coalesce((i ->> 'cash')::integer, 0) = 0 then
        errs := errs || jsonb_build_object('cash', 'Choose the cash account.');
    end if;
    foreach k in array array['cash', 'upi', 'card', 'other', 'coupon'] loop
        acc := coalesce((i ->> k)::integer, 0);
        if acc <> 0 and not exists (select 1 from public.fl_customermaster where company_id = c and fmasterid = acc and fisgrp = 0) then
            errs := errs || jsonb_build_object(k, 'Choose an account.');
        end if;
    end loop;
    if coalesce((i ->> 'pointsPer')::numeric, 0) < 0 then errs := errs || jsonb_build_object('pointsPer', 'Enter 0 or more.'); end if;
    if coalesce((i ->> 'pointValue')::numeric, 0) < 0 then errs := errs || jsonb_build_object('pointValue', 'Enter 0 or more.'); end if;
    if paper not in ('3in', '4in', '5in', 'a4') then errs := errs || jsonb_build_object('paper', 'Choose 3, 4 or 5 inch, or A4.'); end if;
    if errs <> '{}' then
        return jsonb_build_object('ok', false, 'errors', errs);
    end if;
    insert into public.fl_possettings (company_id, fmasterid) values (c, 1) on conflict do nothing;
    update public.fl_possettings set
        fcashacc = coalesce((i ->> 'cash')::integer, 0), fupiacc = coalesce((i ->> 'upi')::integer, 0),
        fcardacc = coalesce((i ->> 'card')::integer, 0), fotheracc = coalesce((i ->> 'other')::integer, 0),
        fcouponacc = coalesce((i ->> 'coupon')::integer, 0),
        fpointsper = coalesce((i ->> 'pointsPer')::numeric, 0), fpointvalue = coalesce((i ->> 'pointValue')::numeric, 0),
        fredeem = coalesce((i ->> 'redeem')::boolean, true), fincltax = coalesce((i ->> 'inclusive')::boolean, true),
        fpaper = paper
    where company_id = c and fmasterid = 1;
    return jsonb_build_object('ok', true);
end
$$;
