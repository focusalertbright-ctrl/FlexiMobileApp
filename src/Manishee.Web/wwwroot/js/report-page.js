// The report pages (voucher reports, receivables / payables ageing): printed time, period presets, the hideable
// filter panel and double-click drill-down. Element ids are shared by those views.
(() => {
    // Printed copy: the time it is printed, not when the page was opened.
    window.addEventListener("beforeprint", () => {
        const at = document.getElementById("printed-at");
        if (!at) return;
        const t = new Date(), two = n => String(n).padStart(2, "0");
        at.textContent = `${two(t.getDate())}-${two(t.getMonth() + 1)}-${t.getFullYear()} ${two(t.getHours() % 12 || 12)}:${two(t.getMinutes())} ${t.getHours() < 12 ? "AM" : "PM"}`;
    });
    // Period presets (the desktop's rules): today's date is this computer's; weeks run Sunday to Saturday,
    // quarters and years are calendar ones, the financial years and "As on date" count from the year logged into.
    const rangeSelect = document.getElementById("filter-range");
    const fromInput = document.getElementById("filter-from"), toInput = document.getElementById("filter-to");
    if (rangeSelect && fromInput && toInput) {
        const iso = d => `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, "0")}-${String(d.getDate()).padStart(2, "0")}`;
        const period = key => {
            const now = new Date(), y = now.getFullYear(), m = now.getMonth(), today = new Date(y, m, now.getDate());
            const day = n => new Date(y, m, now.getDate() + n);
            const fy = Number(rangeSelect.dataset.yearStart.slice(0, 4));
            const q = m - m % 3;
            switch (key) {
                case "asOn": return [new Date(fy, 3, 1), today];
                case "month": return [new Date(y, m, 1), new Date(y, m + 1, 0)];
                case "prevMonth": return [new Date(y, m - 1, 1), new Date(y, m, 0)];
                case "week": return [day(-now.getDay()), day(6 - now.getDay())];
                case "prevWeek": return [day(-now.getDay() - 7), day(-now.getDay() - 1)];
                case "today": return [today, today];
                case "yesterday": return [day(-1), day(-1)];
                case "year": return [new Date(y, 0, 1), new Date(y, 11, 31)];
                case "prevYear": return [new Date(y - 1, 0, 1), new Date(y - 1, 11, 31)];
                case "fy": return [new Date(fy, 3, 1), new Date(fy + 1, 2, 31)];
                case "prevFy": return [new Date(fy - 1, 3, 1), new Date(fy, 2, 31)];
                case "quarter": return [new Date(y, q, 1), new Date(y, q + 3, 0)];
                case "prevQuarter": return [new Date(y, q - 3, 1), new Date(y, q, 0)];
                default: return null;
            }
        };
        rangeSelect.addEventListener("change", () => {
            const dates = period(rangeSelect.value);
            if (dates) [fromInput.value, toInput.value] = dates.map(iso);
        });
        // Typing a date of one's own makes it a date range.
        [fromInput, toInput].forEach(i => i.addEventListener("change", () => rangeSelect.value = "range"));
    }
    // Drill-down: double-click a row (or Enter on it) opens its next view or the voucher.
    const table = document.getElementById("report");
    if (table) {
        const open = tr => { if (tr?.dataset.href) { Processing.start("Loading..."); location.href = tr.dataset.href; } };
        table.addEventListener("dblclick", e => { if (!e.target.closest("a")) open(e.target.closest("tr.drill-row")); });
        table.addEventListener("keydown", e => { if (e.key === "Enter" && e.target.matches("tr.drill-row")) { e.preventDefault(); open(e.target); } });
    }
    // Filter panel: hideable so the report grid gets the height; the choice is remembered in this browser.
    const panel = document.getElementById("report-filters");
    const button = document.getElementById("toggle-filters");
    if (panel && button) {
        const sync = hidden => {
            const label = hidden ? "Show filters" : "Hide filters";
            button.title = label;
            button.setAttribute("aria-label", label);
            button.classList.toggle("active", hidden);
            button.setAttribute("aria-expanded", String(!hidden));
            document.body.classList.toggle("report-filters-hidden", hidden);
            try { localStorage.setItem("manishee.reportFilters", hidden ? "hidden" : "shown"); } catch { }
        };
        sync(!panel.classList.contains("show"));
        panel.addEventListener("hidden.bs.collapse", () => sync(true));
        panel.addEventListener("show.bs.collapse", () => sync(false));
    }
})();
