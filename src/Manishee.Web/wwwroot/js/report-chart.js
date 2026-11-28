// Voucher report graph (summary views, shown with the toolbar's graph button): every row by value, or by quantity on inventory vouchers.
// Periods are columns in date order; masters are bars, largest first, the rest past the top 15 added up as "Others".
(function () {
    "use strict";
    const el = document.getElementById("report-chart-data"), canvas = document.getElementById("report-chart");
    if (!el || !canvas || typeof Chart === "undefined") return;
    const d = JSON.parse(el.textContent);
    const TOP = 15, blue = "#1f5fa8", green = "#2e9c5a";
    const format = (v, measure) => Number(v).toLocaleString("en-IN", measure === "quantity"
        ? { maximumFractionDigits: 3 } : { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    const box = canvas.parentElement;
    let chart = null;

    function points(measure) {
        const all = d.labels.map((label, i) => ({ label, v: d[measure][i] }));
        if (d.byPeriod) return all;
        all.sort((a, b) => b.v - a.v);
        if (all.length <= TOP + 1) return all;
        const rest = all.slice(TOP);
        return [...all.slice(0, TOP), { label: `Others (${rest.length})`, v: rest.reduce((s, p) => s + p.v, 0) }];
    }

    function draw(measure) {
        const p = points(measure), color = measure === "quantity" ? green : blue, name = measure === "quantity" ? "Quantity" : "Value";
        // Bars by master get a row each; columns by period a fixed height.
        box.style.height = d.byPeriod ? "280px" : Math.max(160, p.length * 26 + 50) + "px";
        if (chart) chart.destroy();
        const valueAxis = { beginAtZero: true, ticks: { callback: v => format(v, measure) } };
        chart = new Chart(canvas, {
            type: "bar",
            data: { labels: p.map(x => x.label), datasets: [{ label: name, data: p.map(x => x.v), backgroundColor: color, borderColor: color, maxBarThickness: 40 }] },
            options: {
                responsive: true, maintainAspectRatio: false, animation: { duration: 250 },
                indexAxis: d.byPeriod ? "x" : "y",
                plugins: { legend: { display: false }, tooltip: { callbacks: { label: c => `${name}: ${format(d.byPeriod ? c.parsed.y : c.parsed.x, measure)}` } } },
                scales: d.byPeriod ? { y: valueAxis } : { x: valueAxis, y: { ticks: { autoSkip: false } } }
            }
        });
    }

    // Export: the PDF link follows the Value / Quantity choice.
    const pdf = document.getElementById("chart-pdf");
    const setMeasure = m => {
        measure = m;
        if (pdf) { const url = new URL(pdf.href, location.href); url.searchParams.set("measure", m); pdf.href = url.pathname + url.search; }
    };

    // The Value / Quantity choice is remembered in this browser.
    let measure = "value";
    try { if (d.quantity && localStorage.getItem("manishee.reportChart") === "quantity") measure = "quantity"; } catch { }
    setMeasure(measure);
    document.querySelectorAll("input[name=chart-measure]").forEach(input => {
        input.checked = input.value === measure;
        input.addEventListener("change", () => {
            if (!input.checked) return;
            setMeasure(input.value);
            draw(input.value);
            try { localStorage.setItem("manishee.reportChart", input.value); } catch { }
        });
    });

    // Image export: the graph as on screen, on white: the company and the report above it, who printed it and when below.
    const two = n => String(n).padStart(2, "0");
    const stamp = t => `${two(t.getDate())}-${two(t.getMonth() + 1)}-${t.getFullYear()} ${two(t.getHours() % 12 || 12)}:${two(t.getMinutes())} ${t.getHours() < 12 ? "AM" : "PM"}`;
    document.getElementById("chart-png")?.addEventListener("click", () => {
        if (!chart) return;
        const scale = 2, pad = 16 * scale, head = (d.company ? 46 : 28) * scale, foot = 22 * scale;
        const out = document.createElement("canvas");
        out.width = canvas.width / (window.devicePixelRatio || 1) * scale + 2 * pad;
        out.height = canvas.height / (window.devicePixelRatio || 1) * scale + head + foot + 2 * pad;
        const ctx = out.getContext("2d");
        ctx.fillStyle = "#fff";
        ctx.fillRect(0, 0, out.width, out.height);
        ctx.fillStyle = "#212529";
        let y = pad + 14 * scale;
        if (d.company) {
            ctx.font = `700 ${15 * scale}px system-ui, sans-serif`;
            ctx.fillText(d.company, pad, y);
            y += 18 * scale;
        }
        ctx.font = `${12 * scale}px system-ui, sans-serif`;
        ctx.fillText(`${d.title} · by ${measure}`, pad, y);
        ctx.drawImage(canvas, pad, pad + head, out.width - 2 * pad, out.height - head - foot - 2 * pad);
        ctx.fillStyle = "#6c757d";
        ctx.font = `${10 * scale}px system-ui, sans-serif`;
        ctx.fillText(`Printed by ${d.user} on ${stamp(new Date())}`, pad, out.height - pad);
        const a = document.createElement("a");
        a.download = `${d.file}-${measure}.png`;
        a.href = out.toDataURL("image/png");
        a.setAttribute("data-no-processing", "");
        document.body.appendChild(a);
        a.click();
        a.remove();
    });

    // Hidden until the toolbar's graph button opens it; drawn the first time it is shown (a hidden canvas has no size).
    const card = document.getElementById("report-chart-card"), button = document.getElementById("toggle-chart");
    const sync = shown => {
        const label = shown ? "Hide graph" : "Show graph";
        button.title = label;
        button.setAttribute("aria-label", label);
        button.classList.toggle("active", shown);
    };
    card.addEventListener("shown.bs.collapse", () => { sync(true); if (!chart) draw(measure); });
    card.addEventListener("hidden.bs.collapse", () => sync(false));
    // Print at the page width (the canvas keeps its screen size otherwise).
    window.addEventListener("beforeprint", () => chart && chart.resize());
})();
