// Processing indicator: a moving bar along the top and a "Processing..." box over the page while a save, report,
// page load or export is running. The box appears after a short delay so fast pages do not flicker; a POST locks the
// page at once so Save cannot be pressed twice. Background lookups (fetch) show the bar only, after a delay.
const Processing = (() => {
    const bar = document.createElement("div");
    bar.className = "processing-bar";
    bar.setAttribute("aria-hidden", "true");
    const overlay = document.createElement("div");
    overlay.className = "processing-overlay";
    overlay.innerHTML = '<div class="processing-box" role="status"><span class="spinner-border spinner-border-sm" aria-hidden="true"></span><span class="processing-text">Processing...</span></div>';
    document.body.append(bar, overlay);
    const text = overlay.querySelector(".processing-text");
    let pageTimer = 0, barTimer = 0, busy = 0;

    // The bar shows at once so every click gets feedback; the box only when the wait is noticeable.
    function start(message = "Processing...", lock = false) {
        clearTimeout(pageTimer);
        text.textContent = message;
        bar.classList.add("show");
        if (lock) overlay.classList.add("locked");
        pageTimer = setTimeout(() => overlay.classList.add("show", "locked"), 250);
    }
    function stop() {
        clearTimeout(pageTimer);
        overlay.classList.remove("show", "locked");
        if (busy === 0) bar.classList.remove("show");
    }
    function track(promise) {
        if (busy++ === 0) barTimer = setTimeout(() => bar.classList.add("show"), 300);
        const done = () => { if (--busy === 0) { clearTimeout(barTimer); if (!overlay.classList.contains("show")) bar.classList.remove("show"); } };
        promise.then(done, done);
        return promise;
    }

    const nativeFetch = window.fetch.bind(window);
    window.fetch = (...args) => track(nativeFetch(...args));

    // Saving and other form posts; GET forms such as report filters.
    document.addEventListener("submit", e => {
        const form = e.target;
        if (e.defaultPrevented || form.target === "_blank" || form.hasAttribute("data-no-processing")) return;
        const post = (form.getAttribute("method") || "get").toLowerCase() === "post";
        const button = e.submitter;
        const label = button?.textContent.trim().toLowerCase() ?? "";
        start(post && /save|update|suspend/.test(label) ? "Saving..." : post ? "Processing..." : "Loading...", post);
        // A spinner on the pressed button (not disabled: a disabled submitter would drop its name/value from the post).
        // The spinner takes the place of the button's own icon (Save, Suspend) while it runs.
        if (button && !button.querySelector(".spinner-border")) {
            const spin = document.createElement("span");
            spin.className = "spinner-border spinner-border-sm me-1";
            spin.setAttribute("aria-hidden", "true");
            button.querySelector(":scope > svg")?.classList.add("d-none");
            button.prepend(spin);
        }
    });

    // Page navigation through links (menus, lists, report links).
    document.addEventListener("click", e => {
        const a = e.target.closest("a[href]");
        if (!a || e.defaultPrevented || e.button !== 0 || e.ctrlKey || e.shiftKey || e.metaKey || e.altKey) return;
        if (a.hasAttribute("data-download")) { e.preventDefault(); download(a); return; }
        if ((a.target && a.target !== "_self") || a.hasAttribute("download") || a.hasAttribute("data-no-processing") || a.hasAttribute("data-bs-toggle")) return;
        const url = new URL(a.href, location.href);
        if (url.origin !== location.origin || !/^https?:$/.test(url.protocol)) return;
        if (url.pathname === location.pathname && url.search === location.search && url.hash) return;
        start("Loading...");
    });

    // Files (Excel export, attachment download): fetched here so the indicator stays until the file arrives.
    async function download(a) {
        start("Preparing file...", true);
        try {
            const res = await nativeFetch(a.href, { credentials: "same-origin" });
            if (!res.ok) throw new Error(res.statusText);
            const blob = await res.blob();
            const cd = res.headers.get("Content-Disposition") || "";
            const m = /filename\*=UTF-8''([^;]+)/i.exec(cd) || /filename="?([^";]+)"?/i.exec(cd);
            const link = document.createElement("a");
            link.href = URL.createObjectURL(blob);
            link.download = m ? decodeURIComponent(m[1]) : "download";
            document.body.append(link);
            link.click();
            link.remove();
            setTimeout(() => URL.revokeObjectURL(link.href), 10000);
        } catch {
            location.href = a.href; // let the browser show the server's response
        } finally {
            stop();
        }
    }

    // Back/forward restores the page from cache with the indicator still showing.
    window.addEventListener("pageshow", e => {
        if (!e.persisted) return;
        stop();
        document.querySelectorAll("button > .spinner-border:first-child").forEach(s => {
            s.parentElement.querySelector(":scope > svg.d-none")?.classList.remove("d-none");
            s.remove();
        });
    });

    return { start, stop, track };
})();

