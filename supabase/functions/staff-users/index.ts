// Staff users of a company (Administrator › Users on the phone): a user name and password that signs in to one company.
//
// Each staff user is a Supabase account with an address of its own that no one types (s.<uuid>@staff.flexi-billing.app);
// public.staff_sign_in_email() turns the administrator's e-mail and the user name into it at sign-in. Making, changing
// the password of and deleting such accounts needs the service key, so it happens here; the caller must be an owner or
// admin of the company (public.staff_can_manage, checked with the caller's own token) and may only touch that
// company's staff (public.staff_of_company). Migration 20261211000100_users_roles.sql has the database side.
//
// POST {action: "create", companyId, userName, name, password, roleId}
//      {action: "password", companyId, authUserId, password}
//      {action: "delete", companyId, authUserId}
// Answers {ok: true, id?} or {ok: false, errors: {field: message}} / {ok: false, message} (403 for a caller without the right).

import { createClient } from "npm:@supabase/supabase-js@2.45.4";

const cors = {
  "Access-Control-Allow-Origin": "*",
  "Access-Control-Allow-Headers": "authorization, x-client-info, apikey, content-type",
};

const json = (status: number, body: unknown) =>
  new Response(JSON.stringify(body), { status, headers: { ...cors, "Content-Type": "application/json" } });

const userNamePattern = /^[a-z0-9][a-z0-9._-]{2,29}$/;

Deno.serve(async (req) => {
  if (req.method === "OPTIONS") return new Response("ok", { headers: cors });
  if (req.method !== "POST") return json(405, { ok: false, message: "POST only." });

  let body: Record<string, unknown>;
  try {
    body = await req.json();
  } catch {
    return json(400, { ok: false, message: "Bad request." });
  }
  const action = String(body.action ?? "");
  const companyId = String(body.companyId ?? "");
  const url = Deno.env.get("SUPABASE_URL")!;

  // The caller, with their own token: an owner or admin of the company they are working in.
  const caller = createClient(url, Deno.env.get("SUPABASE_ANON_KEY")!, {
    global: { headers: { Authorization: req.headers.get("Authorization") ?? "" } },
    auth: { persistSession: false, autoRefreshToken: false },
  });
  const { data: canManage, error: denied } = await caller.rpc("staff_can_manage", { p_company_id: companyId });
  if (denied || canManage !== true) {
    return json(403, { ok: false, message: "Only the company's owner or an admin manages users." });
  }

  const admin = createClient(url, Deno.env.get("SUPABASE_SERVICE_ROLE_KEY")!, {
    auth: { persistSession: false, autoRefreshToken: false },
  });

  // A staff account of this company, or a refusal.
  const staffOnly = async (authUserId: string) => {
    const { data, error } = await admin.rpc("staff_of_company", { p_company_id: companyId, p_auth_user: authUserId });
    return !error && data === true;
  };

  switch (action) {
    case "create": {
      const userName = String(body.userName ?? "").trim().toLowerCase();
      const name = String(body.name ?? "").trim();
      const password = String(body.password ?? "");
      const roleId = Number(body.roleId ?? 0);
      const errors: Record<string, string> = {};
      if (!userNamePattern.test(userName)) errors.userName = "3 to 30 letters, digits, dot, dash or underscore.";
      if (!name) errors.name = "Enter the name.";
      else if (name.length > 70) errors.name = "Maximum length is 70 characters.";
      if (password.length < 6) errors.password = "At least 6 characters.";
      if (!(roleId > 0)) errors.roleId = "Choose a role.";
      if (Object.keys(errors).length > 0) return json(200, { ok: false, errors });

      const { data: made, error: notMade } = await admin.auth.admin.createUser({
        email: `s.${crypto.randomUUID()}@staff.flexi-billing.app`,
        password,
        email_confirm: true,
        user_metadata: { full_name: name, staff: true },
      });
      if (notMade || !made.user) return json(200, { ok: false, message: notMade?.message ?? "The user was not made." });

      const { data: id, error: notAttached } = await admin.rpc("staff_attach", {
        p_company_id: companyId,
        p_auth_user: made.user.id,
        p_user_name: userName,
        p_name: name,
        p_role: roleId,
      });
      if (notAttached) {
        await admin.auth.admin.deleteUser(made.user.id);
        if (notAttached.code === "23505") return json(200, { ok: false, errors: { userName: notAttached.message } });
        if (notAttached.code === "22023") return json(200, { ok: false, errors: { roleId: notAttached.message } });
        return json(200, { ok: false, message: notAttached.message });
      }
      return json(200, { ok: true, id });
    }

    case "password": {
      const authUserId = String(body.authUserId ?? "");
      const password = String(body.password ?? "");
      if (!(await staffOnly(authUserId))) return json(200, { ok: false, message: "User not found." });
      if (password.length < 6) return json(200, { ok: false, errors: { password: "At least 6 characters." } });
      const { error } = await admin.auth.admin.updateUserById(authUserId, { password });
      return json(200, error ? { ok: false, message: error.message } : { ok: true });
    }

    case "delete": {
      const authUserId = String(body.authUserId ?? "");
      if (!(await staffOnly(authUserId))) return json(200, { ok: false, message: "User not found." });
      // The company's user row stays (vouchers keep its name); the sign-in, membership and user name go.
      const { error } = await admin.auth.admin.deleteUser(authUserId);
      return json(200, error ? { ok: false, message: error.message } : { ok: true });
    }

    default:
      return json(400, { ok: false, message: "Unknown action." });
  }
});
