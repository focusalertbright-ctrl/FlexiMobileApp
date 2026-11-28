// The voucher's Print dialog (frm_printsettings_choose): Printer opens the PDF of the chosen layout; WhatsApp / Email send
// it (Report.btn_send_Click) and update the "WhatsApp Print Is / Email Print Is" counts. The server checks everything again.
(function () {
    "use strict";
    if (window.manisheePrintChoice) return;
    window.manisheePrintChoice = true;

    document.querySelectorAll("[data-print-choice]").forEach(modal => {
        const form = modal.querySelector("form");
        const layout = form.querySelector('[name="layout"]');
        const cc = form.querySelector('[name="countryCode"]'), mobile = form.querySelector('[name="mobile"]'), email = form.querySelector('[name="email"]');
        const status = form.querySelector('[role="status"]');
        const ok = form.querySelector('button[type="submit"]');
        const via = () => (form.querySelector('[name="via"]:checked') || {}).value || "printer";
        const show = (text, good) => {
            status.hidden = !text;
            status.textContent = text || "";
            status.className = `alert py-1 small mb-0 mt-2 ${good ? "alert-success" : "alert-danger"}`;
        };

        // rbtn_*_Click: only the chosen way's boxes are enabled; choosing WhatsApp / Email fills in the party's number / email.
        form.querySelectorAll('[name="via"]').forEach(r => r.addEventListener("change", () => {
            const v = via();
            if (cc) { cc.disabled = mobile.disabled = v !== "whatsapp"; if (v === "whatsapp") { cc.value = modal.dataset.cc || ""; mobile.value = modal.dataset.mobile || ""; } }
            if (email) { email.disabled = v !== "email"; if (v === "email") email.value = modal.dataset.email || ""; }
            show("");
        }));

        form.addEventListener("submit", async e => {
            e.preventDefault();
            show("");
            if (!layout.value) { show("Choose a print layout."); layout.focus(); return; }
            const v = via();
            if (v === "printer") {
                window.open(`${modal.dataset.printUrl}?layout=${encodeURIComponent(layout.value)}`, "_blank", "noopener");
                return;
            }
            // btn_save_Click's checks before the send.
            if (v === "whatsapp" && (!cc.value.trim() || !mobile.value.trim())) { show("Please Enter Country Code and Mobile No"); (cc.value.trim() ? mobile : cc).focus(); return; }
            if (v === "email" && !email.value.trim()) { show("Please Enter EmailId"); email.focus(); return; }
            ok.disabled = true;
            const label = ok.textContent;
            ok.textContent = "Sending...";
            try {
                const res = await fetch(modal.dataset.sendUrl, { method: "POST", body: new FormData(form), headers: { "Accept": "application/json" } });
                const data = res.ok ? await res.json() : { ok: false, message: res.status === 403 ? "You don't have rights to print this voucher." : `Send Failed (HTTP ${res.status})` };
                show(data.message, data.ok);
                if (data.ok) {
                    const counts = document.querySelector(`.print-send-counts[data-for="${modal.id}"]`);
                    if (counts) counts.textContent = [data.whatsApp > 0 ? `WhatsApp Print Is: ${data.whatsApp}` : "", data.email > 0 ? `Email Print Is: ${data.email}` : ""].filter(x => x).join(" · ");
                }
            } catch {
                show("Send Failed: the server could not be reached.");
            } finally {
                ok.disabled = false;
                ok.textContent = label;
            }
        });
    });
})();
