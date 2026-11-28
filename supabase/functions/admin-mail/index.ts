// E-mail alerts for the platform administrator (migration 20261214000100_admin_mail.sql): a company signed up, or a
// company sent a plan payment to verify.
//
// Called two ways:
//   - by the database after a notice (pg_net, header x-mail-secret): POST {notification: <admin_notifications.id>};
//   - by the app's "Send test e-mail" (the platform administrator's own token): POST {action: "test"}.
// public.admin_mail_job (service key) checks the secret and gives the SMTP settings and the details; the mail goes out
// over SMTP with TLS (Gmail: smtp.gmail.com, port 465, an app password; Supabase blocks ports 25 and 587).
// Deployed with --no-verify-jwt: the database's call has no user token; each path checks its caller itself.

import { createClient } from "npm:@supabase/supabase-js@2.45.4";
import nodemailer from "npm:nodemailer@6.9.16";

const cors = {
  "Access-Control-Allow-Origin": "*",
  "Access-Control-Allow-Headers": "authorization, x-client-info, apikey, content-type, x-mail-secret",
};

const json = (status: number, body: unknown) =>
  new Response(JSON.stringify(body), { status, headers: { ...cors, "Content-Type": "application/json" } });

type Job = {
  send: boolean;
  why?: string;
  kind?: string;
  to: string;
  from: string;
  host: string;
  port: string;
  password: string;
  at?: string;
  company?: Record<string, string>;
  payment?: Record<string, string | number | null>;
};

const esc = (v: unknown) => String(v ?? "").replace(/[&<>"]/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;" }[c]!));

const india = (iso?: string | number | null) =>
  iso ? new Date(String(iso)).toLocaleString("en-IN", { timeZone: "Asia/Kolkata", dateStyle: "medium", timeStyle: "short" }) : "";

const rupees = (v: unknown) => `₹${Number(v ?? 0).toLocaleString("en-IN", { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;

/// Subject, and the lines of the mail as label / value pairs.
function compose(job: Job): { subject: string; title: string; rows: [string, string][]; footer: string } {
  const c = job.company ?? {};
  const company: [string, string][] = [
    ["Company", c.name],
    ["Owner", c.owner],
    ["Mobile", c.mobile],
    ["Company e-mail", c.email],
    ["GSTIN", c.gstin],
    ["Address", c.address],
  ];
  if (job.kind === "payment_request") {
    const p = job.payment ?? {};
    return {
      subject: `Payment to verify: ${c.name} · ${p.plan} ${rupees(p.amount)}`,
      title: "A company sent a plan payment",
      rows: [
        ["Payment No", String(p.no ?? "")],
        ["Paid on", india(p.at as string)],
        ["Paid by", String(p.payer ?? "")],
        ["Payer e-mail", String(p.payerEmail ?? "")],
        ["Product", String(p.product ?? "")],
        ["Plan", String(p.plan ?? "")],
        ["Amount", rupees(p.amount)],
        ["UTR", String(p.utr ?? "")],
        ["Paid to", `${p.payeeName ?? ""} (${p.payeeUpi ?? ""})`],
        ["App version", String(p.appVersion ?? "")],
        ...company,
      ],
      footer: "Check the UTR in your UPI app, then approve or reject it: Flexi-Billing Lite › More › Administrator › Payments.",
    };
  }
  if (job.kind === "company_signup") {
    return {
      subject: `New company signed up: ${c.name}`,
      title: "A new company signed up",
      rows: [["Signed up", india(job.at)], ...company],
      footer: "It is on its 30-day free trial. See it in Flexi-Billing Lite › More › Administrator › Company data.",
    };
  }
  return {
    subject: "Flexi-Billing Lite: test e-mail",
    title: "E-mail alerts work",
    rows: [["Sent", india(new Date().toISOString())]],
    footer: "You will get a mail like this when a company signs up and when a company sends a payment.",
  };
}

async function send(job: Job) {
  const { subject, title, rows, footer } = compose(job);
  const shown = rows.filter(([, v]) => v && v.trim() && v.trim() !== "()");
  const text = [title, "", ...shown.map(([k, v]) => `${k}: ${v}`), "", footer].join("\n");
  const html = `<div style="font-family:Arial,sans-serif;font-size:14px;color:#1f2937">
<h2 style="color:#4f46e5;margin:0 0 12px">${esc(title)}</h2>
<table style="border-collapse:collapse">${shown
    .map(([k, v]) => `<tr><td style="padding:4px 16px 4px 0;color:#6b7280">${esc(k)}</td><td style="padding:4px 0;font-weight:600">${esc(v)}</td></tr>`)
    .join("")}</table>
<p style="margin-top:16px">${esc(footer)}</p></div>`;
  const port = Number(job.port || 465);
  const transport = nodemailer.createTransport({
    host: job.host || "smtp.gmail.com",
    port,
    secure: port === 465,
    auth: { user: job.from, pass: job.password },
  });
  await transport.sendMail({ from: `Flexi-Billing Lite <${job.from}>`, to: job.to, subject, text, html });
}

Deno.serve(async (req) => {
  if (req.method === "OPTIONS") return new Response("ok", { headers: cors });
  if (req.method !== "POST") return json(405, { ok: false, message: "POST only." });
  let body: Record<string, unknown>;
  try {
    body = await req.json();
  } catch {
    return json(400, { ok: false, message: "Bad request." });
  }
  const url = Deno.env.get("SUPABASE_URL")!;
  const admin = createClient(url, Deno.env.get("SUPABASE_SERVICE_ROLE_KEY")!, { auth: { persistSession: false, autoRefreshToken: false } });

  const test = body.action === "test";
  if (test) {
    // Only the platform administrator (their own token) may send a test.
    const caller = createClient(url, Deno.env.get("SUPABASE_ANON_KEY")!, {
      global: { headers: { Authorization: req.headers.get("Authorization") ?? "" } },
      auth: { persistSession: false, autoRefreshToken: false },
    });
    const { data: isAdmin } = await caller.rpc("can_create_company");
    if (isAdmin !== true) return json(403, { ok: false, message: "Only the platform administrator can do this." });
  }

  const { data, error } = await admin.rpc("admin_mail_job", {
    p_notification: test ? null : Number(body.notification ?? 0),
    p_secret: req.headers.get("x-mail-secret"),
    p_test: test,
  });
  if (error) return json(500, { ok: false, message: error.message });
  const job = data as Job;
  if (!job.send) {
    return json(200, { ok: false, message: job.why === "not set up" ? "Save the Gmail address and app password first." : `Not sent (${job.why}).` });
  }
  try {
    await send(job);
    return json(200, { ok: true });
  } catch (e) {
    const message = e instanceof Error ? e.message : String(e);
    return json(200, {
      ok: false,
      message: /Invalid login|Username and Password not accepted|535/i.test(message)
        ? "Gmail refused the sign-in. Check the Gmail address and use an app password (Google Account › Security › App passwords)."
        : `The mail was not sent: ${message}`,
    });
  }
});