// Searchable dropdowns: <select data-searchable> becomes a box you type in to narrow the choices (any part of the
// name, several words). The real select stays in the form, hidden, so posting and labels work as before. Pages that
// add selects later (a new voucher line) call window.manisheeSearchable(select) on them.
let searchableCount = 0;
window.manisheeSearchable = select => {
    if (select.dataset.searchableReady) return;
    select.dataset.searchableReady = "true";
    const wrap = document.createElement("div");
    wrap.className = "searchable-select";
    const box = document.createElement("input");
    box.type = "text";
    box.className = select.className.replace(/\bform-select(-sm)?\b/g, m => m.replace("select", "control"));
    box.autocomplete = "off";
    box.setAttribute("role", "combobox");
    box.setAttribute("aria-autocomplete", "list");
    box.setAttribute("aria-expanded", "false");
    const list = document.createElement("ul");
    list.className = "dropdown-menu searchable-select-list";
    list.setAttribute("role", "listbox");
    list.id = `${select.id || `searchable-${++searchableCount}`}-list`;   // voucher line selects have no id
    box.setAttribute("aria-controls", list.id);
    // The label points at the box the user types in.
    const label = select.id && document.querySelector(`label[for="${select.id}"]`);
    if (label) { box.id = `${select.id}-search`; label.htmlFor = box.id; }
    select.hidden = true;
    select.tabIndex = -1;
    select.after(wrap);
    wrap.append(box, list);

    // data-placeholder (the voucher accounts, like the party box): the "nothing chosen" option ("0" or "") shows as an
    // empty box with that hint, is left out of the list, and emptying the box chooses it again.
    const placeholder = select.dataset.placeholder;
    const isBlank = v => placeholder !== undefined && (v === "" || v === "0");
    if (placeholder) box.placeholder = placeholder;
    // Read on every search, so options added later (a list loaded when first needed) are searched too.
    const options = () => [...select.options].filter(o => !isBlank(o.value)).map(o => ({ value: o.value, text: o.text }));
    let matches = [], active = -1;
    const selectedText = () => isBlank(select.value) ? "" : select.selectedOptions[0]?.text ?? "";
    box.value = selectedText();
    box.disabled = select.disabled;
    // A locked select (a read-only voucher column: pe-none, out of the tab order) gives a locked box.
    if (select.classList.contains("pe-none")) { box.readOnly = true; box.tabIndex = -1; }
    if (select.getAttribute("aria-label")) box.setAttribute("aria-label", select.getAttribute("aria-label"));

    const close = () => { list.classList.remove("show"); box.setAttribute("aria-expanded", "false"); box.removeAttribute("aria-activedescendant"); active = -1; };
    function setActive(i) {
        active = i;
        [...list.children].forEach((li, n) => li.firstChild?.classList?.toggle("active", n === i));
        if (i >= 0) { box.setAttribute("aria-activedescendant", `${list.id}-${i}`); list.children[i].scrollIntoView({ block: "nearest" }); }
    }
    function render(all) {
        const words = all ? [] : box.value.toLowerCase().split(/\s+/).filter(Boolean);
        matches = options().filter(o => words.every(w => o.text.toLowerCase().includes(w)));
        list.replaceChildren();
        if (matches.length === 0) {
            const li = document.createElement("li");
            li.className = "dropdown-item-text small text-muted";
            li.textContent = "No match";
            list.append(li);
        }
        matches.forEach((o, i) => {
            const li = document.createElement("li");
            li.setAttribute("role", "presentation");
            const a = document.createElement("button");
            a.type = "button";
            a.className = "dropdown-item";
            a.id = `${list.id}-${i}`;
            a.tabIndex = -1;
            a.setAttribute("role", "option");
            a.setAttribute("aria-selected", String(o.value === select.value));
            a.textContent = o.text;
            a.addEventListener("click", () => choose(o));
            li.append(a);
            list.append(li);
        });
        list.classList.add("show");
        box.setAttribute("aria-expanded", "true");
        const current = matches.findIndex(o => o.value === select.value);
        setActive(matches.length ? (all && current >= 0 ? current : 0) : -1);
    }
    function choose(o) {
        if (select.value !== o.value) { select.value = o.value; select.dispatchEvent(new Event("change", { bubbles: true })); }
        box.value = o.text;
        close();
    }

    box.addEventListener("focus", () => { box.select(); render(true); });
    box.addEventListener("click", () => { if (!list.classList.contains("show")) render(true); });
    box.addEventListener("input", () => render(false));
    box.addEventListener("keydown", e => {
        if (e.key === "ArrowDown") { e.preventDefault(); if (!list.classList.contains("show")) render(true); else if (matches.length) setActive((active + 1) % matches.length); }
        else if (e.key === "ArrowUp" && matches.length) { e.preventDefault(); setActive((active - 1 + matches.length) % matches.length); }
        else if (e.key === "Enter" && list.classList.contains("show")) { e.preventDefault(); if (active >= 0) choose(matches[active]); }
        else if (e.key === "Escape") { box.value = selectedText(); close(); }
    });
    // Leaving the box without choosing puts back the current choice.
    wrap.addEventListener("focusout", e => {
        if (wrap.contains(e.relatedTarget)) return;
        // Emptied (with a placeholder): nothing chosen, as clearing the party box does.
        const blank = placeholder !== undefined && box.value.trim() === "" && [...select.options].find(o => isBlank(o.value));
        if (blank && !isBlank(select.value)) { select.value = blank.value; select.dispatchEvent(new Event("change", { bubbles: true })); }
        // A whole name typed and left without picking from the list: that choice (as the party box takes a typed name).
        const typed = box.value.trim().toLowerCase();
        const exact = typed && options().find(o => o.text.trim().toLowerCase() === typed);
        if (exact && select.value !== exact.value) { select.value = exact.value; select.dispatchEvent(new Event("change", { bubbles: true })); }
        box.value = selectedText();
        close();
    });
    list.addEventListener("mousedown", e => e.preventDefault());
    // The page set the select's value or options itself: show its current choice in the box.
    select.addEventListener("searchable:refresh", () => { box.value = selectedText(); box.disabled = select.disabled; });
};
document.querySelectorAll("select[data-searchable]").forEach(window.manisheeSearchable);

