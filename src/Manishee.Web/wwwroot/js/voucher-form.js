// Voucher form: product lookup (units, default tax), add/remove lines, live totals preview.
// The preview mirrors VoucherCalculator; the server recalculates everything on save.
(function () {
    "use strict";
    const form = document.getElementById("voucher-form");
    if (!form) return;
    const cfg = JSON.parse(document.getElementById("voucher-calc").textContent);
    // Cash vouchers (receipt/payment) have no product lines: the net is the Amount field.
    cfg.columns = cfg.columns || []; cfg.taxes = cfg.taxes || []; cfg.pairs = cfg.pairs || [];
    const columns = Object.fromEntries(cfg.columns.map(c => [c.db.toLowerCase(), c]));
    const netColumns = cfg.columns.filter(c => c.net).map(c => c.db);
    const taxes = Object.fromEntries(cfg.taxes.map(t => [String(t.id), t]));
    const tbody = document.querySelector("#lines tbody");
    const products = new Map();   // id -> product json (cached)

    // .NET Framework formatting: 15 significant digits, then half away from zero.
    const round = (v, d) => {
        if (!isFinite(v)) return 0;
        const s = Number(v.toPrecision(15)), f = Math.pow(10, d);
        return Math.sign(s) * Math.round(Math.abs(s) * f + 1e-9) / f;
    };
    const num = el => { const v = parseFloat((el && el.value || "").replace(/,/g, "")); return isFinite(v) ? v : 0; };
    const money = v => v.toLocaleString("en-IN", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    // Type-to-search boxes show "Name (Code)": the entry's id is on its <option data-id>; older "Name #id" text is still read.
    const idFromList = (text, listId) => {
        const t = (text || "").trim().toLowerCase();
        if (!t) return "";
        const list = document.getElementById(listId);
        if (list) for (const o of list.options) if (o.value.toLowerCase() === t) return o.dataset.id || "";
        const m = /#(\d+)\s*$/.exec(t);
        return m ? m[1] : "";
    };
    const sumFormula = (formula, values) => {
        const neg = formula.startsWith("-");
        const total = formula.replace(/^-/, "").split("+").filter(x => x).reduce((a, n) => a + (values[n.trim().toLowerCase()] || 0), 0);
        return neg ? -total : total;
    };
    const placeOfSupply = () => { const el = document.getElementById("Input_PlaceOfSupplyId"); return el ? Number(el.value) : 0; };

    function calcLine(tr) {
        const v = {};
        const rate = round(Math.abs(num(tr.querySelector(".rate"))), 2), qty = num(tr.querySelector(".qty"));
        v.fqty = qty; v.frate = rate; v.fgross = round(rate * qty, 2);
        const entries = {};
        tr.querySelectorAll(".entry").forEach(e => entries[e.dataset.col.toLowerCase()] = Math.abs(num(e)));
        const tax = taxes[tr.querySelector(".tax").value];
        if (tax) {
            const inter = placeOfSupply() !== 0 && cfg.companyState !== 0 && placeOfSupply() !== cfg.companyState;
            if (inter) entries.figstper = tax.igst; else { entries.fcgstper = tax.cgst; entries.fsgstper = tax.cgst; }
            if (tax.cess) entries.fcessper = tax.cess;
        }
        for (const [entry, amount] of cfg.pairs) {
            const ek = entry.toLowerCase(), ak = amount.toLowerCase();
            if (ek === "ftaxableper") {
                const c = columns.ftaxableval;
                if (c && c.formula.length > 1) v.ftaxableval = round(sumFormula(c.formula, v), 2);
                continue;
            }
            const per = round(entries[ek] || 0, 2);
            v[ek] = per;
            if (!per) { v[ak] = 0; continue; }
            const c = columns[ek] || { formula: "", type: "" };
            const isValue = c.type === "Value";
            if (!c.formula) v[ak] = isValue ? per : 0;
            else if (c.formula === "-") v[ak] = isValue ? -per : 0;
            else { const s = sumFormula(c.formula, v); v[ak] = isValue ? round(s + per, 2) : round(s * per / 100, 2); }
        }
        const net = netColumns.reduce((a, c) => a + (v[c.toLowerCase()] || 0), 0);
        const taxAmount = ["fcgstval", "fsgstval", "figstval", "fcessval"].reduce((a, k) => a + (v[k] || 0), 0);
        // CGST / SGST / IGST / Cess columns the settings show: the line's tax split by the place of supply (LoadSGSTCGSTIGST).
        tr.querySelectorAll(".taxcol").forEach(td => {
            const k = td.dataset.col.toLowerCase(), x = v[k] || 0;
            td.textContent = x ? (k.endsWith("per") ? String(round(x, 2)) : money(x)) : "";
        });
        // The amount columns the settings show (Gross, Taxable Value, Discount amount, CGST amount, ...): worked out, not typed.
        tr.querySelectorAll(".amountcol").forEach(td => {
            const x = v[td.dataset.col.toLowerCase()] || 0;
            td.textContent = x ? money(x) : "";
        });
        tr.title = v.fgross ? `Tax ${money(taxAmount)} · Net ${money(net)}` : "";
        return v;
    }

    // FooterCalculation (VoucherCalculator.FooterValue): Value = input ("-": negated; formula: lines' sum + input),
    // Percentage = lines' formula sum × input / 100 (0 without a formula).
    function footerValue(fo, n, lines) {
        if (!n) return 0;
        const isValue = fo.type === "Value";
        // TCS / overall discount / overall freight (FooterCalculationForTCSDisFreight): Percentage only; a Value type gives 0.
        if (fo.special && isValue) return 0;
        if (!fo.formula) return isValue ? n : 0;
        if (fo.formula.length === 1) return isValue && fo.formula === "-" ? -n : 0;
        const sum = lines.reduce((a, v) => a + sumFormula(fo.formula, v), 0);
        return isValue ? round(sum + n, 2) : round(sum * n / 100, 2);
    }

    function recalc() {
        // Cash vouchers (receipt / payment / petty cash): one line, the Amount (fgross); footers and round-off as on the others.
        const cash = !tbody;
        let lines, total = 0;
        const rows = [];
        if (cash) {
            const amount = round(num(document.getElementById("Input_Amount")), 2);
            lines = [{ fgross: amount }];
            total = amount;
            if (amount) rows.push(["Amount", amount]);
        } else {
            // SNo: the line's position (lines are added and removed).
            tbody.querySelectorAll("tr.line").forEach((tr, i) => { const n = tr.querySelector(".line-no"); if (n) n.textContent = String(i + 1); });
            lines = [...tbody.querySelectorAll("tr.line")].map(calcLine);
            for (const c of netColumns) for (const v of lines) total += v[c.toLowerCase()] || 0;
            const sums = {};
            for (const c of cfg.columns.filter(c => c.net)) sums[c.db] = lines.reduce((a, v) => a + (v[c.db.toLowerCase()] || 0), 0);
            for (const [k, val] of Object.entries(sums)) if (Math.abs(val) >= 0.005) rows.push([labelOf(k), val]);
        }
        // Footer inputs: each amount beside its box; add-to-net amounts join the total (FooterLabelAddition).
        for (const fo of cfg.footers || []) {
            const amount = footerValue(fo, round(num(document.getElementById(`footer-${fo.slot}`)), 2), lines);
            const out = document.getElementById(`footer-amount-${fo.slot}`);
            if (out) out.textContent = amount ? money(amount) : "";
            if (fo.net && amount) { total += amount; rows.push([fo.label, amount]); }
        }
        let net = round(total, 2), roff = 0;
        if (cfg.autoRoundOff) { net = bankers(total); roff = round(net - total, 2); }
        else { roff = round(num(document.getElementById("Input_RoundOff")), 2); net = round(total + roff, 2); }
        if (Math.abs(roff) >= 0.005) rows.push(["Round Off", roff]);
        // The invoice total with the voucher currency's symbol (fl_currency.currSymbol, else its name) before it.
        const symbol = (cfg.currencySymbols || {})[document.querySelector('[name="Input.CurrencyId"]')?.value] || "";
        const totalsTable = document.getElementById("totals");
        if (totalsTable) totalsTable.innerHTML = rows.map(([l, a]) => `<tr><th class="fw-normal">${l}</th><td class="text-end">${money(a)}</td></tr>`).join("")
            + `<tr class="table-light"><th>Net Amount</th><td class="text-end fw-bold">${symbol ? `<span class="currency-symbol">${escapeHtml(symbol)}</span> ` : ""}${money(net)}</td></tr>`;
        lastNet = net;
        updateReference();
    }

    // ---- bill-wise adjustment
    let lastNet = 0;
    const billRows = document.getElementById("bill-rows");
    const partySelect = document.getElementById("Input_PartyId");
    let pendingAmounts = new Map((cfg.adjustments || []).map(a => [String(a.billNo), a.amount]));
    function updateReference() {
        const el = document.getElementById("new-reference");
        if (!el || !billRows) return;
        const adjusted = [...billRows.querySelectorAll(".adjust")].reduce((s, i) => s + num(i), 0);
        el.textContent = money(round(lastNet - adjusted, 2));
    }
    async function loadBills() {
        if (!billRows || !partySelect) return;
        // keep what was typed when the party list reloads
        billRows.querySelectorAll(".adjust").forEach(i => { if (i.value) pendingAmounts.set(i.dataset.bill, num(i)); });
        const party = partySelect.value;
        if (!party || party === "0") { billRows.innerHTML = '<tr><td colspan="5" class="small text-muted">Select the party to see open bills.</td></tr>'; updateReference(); return; }
        const res = await fetch(`${cfg.billsUrl}?party=${encodeURIComponent(party)}&id=${cfg.voucherId}`, { headers: { "Accept": "application/json" } });
        if (!res.ok) return;
        const bills = await res.json();
        if (!bills.length) { billRows.innerHTML = '<tr><td colspan="5" class="small text-muted">No open bills.</td></tr>'; updateReference(); return; }
        billRows.innerHTML = bills.map((b, i) => {
            const v = pendingAmounts.has(String(b.billNo)) ? pendingAmounts.get(String(b.billNo)) : "";
            return `<tr><td class="small">${escapeHtml(b.voucher)}<input type="hidden" name="Input.Adjustments[${i}].BillNo" value="${b.billNo}" /></td>`
                + `<td class="small">${b.date}</td><td class="small">${b.due}</td><td class="text-end small">${money(b.pending)}</td>`
                + `<td style="width:9rem"><input name="Input.Adjustments[${i}].Amount" value="${v}" data-bill="${b.billNo}" class="form-control form-control-sm text-end adjust" inputmode="decimal" aria-label="Adjust ${escapeHtml(b.voucher)}" /></td></tr>`;
        }).join("");
        updateReference();
    }
    if (billRows) billRows.addEventListener("input", updateReference);

    // ---- party: type-to-search box ("Name #id") -> hidden id; picking one fills the place of supply (the party's
    // state, as the desktop does) and reloads the open bills.
    const partyText = document.getElementById("Input_PartyText");

    // ---- Attachment tab: preview the chosen picture in its box before saving
    document.querySelectorAll(".attachment-input").forEach(input => {
        input.addEventListener("change", () => {
            const box = document.getElementById(`attachment-preview-${input.dataset.slot}`);
            const file = input.files && input.files[0];
            if (!box || !file) return;
            const img = document.createElement("img");
            img.alt = file.name;
            img.src = URL.createObjectURL(file);
            box.replaceChildren(img);
        });
    });

    // ---- currency -> its conversion rate (read-only, as the desktop's Conversion box)
    const currency = document.getElementById("Input_CurrencyId");
    const conversion = document.getElementById("conversion");
    if (currency && conversion && cfg.currencyRates) {
        currency.addEventListener("change", () => {
            const rate = cfg.currencyRates[currency.value];
            conversion.value = rate === undefined ? "" : String(rate);
        });
    }
    // A different currency changes the symbol before the invoice total.
    if (currency) currency.addEventListener("change", () => recalc());

    // ---- Add Shipping (frm_salinv): ticked shows the Ship To box, unticked hides and clears it. The box lists only the
    // ship-to records configured for the selected customer in Ship To Master (Loadshiptomaster).
    const addShipping = document.getElementById("Input_AddShipping");
    const shipTo = document.getElementById("Input_ShipToId");
    const shipEmpty = document.getElementById("shipto-empty");
    // The box stays in place (layout) but is disabled - and so not posted - until Add Shipping is ticked.
    function syncShipping() {
        if (!addShipping || !shipTo) return;
        const on = addShipping.checked;
        if (!on) shipTo.value = "0";
        shipTo.disabled = !on || shipTo.dataset.locked === "true";
        shipTo.classList.toggle("mandatory", on);   // required while Add Shipping is ticked
        shipTo.options[0].text = on ? "Select ship to..." : "No shipping";
        if (shipEmpty) shipEmpty.classList.toggle("d-none", !on || shipTo.options.length > 1);
    }
    if (addShipping) addShipping.addEventListener("change", syncShipping);
    function fillShipTos(list) {
        if (!shipTo) return;
        shipTo.innerHTML = '<option value="0"></option>'
            + list.map(s => `<option value="${s.id}">${escapeHtml(s.name)}</option>`).join("");
        syncShipping();
    }

    // ---- payment terms -> due date: invoice date + the term's credit days (frm_salinv cmb_payment_terms change; 0 days
    // leaves the due date as it is). The box may be hidden by the settings: then it is the hidden input.
    const terms = document.getElementById("Input_PaymentTermsId") || form.querySelector('[name="Input.PaymentTermsId"]');
    const dueDate = document.getElementById("Input_DueDate");
    const invoiceDate = document.getElementById("Input_Date");
    function applyTermDays() {
        if (!terms || !dueDate || !invoiceDate || !invoiceDate.value) return;
        const days = (cfg.paymentTermDays || {})[terms.value] || 0;
        if (!days) return;
        const d = new Date(invoiceDate.value + "T00:00:00");
        d.setDate(d.getDate() + days);
        dueDate.value = `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, "0")}-${String(d.getDate()).padStart(2, "0")}`;
    }
    if (terms && terms.tagName === "SELECT") terms.addEventListener("change", applyTermDays);

    if (partyText && partySelect) {
        partyText.addEventListener("change", async () => {
            const id = idFromList(partyText.value, "parties-list");
            partySelect.value = id || "0";
            pendingAmounts = new Map();
            let party = null;
            if (id && cfg.partyUrl) {
                const res = await fetch(`${cfg.partyUrl}/${id}`, { headers: { "Accept": "application/json" } });
                if (res.ok) {
                    party = await res.json();
                    const pos = document.getElementById("Input_PlaceOfSupplyId");
                    if (pos && party.state && [...pos.options].some(o => o.value === String(party.state))) {
                        pos.value = String(party.state);
                        recalc();   // CGST+SGST vs IGST follows the place of supply
                    }
                    // The account's own payment terms (frm_salinv: Loadpaymentterms), which then set the due date.
                    if (terms && party.paymentTerms && (terms.tagName !== "SELECT" || [...terms.options].some(o => o.value === String(party.paymentTerms)))) {
                        terms.value = String(party.paymentTerms);
                        applyTermDays();
                    }
                }
            }
            fillShipTos(party && party.shipTos ? party.shipTos : []);
            loadBills();
        });
    }
    const labelNames = { fgross: "Gross", fdisval: "Discount", fpackingval: "Packing", ffrieightval: "Freight", fcgstval: "CGST", fsgstval: "SGST", figstval: "IGST", fcessval: "Cess" };
    const labelOf = db => labelNames[db.toLowerCase()] || db;
    const bankers = x => { const f = Math.floor(x), d = x - f; if (Math.abs(d - 0.5) < 1e-9) return f % 2 === 0 ? f : f + 1; return Math.round(x); };

    async function loadProduct(tr, applyDefaults) {
        const id = idFromList(tr.querySelector(".product").value, "products-list") || tr.querySelector(".product-id").value;
        const unit = tr.querySelector(".unit");
        if (!id || id === "0") { unit.innerHTML = ""; tr.querySelector(".product-id").value = 0; recalc(); return; }
        tr.querySelector(".product-id").value = id;
        let p = products.get(id);
        if (!p) {
            const res = await fetch(`${cfg.productUrl}/${id}`, { headers: { "Accept": "application/json" } });
            if (!res.ok) return;
            p = await res.json();
            products.set(id, p);
        }
        const selected = applyDefaults ? 0 : Number(tr.dataset.unit || 0);
        unit.innerHTML = p.units.map(u => `<option value="${u.id}" data-conv="${u.conversion}">${escapeHtml(u.name)}${u.conversion !== 1 ? ` (×${u.conversion})` : ""}</option>`).join("");
        if (selected && p.units.some(u => u.id === selected)) unit.value = String(selected);
        if (applyDefaults) {
            tr.querySelector(".tax").value = String(p.taxId || 0);
            const d = tr.querySelector(".description");
            if (!d.value) d.value = p.printName || p.name;
            d.title = d.value;
            await applyPreload(tr, id);
        }
        recalc();
    }

    // ---- preload (Transaction Settings › Voucher Settings "preload"; frm_salinv ActivateDgvForPreload): picking a product
    // fills those columns from Rate Master for the line's account / cost center, the date and the price book. "$" preloads
    // always replace the value; the others only fill an empty box. The server reads "$" preloads again on save.
    const valueOf = (sel) => { const el = typeof sel === "string" ? form.querySelector(sel) : sel; return el ? el.value || "0" : "0"; };
    async function applyPreload(tr, productId) {
        if (!cfg.preloadUrl) return;
        const lineParty = tr.querySelector('[name$=".PartyText"], [data-name="PartyText"]');
        const party = lineParty ? (idFromList(lineParty.value, "parties-list") || "0") : valueOf("#Input_PartyId");
        const lineCost = tr.querySelector('[name$=".CostCenterId"], [data-name="CostCenterId"]');
        const costCenter = lineCost ? valueOf(lineCost) : valueOf('[name="Input.CostCenterId"]');
        const date = (document.getElementById("Input_Date") || {}).value || "";
        const book = valueOf('[name="Input.PriceBookId"]');
        const url = `${cfg.preloadUrl}?product=${encodeURIComponent(productId)}&date=${encodeURIComponent(date)}&party=${party}&costCenter=${costCenter}&priceBook=${book}`;
        const res = await fetch(url, { headers: { "Accept": "application/json" } });
        if (!res.ok) return;
        for (const p of await res.json()) {
            const col = p.column.toLowerCase();
            const box = col === "frate" ? tr.querySelector(".rate")
                : [...tr.querySelectorAll(".entry")].find(e => e.dataset.col.toLowerCase() === col);
            if (!box) continue;
            if (p.always || !box.value) box.value = p.value == null ? "" : String(p.value);
        }
    }
    const escapeHtml = s => String(s).replace(/[&<>"']/g, ch => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[ch]));

    // A new line's searchable boxes (the account per line: site.js data-searchable sets up the boxes there at load only).
    const searchable = tr => tr.querySelectorAll("select[data-searchable]").forEach(s => window.manisheeSearchable && window.manisheeSearchable(s));
    function addLine() {
        const tr = document.getElementById("line-template").content.firstElementChild.cloneNode(true);
        tbody.appendChild(tr);
        searchable(tr);
        tr.querySelector(".product").focus();
    }

    const amountInput = document.getElementById("Input_Amount");
    if (amountInput) amountInput.addEventListener("input", recalc);
    if (tbody) {
    tbody.addEventListener("input", e => { if (!e.target.classList.contains("product")) recalc(); });
    tbody.addEventListener("change", e => {
        const tr = e.target.closest("tr.line");
        if (e.target.classList.contains("product")) { tr.querySelector(".description").value = ""; loadProduct(tr, true); }
        else recalc();
    });
    // Description: one line until clicked (site.css opens it to several on focus). Leaving it closes it again, even
    // if it was dragged taller, and its tip carries the whole text.
    const describe = d => { d.title = d.value; };
    tbody.querySelectorAll(".description").forEach(describe);
    tbody.addEventListener("focusout", e => {
        if (!e.target.classList.contains("description")) return;
        e.target.style.height = "";
        e.target.scrollTop = 0;
        describe(e.target);
    });
    tbody.addEventListener("click", e => {
        if (!e.target.classList.contains("remove")) return;
        const rows = tbody.querySelectorAll("tr.line");
        const tr = e.target.closest("tr");
        if (rows.length > 1) tr.remove();
        else {
            tr.querySelectorAll("input:not([type=hidden])").forEach(i => i.value = "");
            // (a searchable box shows its select's choice again: the account stays)
            tr.querySelectorAll("select[data-searchable]").forEach(s => s.dispatchEvent(new Event("searchable:refresh")));
            // (and its supply chain links: the line starts again)
            tr.querySelectorAll(".link-id").forEach(i => i.value = "0");
            tr.querySelectorAll(".link-status-value").forEach(i => i.value = "");
            tr.querySelectorAll(".link-status").forEach(td => td.textContent = "");
            const lb = tr.querySelector(".link-line");
            if (lb) { lb.textContent = "Link"; lb.title = "Link this line"; lb.classList.replace("btn-primary", "btn-outline-primary"); }
        }
        recalc();
    });
    document.getElementById("add-line").addEventListener("click", addLine);
    const pos = document.getElementById("Input_PlaceOfSupplyId");
    if (pos) pos.addEventListener("change", recalc);
    const roundOff = document.getElementById("Input_RoundOff");
    if (roundOff) roundOff.addEventListener("input", recalc);
    document.querySelectorAll(".footer-input").forEach(el => el.addEventListener("input", recalc));
    }

    // ---- labels open their master (frm_salinv label click): a new record, or the one selected; the saved record comes
    // back from the window (Views/Shared/MasterPopupSaved.cshtml) and is put into the field.
    let masterTarget = null, lastProduct = null;
    document.addEventListener("focusin", e => { if (e.target.classList && e.target.classList.contains("product")) lastProduct = e.target; });
    document.querySelectorAll(".master-link").forEach(a => a.addEventListener("click", e => {
        e.preventDefault();
        masterTarget = a.dataset.target;
        let id = "0";
        if (masterTarget === "party") id = (document.getElementById("Input_PartyId") || {}).value || "0";
        else if (masterTarget === "product") id = lastProduct ? (lastProduct.closest("tr").querySelector(".product-id").value || "0") : "0";
        else { const el = document.getElementById(masterTarget); id = el ? el.value : "0"; }
        let url = id && id !== "0" ? a.dataset.edit.replace("__id__", id) : a.dataset.new;
        // A new ship to is for the selected customer.
        const party = document.getElementById("Input_PartyId");
        if (masterTarget === "Input_ShipToId" && (!id || id === "0") && party && party.value !== "0")
            url += (url.includes("?") ? "&" : "?") + "customer=" + encodeURIComponent(party.value);
        const win = window.open(url, "manisheeMaster", "width=1200,height=860,scrollbars=yes,resizable=yes");
        if (win) win.focus();
    }));
    // Ctrl+E (frm_salinv KeyDown): the master of the field being typed in, as a click on its label; elsewhere on the
    // form, the customer / supplier (party) - e.g. a new account.
    document.addEventListener("keydown", e => {
        if (!e.ctrlKey || e.altKey || e.shiftKey || e.metaKey || (e.key !== "e" && e.key !== "E")) return;
        const el = document.activeElement;
        const id = el && el.id ? el.id.replace(/-search$/, "") : "";   // a searchable box (site.js) stands for its select
        const target = !el ? "party"
            : id === "Input_PartyText" ? "party"
            : el.classList && el.classList.contains("product") ? "product"
            : id && document.querySelector(`.master-link[data-target="${id}"]`) ? id
            : "party";
        const link = document.querySelector(`.master-link[data-target="${target}"]`) || document.querySelector('.master-link[data-target="party"]');
        if (!link) return;   // the user may not add or change that master
        e.preventDefault();
        link.click();
    });
    window.addEventListener("message", e => {
        if (e.origin !== window.location.origin || !e.data || e.data.type !== "manishee-master-saved" || !masterTarget) return;
        const d = e.data, id = String(d.id);
        if (masterTarget === "party" || masterTarget === "product") {
            const list = document.getElementById(masterTarget === "party" ? "parties-list" : "products-list");
            let opt = list ? [...list.options].find(o => o.dataset.id === id) : null;
            if (list && !opt) { opt = document.createElement("option"); opt.dataset.id = id; list.appendChild(opt); }
            if (opt) opt.value = d.text;
            if (masterTarget === "product") products.delete(id);   // reload its units / tax
            const box = masterTarget === "party" ? document.getElementById("Input_PartyText") : lastProduct;
            if (box) { box.value = d.text; box.dispatchEvent(new Event("change", { bubbles: true })); }
        } else {
            const sel = document.getElementById(masterTarget);
            if (sel) {
                if (masterTarget === "Input_ShipToId") {
                    const add = document.getElementById("Input_AddShipping");
                    if (add && !add.checked) { add.checked = true; add.dispatchEvent(new Event("change")); }
                }
                let opt = [...sel.options].find(o => o.value === id);
                if (!opt) { opt = new Option(d.name, id); sel.add(opt); }
                opt.text = d.name;
                sel.value = id;
                sel.dispatchEvent(new Event("change", { bubbles: true }));
                sel.dispatchEvent(new Event("searchable:refresh"));   // a searchable box shows the new choice
            }
        }
        masterTarget = null;
    });

    // ---- Enter moves to the next field (as on the desktop forms) instead of the browser's "Enter submits the form",
    // which would post the whole voucher from any box. Saving is the Save / Update buttons only. The next field is the
    // next box in the form that can be typed in or chosen from (labels, read-only and disabled boxes skipped).
    const fieldSelector = "input:not([type=hidden]):not([type=checkbox]):not([type=radio]):not([type=file]):not([type=button]):not([type=submit]), select, textarea";
    const isField = el => el.matches(fieldSelector) && !el.disabled && !el.readOnly && el.tabIndex >= 0
        && el.offsetParent !== null && !el.closest("[hidden], .d-none");
    form.addEventListener("keydown", e => {
        if (e.key !== "Enter" || e.ctrlKey || e.altKey || e.shiftKey || e.metaKey || e.isComposing) return;
        const el = e.target;
        if (!(el instanceof HTMLElement) || !el.matches(fieldSelector) || el.tagName === "TEXTAREA") return;
        e.preventDefault();
        const fields = [...form.querySelectorAll(fieldSelector)].filter(isField);
        const next = fields[fields.indexOf(el) + 1];
        if (next) { next.focus(); next.select?.(); }
    });

    // ---- desktop buttons (frm_salinv): a suspended voucher's Save asks before approving it (No keeps it suspended); New,
    // Prev, Next, Delete, A and Close ask "Discard Changes?" when the form was changed.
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
    // (After every submit listener ran: a save held back by the stock question keeps the changes counted.)
    form.addEventListener("submit", e => setTimeout(() => { if (!e.defaultPrevented) dirty = false; }));

    // Contiguous indices for model binding: Input.Lines[i].Field
    form.addEventListener("submit", () => {
        if (!tbody) return;
        [...tbody.querySelectorAll("tr.line")].forEach((tr, i) => {
            tr.querySelectorAll("[name], [data-name]").forEach(el => {
                const field = el.dataset.name || el.name.replace(/^Input\.Lines\[\d+\]\./, "");
                el.name = `Input.Lines[${i}].${field}`;
                el.dataset.name = field;
            });
        });
    });

    // ---- Save (a new voucher) and Update (an edited one) alike: the desktop's stock check (frm_salinv btn_save_Click →
    // StockCheck) before posting. Each product short of stock asks "... Do you want to continue?": No puts the cursor on
    // that line's quantity and saves nothing, Yes goes on to the next product, and all Yes saves. A role holding "Allow
    // Negative Stock" gets the message with OK only and nothing is saved. The server checks again on save.
    const stockDialog = document.getElementById("stock-dialog");
    let stockAnswered = false, stockChecking = false;
    function askStock(message, blocked) {
        return new Promise(resolve => {
            document.getElementById("stock-dialog-message").textContent = message;
            stockDialog.querySelectorAll("[data-answer]").forEach(b =>
                b.classList.toggle("d-none", blocked ? b.dataset.answer !== "ok" : b.dataset.answer === "ok"));
            const modal = bootstrap.Modal.getOrCreateInstance(stockDialog);
            let answer = "no";
            const onClick = e => { const b = e.target.closest("[data-answer]"); if (b) { answer = b.dataset.answer; modal.hide(); } };
            stockDialog.addEventListener("click", onClick);
            stockDialog.addEventListener("shown.bs.modal", () => stockDialog.querySelector(`[data-answer="${blocked ? "ok" : "yes"}"]`).focus(), { once: true });
            stockDialog.addEventListener("hidden.bs.modal", () => { stockDialog.removeEventListener("click", onClick); resolve(answer === "yes"); }, { once: true });
            modal.show();
        });
    }
    function focusQuantity(line) {
        const tr = tbody ? tbody.querySelectorAll("tr.line")[line] : null;
        const qty = tr ? tr.querySelector(".qty") : null;
        if (qty) { qty.focus(); qty.select(); }
    }
    // The stock questions of one press of Save / Update, then `then` (the e-way bill / e-invoice question, which runs this
    // once the save's checks have passed; false stops), then the post. Suspend has no stock question.
    async function submitAfterStock(by, then) {
        if (stockChecking) return;
        stockChecking = true;
        try {
            let anyYes = false;
            if (cfg.stockCheckUrl && stockDialog && by && by.name === "submit" && by.value === "save") {
                // The form as it would be posted (the lines are numbered above), without the pictures.
                const data = new FormData(form);
                for (const [k, v] of [...data.entries()]) if (v instanceof File) data.delete(k);
                data.set("id", String(cfg.voucherId || 0));
                let result = null;
                try {
                    const res = await fetch(cfg.stockCheckUrl, { method: "POST", body: data, headers: { "Accept": "application/json" } });
                    if (res.ok) result = await res.json();
                } catch { result = null; }   // not checked here: the save checks and asks on the page
                for (const s of (result && result.shortages) || []) {
                    if (result.blocked) { await askStock(s.message, true); focusQuantity(s.line); return; }
                    if (!await askStock(`${s.message} Do you want to continue?`, false)) { focusQuantity(s.line); return; }
                    anyYes = true;
                }
            }
            if (then && !await then()) return;
            const confirm = document.createElement("input");
            confirm.type = "hidden"; confirm.name = "Input.ConfirmNegativeStock"; confirm.value = "true";
            if (anyYes) form.appendChild(confirm);
            stockAnswered = true;
            if (by) form.requestSubmit(by); else form.requestSubmit();
            // (The form's data is taken during requestSubmit; a submit the browser refused asks again next time.)
            stockAnswered = false;
            confirm.remove();
        } finally { stockChecking = false; }
    }
    window.manisheeSubmitAfterStock = submitAfterStock;
    form.addEventListener("submit", e => {
        const by = e.submitter;
        // Held back by the e-way bill / e-invoice question, which asks the stock question itself.
        if (e.defaultPrevented) return;
        if (!cfg.stockCheckUrl || !stockDialog || stockAnswered || !by || by.name !== "submit" || by.value !== "save") return;
        e.preventDefault();
        submitAfterStock(by);
    });
    // The warning shown by the save itself (no script ran): No closes it and goes back to the lines.
    const negativeNo = document.getElementById("confirm-negative-no");
    if (negativeNo) negativeNo.addEventListener("click", () => { document.getElementById("confirm-negative-box").remove(); focusQuantity(0); });

    // ---- Serial numbers (Inventory Settings "Enable Serial No"; frm_salinv opens frm_Serialnotrack when a quantity is
    // entered). Stock in: one row per unit, typed - a serial, "ABC001,5" (five in sequence), "A1,A2,A3" or pasted lines -
    // with the alias box's alias. Stock out: ticked from the serials in stock on the line's product and warehouse
    // (frm_serialnotracking) or typed. The line keeps them in its SerialText box ("serial<TAB>alias" per line); the server
    // checks them again on save.
    const serialDialog = document.getElementById("serial-dialog");
    if (cfg.serials && serialDialog && tbody) {
        const sd = {
            entry: document.getElementById("serial-entry"), alias: document.getElementById("serial-alias"),
            filter: document.getElementById("serial-filter"), rows: document.getElementById("serial-rows"),
            head: document.getElementById("serial-head"), error: document.getElementById("serial-error"),
            items: document.getElementById("serial-items")
        };
        const stockIn = cfg.serials.stockIn;
        serialDialog.querySelectorAll(".serial-in-only").forEach(el => el.classList.toggle("d-none", !stockIn));
        serialDialog.querySelectorAll(".serial-out-only").forEach(el => el.classList.toggle("d-none", stockIn));
        const special = /[;',\t]/;
        const parseSerials = text => (text || "").split("\n").map(r => r.replace(/\r$/, "").split("\t"))
            .map(p => ({ no: (p[0] || "").trim(), alias: (p[1] || "").trim() })).filter(s => s.no);
        const formatSerials = list => list.map(s => s.alias ? `${s.no}\t${s.alias}` : s.no).join("\n");
        const same = (a, b) => a.toLowerCase() === b.toLowerCase();
        const lineWarehouse = tr => {
            const own = tr.querySelector('[name$=".WarehouseId"], [data-name="WarehouseId"]');
            return Number((own || form.querySelector('[name="Input.WarehouseId"]') || { value: 0 }).value) || 0;
        };
        const lineProduct = tr => Number(tr.querySelector(".product-id").value) || 0;
        const updateStock = () => {
            const box = document.getElementById("Input_UpdateStock");
            return box ? box.checked : (form.querySelector('[name="Input.UpdateStock"]') || {}).value === "true";
        };
        function showCount(tr) {
            const n = parseSerials(tr.querySelector(".serial-text").value).length;
            tr.querySelector(".serial-count").textContent = n ? ` ${n}` : "";
        }
        // The serials other lines already hold: on a stock-in voucher any line (a serial comes in once); on a stock-out one
        // the lines of the same product and warehouse (frm_Serialnotrack snotfind1).
        function otherSerials(tr) {
            const used = [];
            tbody.querySelectorAll("tr.line").forEach(o => {
                if (o === tr) return;
                if (!stockIn && (lineProduct(o) !== lineProduct(tr) || lineWarehouse(o) !== lineWarehouse(tr))) return;
                parseSerials(o.querySelector(".serial-text").value).forEach(s => used.push(s.no));
            });
            return used;
        }

        let cur = null;   // { tr, qty, list (stock in: rows), available, picked (stock out) }
        const fail = msg => { sd.error.textContent = msg; sd.error.classList.toggle("d-none", !msg); };

        // -- stock in: one row per unit
        function renderIn() {
            sd.head.innerHTML = '<tr><th class="small">#</th><th class="small">Serial Number</th><th class="small">Alias Number</th><th></th></tr>';
            sd.rows.innerHTML = cur.list.map((s, i) => `<tr data-i="${i}"><td class="small text-muted">${i + 1}</td>`
                + `<td><input class="form-control form-control-sm sn-no" maxlength="200" value="${escapeHtml(s.no)}" aria-label="Serial number ${i + 1}" /></td>`
                + `<td><input class="form-control form-control-sm sn-alias" maxlength="200" value="${escapeHtml(s.alias)}" aria-label="Alias number ${i + 1}" /></td>`
                + `<td><button type="button" class="btn btn-sm btn-outline-danger sn-del" aria-label="Delete row ${i + 1}">&times;</button></td></tr>`).join("");
            countIn();
        }
        const readIn = () => sd.rows.querySelectorAll("tr").forEach(r => {
            const s = cur.list[Number(r.dataset.i)];
            s.no = r.querySelector(".sn-no").value.trim(); s.alias = r.querySelector(".sn-alias").value.trim();
        });
        const countIn = () => { sd.items.textContent = String(cur.list.filter(s => s.no).length); };
        // txt_serialno KeyDown / TextChanged: what was typed fills the next empty rows.
        function addIn(text) {
            readIn();
            // (A comma separates serials here; ';' and ''' are refused.)
            if (/[;'\t]/.test(text)) return fail("The string contains special characters.");
            const lines = text.split(/\r?\n/).map(t => t.trim()).filter(t => t);
            let values = [];
            if (lines.length > 1) values = lines;
            else if (lines.length === 1) {
                const t = lines[0], parts = t.split(",").map(v => v.trim()).filter(v => v);
                const seq = /^(.*?)(\d+)$/.exec(parts[0] || "");
                if (parts.length === 2 && /^\d+$/.test(parts[1]) && seq) {
                    // "ABC001,5": ABC001 ... ABC005 (the number keeps its width).
                    let n = Number(seq[2]);
                    for (let k = 0; k < Number(parts[1]); k++, n++) values.push(seq[1] + String(n).padStart(seq[2].length, "0"));
                } else values = parts;
            }
            const alias = sd.alias.value.trim();
            if (special.test(alias)) return fail("The string contains special characters.");
            const taken = cur.list.map(s => s.no).filter(v => v).concat(otherSerials(cur.tr));
            for (const v of values) {
                if (taken.some(x => same(x, v))) { fail(`Dupicate Serial Number Found: ${v}`); continue; }
                const slot = cur.list.find(s => !s.no);
                if (!slot) { fail(`All ${cur.qty} rows are filled.`); break; }
                slot.no = v; slot.alias = alias; taken.push(v);
            }
            renderIn();
        }
        function okIn() {
            readIn();
            const others = otherSerials(cur.tr);
            for (let i = 0; i < cur.list.length; i++) {
                const s = cur.list[i];
                if (!s.no) return fail(`Empty row found at row ${i + 1}: enter its serial number.`);
                if (special.test(s.no) || special.test(s.alias)) return fail(`The string contains special characters: row ${i + 1}.`);
                if (cur.list.slice(0, i).some(o => same(o.no, s.no)) || others.some(o => same(o, s.no)))
                    return fail(`Duplicate data found in Serial Number column: ${s.no} already inserted`);
            }
            return cur.list.map(s => ({ no: s.no, alias: s.alias }));
        }

        // -- stock out: tick from the serials in stock
        function renderOut() {
            sd.head.innerHTML = '<tr><th></th><th class="small">Serial Number</th><th class="small">Alias Number</th><th class="small">Voucher No</th><th class="small">Voucher Date</th></tr>';
            const f = sd.filter.value.trim().toLowerCase();
            const shown = cur.available.filter(s => !f || s.no.toLowerCase().includes(f) || (s.alias || "").toLowerCase().includes(f));
            sd.rows.innerHTML = shown.length ? shown.map(s => `<tr><td><input type="checkbox" class="form-check-input sn-pick" data-no="${escapeHtml(s.no)}"`
                + `${cur.picked.some(p => same(p, s.no)) ? " checked" : ""} aria-label="Issue ${escapeHtml(s.no)}" /></td>`
                + `<td>${escapeHtml(s.no)}</td><td class="small">${escapeHtml(s.alias || "")}</td><td class="small">${escapeHtml(s.voucherNo)}</td><td class="small">${s.date}</td></tr>`).join("")
                : `<tr><td colspan="5" class="small text-muted">No serial numbers of this product are in stock${lineWarehouse(cur.tr) ? " on this warehouse" : ""}.</td></tr>`;
            sd.items.textContent = String(cur.picked.length);
        }
        function pickOut(no) {
            const s = cur.available.find(a => same(a.no, no));
            if (!s) return fail(`this serial number is not found: ${no}`);
            if (cur.picked.some(p => same(p, s.no))) return fail(`Dupicate Serial Number Found: ${s.no}`);
            if (cur.picked.length >= cur.qty) return fail(`Only ${cur.qty} serial numbers can be issued on this line.`);
            cur.picked.push(s.no);
        }

        async function openSerials(tr) {
            fail("");
            const qty = num(tr.querySelector(".qty"));
            if (!lineProduct(tr)) { manisheeError("Select the product first.", tr.querySelector(".product")); return; }
            if (!(qty > 0) || qty !== Math.floor(qty)) { manisheeError("Enter a whole quantity first: each unit takes one serial number.", tr.querySelector(".qty")); return; }
            const stored = parseSerials(tr.querySelector(".serial-text").value);
            cur = { tr, qty };
            document.getElementById("serial-product").textContent = tr.querySelector(".product").value;
            document.getElementById("serial-qty").textContent = String(qty);
            sd.entry.value = ""; sd.alias.value = ""; sd.filter.value = "";
            if (stockIn) {
                cur.list = Array.from({ length: qty }, (_, i) => stored[i] ? { ...stored[i] } : { no: "", alias: "" });
                renderIn();
            } else {
                sd.rows.innerHTML = '<tr><td class="small text-muted">Loading...</td></tr>';
                const url = `${cfg.serials.url}?product=${lineProduct(tr)}&warehouse=${lineWarehouse(tr)}&id=${cfg.voucherId || 0}`;
                const res = await fetch(url, { headers: { "Accept": "application/json" } });
                const others = otherSerials(tr);
                cur.available = res.ok ? (await res.json()).filter(s => !others.some(o => same(o, s.no))) : [];
                cur.picked = stored.map(s => s.no).filter(no => cur.available.some(a => same(a.no, no))).slice(0, qty);
                renderOut();
            }
            bootstrap.Modal.getOrCreateInstance(serialDialog).show();
        }

        sd.entry.addEventListener("keydown", e => {
            if (e.key !== "Enter" || e.shiftKey) return;
            e.preventDefault();
            e.stopPropagation();   // (not the form's Enter-to-next-field)
            document.getElementById("serial-add").click();
        });
        // Several lines pasted at once go in straight away (txt_serialno_TextChanged).
        sd.entry.addEventListener("paste", () => setTimeout(() => { if (sd.entry.value.includes("\n")) document.getElementById("serial-add").click(); }));
        document.getElementById("serial-add").addEventListener("click", () => {
            fail("");
            const text = sd.entry.value;
            if (!text.trim() || !cur) return;
            if (stockIn) addIn(text);
            else { text.split(/[\r\n,]+/).map(t => t.trim()).filter(t => t).forEach(pickOut); renderOut(); }
            sd.entry.value = "";
            sd.entry.focus();
        });
        sd.filter.addEventListener("input", () => cur && renderOut());
        sd.rows.addEventListener("input", () => { if (cur && stockIn) { readIn(); countIn(); } });
        sd.rows.addEventListener("click", e => {
            if (!cur) return;
            if (e.target.classList.contains("sn-del") && window.confirm("Are you sure to delete this Row?")) {
                readIn();
                cur.list[Number(e.target.closest("tr").dataset.i)] = { no: "", alias: "" };
                renderIn();
            }
        });
        sd.rows.addEventListener("change", e => {
            if (!cur || !e.target.classList.contains("sn-pick")) return;
            fail("");
            const no = e.target.dataset.no;
            if (e.target.checked) { pickOut(no); }
            else cur.picked = cur.picked.filter(p => !same(p, no));
            renderOut();
        });
        document.getElementById("serial-clear").addEventListener("click", () => {
            if (!cur || !window.confirm("Are you want clear All Data")) return;
            fail("");
            if (stockIn) { cur.list = cur.list.map(() => ({ no: "", alias: "" })); renderIn(); }
            else { cur.picked = []; renderOut(); }
        });
        document.getElementById("serial-ok").addEventListener("click", () => {
            if (!cur) return;
            fail("");
            const list = stockIn ? okIn() : cur.picked.map(no => ({ no, alias: "" }));
            if (!list) return;
            cur.tr.querySelector(".serial-text").value = formatSerials(list);
            showCount(cur.tr);
            dirty = true;
            bootstrap.Modal.getOrCreateInstance(serialDialog).hide();
        });
        serialDialog.addEventListener("shown.bs.modal", () => sd.entry.focus());
        serialDialog.addEventListener("hidden.bs.modal", () => {
            const qty = cur && cur.tr.querySelector(".qty");
            cur = null;
            if (qty) qty.focus();
        });

        tbody.addEventListener("click", e => {
            const btn = e.target.closest(".serial-btn");
            if (btn) openSerials(btn.closest("tr.line"));
        });
        tbody.addEventListener("change", e => {
            const tr = e.target.closest("tr.line");
            if (!tr || !tr.querySelector(".serial-text")) return;
            const text = tr.querySelector(".serial-text");
            // A new product, or another warehouse on a stock-out line: the serials picked no longer apply.
            if (e.target.classList.contains("product") || (!stockIn && e.target.matches('[name$=".WarehouseId"], [data-name="WarehouseId"]'))) {
                text.value = ""; showCount(tr);
            }
            // The quantity entered: the window opens, as on the desktop, when the serials do not match it yet.
            if (e.target.classList.contains("qty") && updateStock() && lineProduct(tr)) {
                const qty = num(e.target), n = parseSerials(text.value).length;
                if (qty > 0 && (stockIn ? n !== qty : n === 0 || n > qty)) openSerials(tr);
            }
        });
        // The header warehouse changed: a stock-out voucher's serials were picked on the old one.
        const headerWarehouse = form.querySelector('select[name="Input.WarehouseId"]');
        if (headerWarehouse && !stockIn)
            headerWarehouse.addEventListener("change", () => tbody.querySelectorAll("tr.line").forEach(tr => {
                const text = tr.querySelector(".serial-text");
                if (text && !tr.querySelector('[name$=".WarehouseId"], [data-name="WarehouseId"]')) { text.value = ""; showCount(tr); }
            }));
    }

    // ---- Supply chain Link (frm_salinv btn_link → frm_pending): the open lines of the documents this voucher comes from
    // (Sales Quotation → Sales Order, Sales Order / Delivery Note → Sales Invoice, Purchase Order → Good Received Note, Purchase
    // Order or Good Received Note → Purchase Bill). From a line holding a product and a quantity: that line is linked to the one
    // chosen (with "Link Cannot be Exceed the Value": not more than is pending plus the tolerance). From an empty line or the
    // Link button: each ticked line fills a voucher line - product, pending quantity, rate, discount / packing / freight, tax,
    // unit - starting there. The server checks every link again on save.
    const linkDialog = document.getElementById("link-dialog");
    if (cfg.links && linkDialog && tbody) {
        const ld = {
            rows: document.getElementById("link-rows"), filter: document.getElementById("link-filter"), error: document.getElementById("link-error"),
            mode: document.getElementById("link-mode"), all: document.getElementById("link-all"), remove: document.getElementById("link-remove"),
            tabs: document.getElementById("link-tabs")
        };
        const qtyText = v => String(round(v, 4));
        const lineProduct = tr => Number(tr.querySelector(".product-id").value) || 0;
        const isFilled = tr => lineProduct(tr) > 0 && num(tr.querySelector(".qty")) > 0;
        const isEmpty = tr => lineProduct(tr) === 0 && !tr.querySelector(".product").value.trim() && !num(tr.querySelector(".qty"));
        const linkOf = (tr, column) => Number((tr.querySelector(`.link-id[data-col="${column}"]`) || {}).value || 0);
        // The "... only" rules compare the header's party / cost center / warehouse, or the line's own where they are in the body.
        function places(tr) {
            const lineParty = tr ? tr.querySelector('[name$=".PartyText"], [data-name="PartyText"]') : null;
            const party = lineParty ? Number(idFromList(lineParty.value, "parties-list") || 0) : Number(valueOf("#Input_PartyId"));
            const lineCost = tr ? tr.querySelector('[name$=".CostCenterId"], [data-name="CostCenterId"]') : null;
            const lineWarehouse = tr ? tr.querySelector('[name$=".WarehouseId"], [data-name="WarehouseId"]') : null;
            return {
                party, costCenter: Number(lineCost ? valueOf(lineCost) : valueOf('[name="Input.CostCenterId"]')),
                warehouse: Number(lineWarehouse ? valueOf(lineWarehouse) : valueOf('[name="Input.WarehouseId"]'))
            };
        }
        function setStatus(tr, status) {
            tr.querySelectorAll(".link-status-value").forEach(i => i.value = status);
            tr.querySelectorAll(".link-status").forEach(td => td.textContent = status);
            const b = tr.querySelector(".link-line");
            if (!b) return;
            b.textContent = status || "Link";
            b.title = status ? `Linked to ${status}` : "Link this line";
            b.classList.toggle("btn-primary", !!status);
            b.classList.toggle("btn-outline-primary", !status);
        }
        // One link per line (btn_link, Sales Invoice: flink1 and flink2 are cleared before the chosen one is set).
        function setLink(tr, tab, link, status) {
            for (const c of cfg.links.columns) { const box = tr.querySelector(`.link-id[data-col="${c}"]`); if (box) box.value = "0"; }
            const box = tab ? tr.querySelector(`.link-id[data-col="${tab.column}"]`) : null;
            if (box && link) box.value = String(link);
            setStatus(tr, box && link ? status : "");
            dirty = true;
        }
        function newLine() {
            const tr = document.getElementById("line-template").content.firstElementChild.cloneNode(true);
            tbody.appendChild(tr);
            searchable(tr);
            return tr;
        }
        // frm_salinv after frm_pending: the line takes the pending line's product, quantity, rate, discount / packing / freight
        // %, tax and unit, its description the product's print name when empty, and the link.
        async function fillLine(tr, p, tab) {
            const opt = [...(document.getElementById("products-list") || { options: [] }).options].find(o => o.dataset.id === String(p.productId));
            tr.querySelector(".product").value = opt ? opt.value : p.product;
            tr.querySelector(".product-id").value = String(p.productId);
            tr.dataset.unit = String(p.unitId || 0);
            tr.querySelector(".qty").value = qtyText(p.quantity);
            const rate = tr.querySelector(".rate");
            if (rate) rate.value = p.rate ? String(p.rate) : "";
            tr.querySelectorAll(".entry").forEach(e => {
                const v = (p.entries || {})[e.dataset.col.toLowerCase()];
                if (v !== undefined) e.value = v ? String(v) : "";
            });
            const tax = tr.querySelector(".tax");
            if (tax && (tax.tagName !== "SELECT" || [...tax.options].some(o => o.value === String(p.taxId)))) tax.value = String(p.taxId || 0);
            setLink(tr, tab, p.link, p.status);
            await loadProduct(tr, false);
            const d = tr.querySelector(".description");
            const product = products.get(String(p.productId));
            if (d && !d.value && product) { d.value = product.printName || product.name; d.title = d.value; }
        }

        let cur = null;   // { tr, fill, tab, list, picked }
        const fail = msg => { ld.error.textContent = msg; ld.error.classList.toggle("d-none", !msg); };
        function render() {
            const f = ld.filter.value.trim().toLowerCase();
            const shown = cur.list.filter(p => !f || p.status.toLowerCase().includes(f) || p.voucherNo.toLowerCase().includes(f) || p.product.toLowerCase().includes(f));
            ld.rows.innerHTML = shown.length ? shown.map(p => `<tr data-link="${p.link}"><td><input type="${cur.fill ? "checkbox" : "radio"}" name="link-pick" class="form-check-input link-pick" value="${p.link}"`
                + `${cur.picked.has(p.link) ? " checked" : ""} aria-label="Link ${escapeHtml(p.status)} ${escapeHtml(p.product)}" /></td>`
                + `<td class="text-nowrap">${escapeHtml(p.status)}</td><td class="small">${p.date}</td><td class="small">${p.dueDate}</td><td>${escapeHtml(p.product)}</td>`
                + `<td class="text-end">${qtyText(p.quantity)}</td><td class="small">${escapeHtml(p.party)}</td><td class="small">${escapeHtml(p.costCenter)}</td><td class="small">${escapeHtml(p.warehouse)}</td></tr>`).join("")
                : `<tr><td colspan="9" class="small text-muted">No pending ${escapeHtml(cur.tab.title.toLowerCase())} lines${f ? " match the search" : ""}.</td></tr>`;
            ld.all.checked = cur.fill && shown.length > 0 && shown.every(p => cur.picked.has(p.link));
        }
        async function load() {
            fail("");
            ld.rows.innerHTML = '<tr><td colspan="9" class="small text-muted">Loading...</td></tr>';
            if (ld.tabs) ld.tabs.querySelectorAll("[data-flow]").forEach(b => {
                const on = Number(b.dataset.flow) === cur.tab.flow;
                b.classList.toggle("active", on); b.setAttribute("aria-selected", on ? "true" : "false");
            });
            const at = places(cur.tr), product = cur.tr ? lineProduct(cur.tr) : 0;
            const url = `${cfg.links.url}?flow=${cur.tab.flow}&id=${cfg.voucherId || 0}&party=${at.party}&costCenter=${at.costCenter}&warehouse=${at.warehouse}&product=${product}`;
            let data = null;
            try { const res = await fetch(url, { headers: { "Accept": "application/json" } }); if (res.ok) data = await res.json(); } catch { data = null; }
            if (!data) { cur.list = []; render(); fail("The pending lines could not be loaded."); return; }
            if (data.error) { cur.list = []; render(); fail(data.error); return; }
            // frm_pending FuncLink: what the voucher's other lines already take of a link is not pending any more.
            const column = cur.tab.column;
            tbody.querySelectorAll("tr.line").forEach(o => {
                if (o === cur.tr) return;
                const link = linkOf(o, column);
                if (!link) return;
                const p = data.find(x => x.link === link && x.productId === lineProduct(o));
                if (p) p.quantity = round(p.quantity - Math.abs(num(o.querySelector(".qty"))), 6);
            });
            cur.list = data.filter(p => p.quantity > 0);
            cur.picked = new Set(cur.list.filter(p => !cur.fill && cur.tr && linkOf(cur.tr, column) === p.link).map(p => p.link));
            render();
        }
        function open(tr) {
            const fill = !tr || !isFilled(tr);
            // Filling starts at the line clicked, else at the first empty line (frm_pending lrow: after the last line with a quantity).
            const start = tr && fill ? tr : fill ? [...tbody.querySelectorAll("tr.line")].find(isEmpty) || null : tr;
            const linked = tr ? cfg.links.columns.some(c => linkOf(tr, c)) : false;
            const tab = cfg.links.tabs.find(t => tr && linkOf(tr, t.column)) || cfg.links.tabs[0];
            cur = { tr: start, fill, tab, list: [], picked: new Set() };
            const lineNo = start ? [...tbody.querySelectorAll("tr.line")].indexOf(start) + 1 : tbody.querySelectorAll("tr.line").length + 1;
            ld.mode.textContent = fill
                ? `Tick the lines to bring in: they fill the voucher's lines from line ${lineNo}, with the pending quantity.`
                : `Line ${lineNo} (${tr.querySelector(".product").value}, quantity ${qtyText(num(tr.querySelector(".qty")))}): choose the line it comes from.`;
            ld.all.disabled = !fill;
            ld.remove.classList.toggle("d-none", fill || !linked);
            ld.filter.value = "";
            bootstrap.Modal.getOrCreateInstance(linkDialog).show();
            load();
        }

        if (ld.tabs) ld.tabs.addEventListener("click", e => {
            const b = e.target.closest("[data-flow]");
            if (!b || !cur) return;
            cur.tab = cfg.links.tabs.find(t => t.flow === Number(b.dataset.flow)) || cur.tab;
            cur.picked = new Set();
            load();
        });
        ld.filter.addEventListener("input", () => cur && render());
        ld.rows.addEventListener("change", e => {
            if (!cur || !e.target.classList.contains("link-pick")) return;
            const link = Number(e.target.value);
            if (!cur.fill) cur.picked = new Set();
            if (e.target.checked) cur.picked.add(link); else cur.picked.delete(link);
            render();
        });
        // A click anywhere on a row ticks it (frm_pending: clicking the row selects it).
        ld.rows.addEventListener("click", e => {
            const row = e.target.closest("tr[data-link]");
            if (!row || e.target.classList.contains("link-pick")) return;
            const box = row.querySelector(".link-pick");
            box.checked = cur.fill ? !box.checked : true;
            box.dispatchEvent(new Event("change", { bubbles: true }));
        });
        ld.all.addEventListener("change", () => {
            if (!cur || !cur.fill) return;
            const f = ld.filter.value.trim().toLowerCase();
            cur.list.filter(p => !f || p.status.toLowerCase().includes(f) || p.voucherNo.toLowerCase().includes(f) || p.product.toLowerCase().includes(f))
                .forEach(p => ld.all.checked ? cur.picked.add(p.link) : cur.picked.delete(p.link));
            render();
        });
        ld.remove.addEventListener("click", () => {
            if (!cur || !cur.tr) return;
            setLink(cur.tr, null, 0, "");
            bootstrap.Modal.getOrCreateInstance(linkDialog).hide();
        });
        document.getElementById("link-ok").addEventListener("click", async () => {
            if (!cur) return;
            fail("");
            const picked = cur.list.filter(p => cur.picked.has(p.link));
            if (!picked.length) { fail("Tick a line first."); return; }
            if (!cur.fill) {
                const p = picked[0], qty = Math.abs(num(cur.tr.querySelector(".qty")));
                // btn_link with "Link Cannot be Exceed the Value": "Exceed the Quantity Value".
                if (cur.tab.cannotExceed && qty > p.quantity + cur.tab.tolerance + 1e-9) {
                    fail(`Exceed the Quantity Value: ${p.status} has ${qtyText(p.quantity)} pending${cur.tab.tolerance ? ` (tolerance ${qtyText(cur.tab.tolerance)})` : ""}, this line has ${qtyText(qty)}.`);
                    return;
                }
                setLink(cur.tr, cur.tab, p.link, p.status);
            } else {
                // The first ticked line fills the line the window was opened from (one without a quantity yet), the others
                // the next empty lines, new lines added as needed.
                let tr = cur.tr, filled = [];
                for (const p of picked) {
                    if (!tr || filled.includes(tr) || (tr !== cur.tr && !isEmpty(tr))) {
                        let next = tr ? tr.nextElementSibling : null;
                        while (next && !isEmpty(next)) next = next.nextElementSibling;
                        tr = next || [...tbody.querySelectorAll("tr.line")].find(o => isEmpty(o) && !filled.includes(o)) || newLine();
                    }
                    await fillLine(tr, p, cur.tab);
                    filled.push(tr);
                }
            }
            recalc();
            bootstrap.Modal.getOrCreateInstance(linkDialog).hide();
        });
        linkDialog.addEventListener("shown.bs.modal", () => ld.filter.focus());
        linkDialog.addEventListener("hidden.bs.modal", () => { cur = null; });

        tbody.addEventListener("click", e => {
            const b = e.target.closest(".link-line");
            if (b) open(b.closest("tr.line"));
        });
        document.getElementById("link-lines").addEventListener("click", () => open(null));
    }

    if (tbody) tbody.querySelectorAll("tr.line").forEach(tr => loadProduct(tr, false));
    recalc();
    loadBills();
})();
