-- In-app account deletion (Google Play's account deletion requirement): More › Settings › Delete account calls the
-- Edge Function delete-account, which deletes the caller's sign-in with the service key after the database part here.
--
--   The company's only owner: the company and everything in it (vouchers, masters, settings, members, staff
--   sign-ins), then the owner's sign-in. Its plan payments are copied first to app_private.deleted_company_payments,
--   kept for tax (the privacy policy's Data retention).
--   An e-mail member: their sign-in only (membership, profile, terms record and AI count follow by cascade); the
--   company's records stay with the company.
--   Staff (user-name sign-in): refused; the owner removes them in More › Users.
--   The platform administrator: refused.

create table if not exists app_private.deleted_company_payments (
    id             uuid primary key,          -- the payment request's id
    company_id     uuid not null,             -- the deleted company's id (no foreign key: it is gone)
    company_name   text not null default '',
    owner_email    text not null default '',
    plan_name      text not null,
    billing_cycle  text not null default 'monthly',
    amount         numeric(10, 2) not null,
    utr_number     text not null,
    status         text not null,
    created_at     timestamptz not null,
    reviewed_at    timestamptz,
    period_start   timestamptz,
    period_end     timestamptz,
    deleted_at     timestamptz not null default now()
);
alter table app_private.deleted_company_payments enable row level security;
revoke all on app_private.deleted_company_payments from public, anon, authenticated;

-- What deleting the account of p_user would do.
create or replace function app.account_deletion_plan(p_user uuid)
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
declare
    email_   text;
    admin_   boolean;
    staff_   boolean;
    company_ uuid;
    name_    text;
    role_    text;
    owners_  integer := 0;
    others_  integer := 0;
begin
    select lower(u.email) into email_ from auth.users u where u.id = p_user;
    if email_ is null then
        return jsonb_build_object('canDelete', false, 'reason', 'Account not found.');
    end if;
    admin_ := exists (select 1 from app_private.platform_admins a where a.email = email_);
    staff_ := exists (select 1 from app_private.staff_logins s where s.auth_user_id = p_user);
    select cu.company_id, c.name, cu.role into company_, name_, role_
    from public.company_users cu join public.companies c on c.id = cu.company_id
    where cu.user_id = p_user and cu.is_active and not c.is_template
    order by (cu.role = 'owner') desc, cu.created_at limit 1;
    if company_ is not null then
        select count(*) filter (where cu.role = 'owner'), count(*) into owners_, others_
        from public.company_users cu where cu.company_id = company_ and cu.is_active and cu.user_id <> p_user;
    end if;
    return jsonb_build_object(
        'canDelete', not admin_ and not staff_,
        'reason', case
            when admin_ then 'The platform administrator''s account cannot be deleted from the app.'
            when staff_ then 'Your sign-in belongs to your company. Ask its owner to delete your user in More › Users.'
        end,
        'email', email_,
        'company', coalesce(name_, ''),
        'role', coalesce(role_, ''),
        'deletesCompany', company_ is not null and role_ = 'owner' and owners_ = 0,
        'otherUsers', others_);
end
$$;

-- For the app: what deleting the caller's own account would do (the confirmation shows it).
create or replace function public.account_deletion_info()
returns jsonb
language plpgsql
stable
security definer
set search_path = ''
as $$
begin
    if auth.uid() is null then
        raise exception 'Sign in first.' using errcode = '42501';
    end if;
    return app.account_deletion_plan(auth.uid());
end
$$;

-- For the Edge Function (service key only): the database part of deleting p_user's account. Returns the staff
-- sign-ins of a deleted company, which the function deletes with the user.
create or replace function public.delete_account_data(p_user uuid)
returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
    plan_    jsonb := app.account_deletion_plan(p_user);
    company_ uuid;
    name_    text;
    staff_   uuid[] := '{}';
begin
    if not (plan_ ->> 'canDelete')::boolean then
        return jsonb_build_object('ok', false, 'message', plan_ ->> 'reason');
    end if;
    if (plan_ ->> 'deletesCompany')::boolean then
        select cu.company_id, c.name into company_, name_
        from public.company_users cu join public.companies c on c.id = cu.company_id
        where cu.user_id = p_user and cu.is_active and cu.role = 'owner' and not c.is_template
        order by cu.created_at limit 1;
        select coalesce(array_agg(s.auth_user_id), '{}') into staff_ from app_private.staff_logins s where s.company_id = company_;
        insert into app_private.deleted_company_payments (id, company_id, company_name, owner_email, plan_name, billing_cycle, amount,
                                                          utr_number, status, created_at, reviewed_at, period_start, period_end)
        select r.id, r.company_id, name_, plan_ ->> 'email', r.plan_name::text, r.billing_cycle, r.amount, r.utr_number, r.status::text,
               r.created_at, r.reviewed_at, r.period_start, r.period_end
        from app_private.payment_requests r where r.company_id = company_
        on conflict (id) do nothing;
        -- As public.admin_delete_company: every company table, its members and staff logins follow by cascade.
        perform set_config('app.pos_bill', 'on', true);
        set constraints all immediate;
        delete from public.companies where id = company_;
        set constraints all immediate;
        perform set_config('app.pos_bill', 'off', true);
    end if;
    return jsonb_build_object('ok', true, 'company', coalesce(name_, ''), 'staff', to_jsonb(staff_));
end
$$;

revoke all on function app.account_deletion_plan(uuid), public.account_deletion_info(), public.delete_account_data(uuid) from public, anon, authenticated;
grant execute on function public.account_deletion_info() to authenticated;
grant execute on function public.delete_account_data(uuid) to service_role;
