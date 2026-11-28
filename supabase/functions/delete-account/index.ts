// Deletes the caller's own account (More › Settings › Delete account on the phone; Google Play's account deletion).
//
// The caller is who their token says, never an id in the body. public.delete_account_data (service key) does the
// database part: refuses staff and the platform administrator; for a company's only owner it archives the plan
// payments and deletes the company with everything in it, answering the company's staff sign-ins. Then the staff
// sign-ins and the caller's own are deleted with supabase.auth.admin.deleteUser (membership, profile, terms record
// and AI count go with them by cascade). Migration 20270110000100_account_deletion.sql has the database side.
//
// POST {confirm: "DELETE"} → {ok: true, company} or {ok: false, message} (401 without a valid sign-in).

import { createClient } from "npm:@supabase/supabase-js@2.45.4";

const cors = {
  "Access-Control-Allow-Origin": "*",
  "Access-Control-Allow-Headers": "authorization, x-client-info, apikey, content-type",
};

const json = (status: number, body: unknown) =>
  new Response(JSON.stringify(body), { status, headers: { ...cors, "Content-Type": "application/json" } });

Deno.serve(async (req) => {
  if (req.method === "OPTIONS") return new Response("ok", { headers: cors });
  if (req.method !== "POST") return json(405, { ok: false, message: "POST only." });

  let body: Record<string, unknown>;
  try {
    body = await req.json();
  } catch {
    return json(400, { ok: false, message: "Bad request." });
  }
  if (body.confirm !== "DELETE") return json(400, { ok: false, message: "Type DELETE to confirm." });

  const url = Deno.env.get("SUPABASE_URL")!;
  const admin = createClient(url, Deno.env.get("SUPABASE_SERVICE_ROLE_KEY")!, {
    auth: { persistSession: false, autoRefreshToken: false },
  });

  // Who is asking: the user of the token, checked by the auth server.
  const token = (req.headers.get("Authorization") ?? "").replace(/^Bearer\s+/i, "");
  const { data: who, error: noUser } = await admin.auth.getUser(token);
  if (noUser || !who.user) return json(401, { ok: false, message: "Sign in again, then delete the account." });
  const userId = who.user.id;

  // The database part (refusals, archive, the company).
  const { data: done, error: failed } = await admin.rpc("delete_account_data", { p_user: userId });
  if (failed) return json(500, { ok: false, message: failed.message });
  if (done?.ok !== true) return json(200, { ok: false, message: done?.message ?? "The account was not deleted." });

  // The deleted company's staff sign-ins, then the caller's own.
  for (const staffId of (done.staff ?? []) as string[]) {
    const { error } = await admin.auth.admin.deleteUser(staffId);
    if (error) console.error(`staff ${staffId} not deleted: ${error.message}`);
  }
  const { error: notDeleted } = await admin.auth.admin.deleteUser(userId);
  if (notDeleted) {
    // The company (if any) is already gone; asking again deletes the sign-in.
    return json(500, { ok: false, message: `Your data was deleted but the sign-in was not (${notDeleted.message}). Try again.` });
  }
  return json(200, { ok: true, company: done.company ?? "" });
});
