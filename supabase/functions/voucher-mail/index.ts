// A voucher's PDF by e-mail to the customer, from the company's own Gmail account set for that voucher type
// (More › Company › E-mail settings; migration 20270130000100_voucher_mail.sql).
//
// POST {companyId, type, id, to, pdf (base64), fileName} with the user's own token → {ok: true} or {ok: false, message}.
// POST {companyId, type, test: true} → a test mail to the type's own address.
// public.voucher_mail_job (the user's token) checks the rights and settings and gives the mail; the app password comes
// from voucher_mail_secret and the outcome goes to voucher_mail_result (service key), which flags the voucher.
// Gmail SMTP over TLS on port 465 (Supabase blocks 25 and 587).

import { createClient } from "npm:@supabase/supabase-js@2.45.4";
import nodemailer from "npm:nodemailer@6.9.16";

const cors = {
  "Access-Control-Allow-Origin": "*",
  "Access-Control-Allow-Headers": "authorization, x-client-info, apikey, content-type",
};

const json = (status: number, body: unknown) =>
  new Response(JSON.stringify(body), { status, headers: { ...cors, "Content-Type": "application/json" } });

const esc = (v: unknown) => String(v ?? "").replace(/[&<>"]/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;" }[c]!));

type Job = {
  send: boolean;
  message?: string;
  test?: boolean;
  mailId?: number;
  from: string;
  to: string;
  company: string;
  type?: string;
  number?: string;
  party?: string;
  date?: string;
  net?: number;
  subject: string;
  body: string;
};

const amount = (v: unknown) => `₹${Number(v ?? 0).toLocaleString("en-IN", { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
const day = (iso?: string) => {
  if (!iso) return "";
  const [y, m, d] = iso.slice(0, 10).split("-");
  return `${d}-${m}-${y}`;
};

/// {type} {number} {date} {amount} {customer} {company} in the settings' subject and message.
function fill(template: string, job: Job) {
  const values: Record<string, string> = {
    type: job.type ?? "",
    number: job.number ?? "",
    date: day(job.date),
    amount: amount(job.net),
    customer: job.party ?? "",
    company: job.company ?? "",
  };
  return template.replace(/\{(\w+)\}/g, (all, k: string) => (k.toLowerCase() in values ? values[k.toLowerCase()] : all));
}

const MAX_PDF = 8 * 1024 * 1024;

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
  const caller = createClient(url, Deno.env.get("SUPABASE_ANON_KEY")!, {
    global: { headers: { Authorization: req.headers.get("Authorization") ?? "" } },
    auth: { persistSession: false, autoRefreshToken: false },
  });
  const admin = createClient(url, Deno.env.get("SUPABASE_SERVICE_ROLE_KEY")!, { auth: { persistSession: false, autoRefreshToken: false } });

  const companyId = String(body.companyId ?? "");
  const type = Number(body.type ?? 0);
  const test = body.test === true;
  const pdf = typeof body.pdf === "string" ? body.pdf : "";
  if (!test && (!pdf || pdf.length > (MAX_PDF * 4) / 3)) return json(400, { ok: false, message: "The PDF is missing or too big." });

  const { data, error } = await caller.rpc("voucher_mail_job", {
    p_company_id: companyId,
    p_type: type,
    p_id: Number(body.id ?? 0),
    p_to: String(body.to ?? ""),
    p_test: test,
  });
  if (error) return json(error.code === "42501" ? 403 : 400, { ok: false, message: error.message });
  const job = data as Job;
  if (!job.send) return json(200, { ok: false, message: job.message ?? "Not sent." });

  const { data: password, error: noSecret } = await admin.rpc("voucher_mail_secret", { p_company_id: companyId, p_type: type });
  if (noSecret || !password) return json(200, { ok: false, message: "Save the Gmail app password in E-mail settings first." });

  const result = async (ok: boolean, message = "") => {
    if (job.mailId) await admin.rpc("voucher_mail_result", { p_company_id: companyId, p_mail_id: job.mailId, p_ok: ok, p_error: message });
  };

  const subject = test ? job.subject : fill(job.subject?.trim() || "{type} {number} from {company}", job);
  const text = test
    ? job.body
    : fill(
        job.body?.trim() ||
          "Dear {customer},\n\nPlease find attached {type} {number} dated {date} for {amount}.\n\nThank you,\n{company}",
        job,
      );
  const html = `<div style="font-family:Arial,sans-serif;font-size:14px;color:#1f2937">${esc(text).replace(/\n/g, "<br>")}</div>`;
  const fileName = String(body.fileName ?? `${job.number ?? "voucher"}.pdf`).replace(/[^\w .()-]+/g, "-");

  try {
    const transport = nodemailer.createTransport({
      host: "smtp.gmail.com",
      port: 465,
      secure: true,
      auth: { user: job.from, pass: String(password) },
    });
    await transport.sendMail({
      from: `${job.company} <${job.from}>`,
      to: job.to,
      replyTo: job.from,
      subject,
      text,
      html,
      attachments: test ? [] : [{ filename: fileName, content: pdf, encoding: "base64", contentType: "application/pdf" }],
    });
    await result(true);
    return json(200, { ok: true, to: job.to });
  } catch (e) {
    const raw = e instanceof Error ? e.message : String(e);
    const message = /Invalid login|Username and Password not accepted|535/i.test(raw)
      ? "Gmail refused the sign-in. Check the Gmail address and use an app password (Google Account › Security › App passwords)."
      : `The mail was not sent: ${raw}`;
    await result(false, message);
    return json(200, { ok: false, message });
  }
});