// Submenus inside a header dropdown (Reports › Sales › ...): open on hover with a mouse, on click or tap, and with
// the arrow keys (→ / Enter opens, ← / Esc goes back). Only one submenu is open at a time.
document.querySelectorAll(".dropdown-submenu").forEach(item => {
    const toggle = item.querySelector(":scope > .submenu-toggle");
    const menu = item.querySelector(":scope > .submenu");
    if (!toggle || !menu) return;
    const open = show => {
        if (show) item.parentElement.querySelectorAll(":scope > .dropdown-submenu > .submenu.show").forEach(m => { if (m !== menu) m.parentElement.querySelector(".submenu-toggle")?.dispatchEvent(new Event("submenu:close")); });
        menu.classList.toggle("show", show);
        toggle.setAttribute("aria-expanded", String(show));
    };
    toggle.addEventListener("submenu:close", () => open(false));
    toggle.addEventListener("click", e => { e.preventDefault(); e.stopPropagation(); open(!menu.classList.contains("show")); });
    const hover = window.matchMedia("(hover: hover) and (min-width: 576px)");
    item.addEventListener("mouseenter", () => { if (hover.matches) open(true); });
    item.addEventListener("mouseleave", () => { if (hover.matches) open(false); });
    toggle.addEventListener("keydown", e => {
        if (e.key === "ArrowRight" || e.key === "Enter" || e.key === " ") {
            e.preventDefault(); e.stopPropagation();
            open(true);
            menu.querySelector(".dropdown-item")?.focus();
        }
    });
    menu.addEventListener("keydown", e => {
        const links = [...menu.querySelectorAll(":scope > li > .dropdown-item")];
        const i = links.indexOf(document.activeElement);
        if (e.key === "ArrowDown" || e.key === "ArrowUp") {
            e.preventDefault(); e.stopPropagation();
            links[(i + (e.key === "ArrowDown" ? 1 : -1) + links.length) % links.length]?.focus();
        } else if (e.key === "ArrowLeft" || e.key === "Escape") {
            e.preventDefault(); e.stopPropagation();
            open(false);
            toggle.focus();
        }
    });
    // Closing the top menu closes its submenus.
    item.closest(".dropdown")?.addEventListener("hide.bs.dropdown", () => open(false));
});

