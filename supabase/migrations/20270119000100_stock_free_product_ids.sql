-- The company's products of type Service / Asset (app.stock_free_type, 20270118000100): the app leaves them out of the
-- dashboard's Top selling items and Sales Analysis's top / least selling views, as the stock reports do.

create or replace function public.stock_free_product_ids(p_company_id uuid)
returns setof integer
language plpgsql
stable
set search_path = ''
as $$
declare
    c uuid := app.require_company(p_company_id);
begin
    return query
    select p.fmasterid from public.fl_productmaster p
    where p.company_id = c and app.stock_free_type(c, p.faccountype);
end
$$;

revoke all on function public.stock_free_product_ids(uuid) from public, anon;
grant execute on function public.stock_free_product_ids(uuid) to authenticated;
