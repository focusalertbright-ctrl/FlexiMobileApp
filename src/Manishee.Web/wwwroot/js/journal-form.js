// Journal / Contra / Opening Balance form: account lines with a debit or a credit each, live debit and credit totals.
// The server checks everything again on save (accounts, amounts, Dr = Cr).
(function () {
    "use strict";
    const form = document.getElementById("voucher-form");
    if (!form) return;
    const cfg = JSON.parse(document.getElementById("voucher-calc").textContent);
    const tbody = document.querySelector("#journal-lines tbody");

    const round = (v, d) => {
        if (!isFinite(v)) return 0;
        const s = Number(v.toPrecision(15)), f = Math.pow(10, d);
        return Math.sign(s) * Math.round(Math.abs(s) * f + 1e-9) / f;
    };
    const num = el => { const v = parseFloat((el && el.value || "").replace(/,/g, "")); return isFinite(v) ? v : 0; };
    const money = v => v.toLocaleString("en-IN", { minimumFractionDigits: 2, maximumFractionDigits: 2 });

    function recalc() {
        let debit = 0, credit = 0;
        tbody.querySelectorAll("tr.line").forEach((tr, i) => {
            tr.querySelector(".line-no").textContent = String(i + 1);
            debit += round(num(tr.querySelector(".debit")), 2);
            credit += round(num(tr.querySelector(".credit")), 2);
        });
        debit = round(debit, 2); credit = round(credit, 2);
        document.getElementById("total-debit").textContent = money(debit);
        document.getElementById("total-credit").textContent = money(credit);
        const diff = document.getElementById("total-difference");
        const gap = round(debit - credit, 2);
        // Journal / Contra: "Debit Does Not Equal to Credit Amount" on save.
        if (!cfg.mustBalance || (debit === 0 && credit === 0)) { diff.textContent = ""; diff.className = "text-nowrap"; }
        else if (gap === 0) { diff.textContent = "Balanced"; diff.className = "text-nowrap text-success"; }
        else { diff.textContent = `Difference ${money(Math.abs(gap))} ${gap > 0 ? "Dr" : "Cr"}`; diff.className = "text-nowrap text-danger"; }
    }

    // ---- bill-wise adjustment of line 1 (frm_salinv: Frm_billadjustment flgchk 2 when a customer / supplier row gets its
    // debit or credit). The server says whether the account takes bills and lists those open on the other side.
    const escapeHtml = s => String(s).replace(/[&<>"']/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
    const billsSection = document.getElementById("bills");
    const billRows = document.getElementById("bill-rows");
    const pendingAmounts = new Map((cfg.adjustments || []).map(a => [String(a.billNo), a.amount]));
    let billAmount = 0, billKey = "", billRequest = 0;
    const accountId = text => {
        const t = (text || "").trim().toLowerCase();
        if (!t) return "";
        for (const o of document.getElementById("accounts-list").options) if (o.value.toLowerCase() === t) return o.dataset.id || "";
        const m = /#(\d+)\s*$/.exec(t);
        return m ? m[1] : "";
    };
    function updateReference() {
        const adjusted = [...billRows.querySelectorAll(".adjust")].reduce((s, i) => s + num(i), 0);
        const left = round(billAmount - adjusted, 2);
        const el = document.getElementById("new-reference");
        el.textContent = money(left);
        el.className = left < 0 ? "fw-semibold text-danger" : "fw-semibold";
    }
    async function loadBills() {
        if (!billsSection) return;
        const first = tbody.querySelector("tr.line");
        const input = first && first.querySelector(".account");
        const account = first ? accountId(input.value) : "";
        const debit = first ? round(num(first.querySelector(".debit")), 2) : 0, credit = first ? round(num(first.querySelector(".credit")), 2) : 0;
        // A debit line (dr) is signed -1, a credit line (cr) +1, as fl_billadjust stores them.
        const side = debit > 0 ? -1 : credit > 0 ? 1 : 0;
        billAmount = debit > 0 ? debit : credit;
        const key = `${account}|${side}`;
        if (key === billKey) { updateReference(); return; }
        billKey = key;
        billRows.querySelectorAll(".adjust").forEach(i => { if (i.value) pendingAmounts.set(i.dataset.bill, num(i)); else pendingAmounts.delete(i.dataset.bill); });
        if (!account || !side) { billsSection.hidden = true; billRows.innerHTML = ""; return; }
        const request = ++billRequest;
        const res = await fetch(`${cfg.billsUrl}?party=${encodeURIComponent(account)}&side=${side}&id=${cfg.voucherId}`, { headers: { "Accept": "application/json" } });
        if (!res.ok || request !== billRequest) return;
        const data = await res.json();
        if (request !== billRequest) return;
        billsSection.hidden = !data.billWise;
        if (!data.billWise) { billRows.innerHTML = ""; return; }
        document.getElementById("bills-account").textContent = input.value.trim();
        document.getElementById("bills-side").textContent = side < 0 ? "(Dr)" : "(Cr)";
        billRows.innerHTML = !data.bills.length ? '<tr><td colspan="5" class="small text-muted">No open bills.</td></tr>'
            : data.bills.map((b, i) => {
                const v = pendingAmounts.has(String(b.billNo)) ? pendingAmounts.get(String(b.billNo)) : "";
                return `<tr><td class="small">${escapeHtml(b.voucher)}<input type="hidden" name="Input.Adjustments[${i}].BillNo" value="${b.billNo}" /></td>`
                    + `<td class="small">${b.date}</td><td class="small">${b.due}</td><td class="text-end small">${money(b.pending)}</td>`
                    + `<td style="width:9rem"><input name="Input.Adjustments[${i}].Amount" value="${v}" data-bill="${b.billNo}" data-pending="${b.pending}" class="form-control form-control-sm text-end adjust" inputmode="decimal" aria-label="Adjust ${escapeHtml(b.voucher)}" title="Double-click: the pending amount, up to what is not adjusted yet" /></td></tr>`;
            }).join("");
        updateReference();
    }
    if (billRows) {
        billRows.addEventListener("input", updateReference);
        // Frm_billadjustment double-click on a bill: it takes its pending amount, as much as is left to adjust.
        billRows.addEventListener("dblclick", e => {
            const box = e.target.closest(".adjust");
            if (!box) return;
            box.value = "";
            const others = [...billRows.querySelectorAll(".adjust")].reduce((s, i) => s + num(i), 0);
            const v = round(Math.min(Number(box.dataset.pending), billAmount - others), 2);
            box.value = v > 0 ? String(v) : "";
            updateReference();
        });
    }

    // A debit typed clears the line's credit and the other way round (frm_salinv: one side per row).
    tbody.addEventListener("input", e => {
        const tr = e.target.closest("tr.line");
        if (tr && num(e.target) !== 0) {
            if (e.target.classList.contains("debit")) tr.querySelector(".credit").value = "";
            else if (e.target.classList.contains("credit")) tr.querySelector(".debit").value = "";
        }
        recalc();
        loadBills();
    });
    tbody.addEventListener("change", loadBills);
    tbody.addEventListener("click", e => {
        if (!e.target.classList.contains("remove")) return;
        const rows = tbody.querySelectorAll("tr.line");
        if (rows.length > 1) e.target.closest("tr").remove();
        else e.target.closest("tr").querySelectorAll("input").forEach(i => i.value = "");
        recalc();
        loadBills();
    });
    function addLine() {
        const tr = document.getElementById("line-template").content.firstElementChild.cloneNode(true);
        tbody.appendChild(tr);
        // Journal / Contra: the new line offers what is still needed to balance, on the side that is short.
        if (cfg.mustBalance) {
            let debit = 0, credit = 0;
            tbody.querySelectorAll("tr.line").forEach(r => { debit += num(r.querySelector(".debit")); credit += num(r.querySelector(".credit")); });
            const gap = round(debit - credit, 2);
            if (gap > 0) tr.querySelector(".credit").value = String(gap);
            else if (gap < 0) tr.querySelector(".debit").value = String(-gap);
        }
        recalc();
        tr.querySelector(".account").focus();
    }
    document.getElementById("add-line").addEventListener("click", addLine);

    // ---- Enter moves to the next field (as on the desktop forms) instead of submitting the voucher; Enter in the last
    // line's last box adds a line.
    const fieldSelector = "input:not([type=hidden]):not([type=checkbox]):not([type=radio]):not([type=file]):not([type=button]):not([type=submit]), select, textarea";
    const isField = el => el.matches(fieldSelector) && !el.disabled && !el.readOnly && el.tabIndex >= 0
        && el.offsetParent !== null && !el.closest("[hidden], .d-none, template");
    form.addEventListener("keydown", e => {
        if (e.key !== "Enter" || e.ctrlKey || e.altKey || e.shiftKey || e.metaKey || e.isComposing) return;
        const el = e.target;
        if (!(el instanceof HTMLElement) || !el.matches(fieldSelector) || el.tagName === "TEXTAREA") return;
        e.preventDefault();
        const tr = el.closest("tr.line");
        if (tr && tr === tbody.querySelector("tr.line:last-child")) {
            const boxes = [...tr.querySelectorAll(fieldSelector)].filter(isField);
            if (boxes[boxes.length - 1] === el) { addLine(); return; }
        }
        const fields = [...form.querySelectorAll(fieldSelector)].filter(isField);
        const next = fields[fields.indexOf(el) + 1];
        if (next) { next.focus(); next.select?.(); }
    });

    // ---- desktop buttons (frm_salinv): a suspended voucher's Save asks before approving it (No keeps it suspended); New,
    // Prev, Next, Delete and Close ask "Discard Changes?" when the form was changed.
    let dirty = false;
    form.addEventListener("input", () => { dirty = true; });
    form.addEventListener("change", () => { dirty = true; });
    // In the form's Yes / No box (window.manisheeConfirm, _VoucherErrorDialog); Yes follows the link.
    document.querySelectorAll(".leave-form").forEach(a => a.addEventListener("click", e => {
        if (!dirty) return;
        e.preventDefault();
        window.manisheeConfirm("Discard Changes?").then(yes => { if (yes) { dirty = false; window.location.href = a.href; } });
    }));
    document.querySelectorAll("[data-approve-question]").forEach(btn => btn.addEventListener("click", e => {
        if (!btn.dataset.approveQuestion || window.confirm(btn.dataset.approveQuestion)) return;   // not suspended: nothing to ask
        e.preventDefault();
        const keep = document.createElement("input");
        keep.type = "hidden"; keep.name = "submit"; keep.value = "suspend";
        form.appendChild(keep);
        form.requestSubmit();
    }));

    // Contiguous indices for model binding: Input.Lines[i].Field (lines removed or added in between).
    form.addEventListener("submit", () => {
        dirty = false;
        [...tbody.querySelectorAll("tr.line")].forEach((tr, i) => {
            tr.querySelectorAll("[name], [data-name]").forEach(el => {
                const field = el.dataset.name || el.name.replace(/^Input\.Lines\[\d+\]\./, "");
                el.name = `Input.Lines[${i}].${field}`;
                el.dataset.name = field;
            });
        });
    });

    recalc();
    loadBills();
})();