// Menu search: type part of a screen name (e.g. "sal inv") to jump to it. Ctrl+K focuses the box.
// Built from the menu links already rendered for this user, so it only offers screens they may open.
(() => {
    const box = document.getElementById("menu-search");
    const list = document.getElementById("menu-search-results");
    if (!box || !list) return;

    // Each screen with its menu path, e.g. "Reports › Sales" (submenu toggles are not screens).
    const items = [...document.querySelectorAll(".manishee-header .navbar-nav > .dropdown a.dropdown-item:not(.dropdown-toggle)")].map(a => {
        const path = [];
        for (let li = a.closest(".dropdown-submenu, .dropdown"); li; li = li.parentElement.closest(".dropdown-submenu, .dropdown"))
            path.unshift(li.querySelector(":scope > .dropdown-toggle")?.textContent.trim() ?? "");
        return { name: a.textContent.trim(), group: path.filter(Boolean).join(" › "), href: a.href };
    });
    let matches = [], active = -1;

    const close = () => { list.classList.remove("show"); box.setAttribute("aria-expanded", "false"); box.removeAttribute("aria-activedescendant"); active = -1; };

    function setActive(i) {
        active = i;
        [...list.children].forEach((li, n) => li.querySelector("a")?.classList.toggle("active", n === i));
        if (i >= 0) { box.setAttribute("aria-activedescendant", `menu-search-${i}`); list.children[i].scrollIntoView({ block: "nearest" }); }
    }

    function render() {
        const words = box.value.toLowerCase().split(/\s+/).filter(Boolean);
        list.replaceChildren();
        if (words.length === 0) { close(); return; }
        // Every word must appear in the name or menu; names that start with the first word come first.
        matches = items.filter(it => words.every(w => `${it.name} ${it.group}`.toLowerCase().includes(w)))
            .sort((a, b) => (b.name.toLowerCase().startsWith(words[0]) - a.name.toLowerCase().startsWith(words[0])) || a.name.localeCompare(b.name));
        if (matches.length === 0) {
            const li = document.createElement("li");
            li.className = "dropdown-item-text small text-muted";
            li.textContent = "No matching menu";
            list.append(li);
        }
        matches.forEach((it, i) => {
            const li = document.createElement("li");
            li.setAttribute("role", "presentation");
            const a = document.createElement("a");
            a.className = "dropdown-item d-flex justify-content-between gap-3";
            a.id = `menu-search-${i}`;
            a.href = it.href;
            a.setAttribute("role", "option");
            a.tabIndex = -1;
            const name = document.createElement("span"); name.textContent = it.name;
            const group = document.createElement("small"); group.className = "text-muted"; group.textContent = it.group;
            a.append(name, group);
            li.append(a);
            list.append(li);
        });
        list.classList.add("show");
        box.setAttribute("aria-expanded", "true");
        setActive(matches.length ? 0 : -1);
    }

    box.addEventListener("input", render);
    box.addEventListener("focus", () => { if (box.value) render(); });
    box.addEventListener("keydown", e => {
        if (e.key === "ArrowDown" && matches.length) { e.preventDefault(); setActive((active + 1) % matches.length); }
        else if (e.key === "ArrowUp" && matches.length) { e.preventDefault(); setActive((active - 1 + matches.length) % matches.length); }
        else if (e.key === "Enter" && active >= 0) { e.preventDefault(); location.href = matches[active].href; }
        else if (e.key === "Escape") { box.value = ""; close(); box.blur(); }
    });
    box.closest(".menu-search").addEventListener("focusout", e => { if (!e.currentTarget.contains(e.relatedTarget)) close(); });
    list.addEventListener("mousedown", e => e.preventDefault()); // keep focus so the click lands on the link

    document.addEventListener("keydown", e => {
        if (e.ctrlKey && !e.altKey && !e.shiftKey && !e.metaKey && (e.key === "k" || e.key === "K")) {
            e.preventDefault();
            box.focus();
            box.select();
        }
    });
})();
