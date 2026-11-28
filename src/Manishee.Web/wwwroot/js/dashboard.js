// Dashboard charts (desktop Form1: invoice chart and sales vs purchase chart, type from fl_chartsettings).
(function () {
    "use strict";
    const el = document.getElementById("dashboard-data");
    if (!el || typeof Chart === "undefined") return;
    const d = JSON.parse(el.textContent);
    const blue = "#1f5fa8", orange = "#e07b24";
    const palette = ["#1f5fa8", "#e07b24", "#2e9c5a", "#c0392b", "#8e44ad", "#16a085", "#d4ac0d", "#5d6d7e", "#a04000", "#1abc9c", "#7d3c98", "#2874a6"];
    const money = v => Number(v).toLocaleString("en-IN", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    // A colour see-through, for filled areas and the radar.
    const alpha = (hex, a) => hex + Math.round(a * 255).toString(16).padStart(2, "0");
    // A colour darker (f < 1) or lighter (f > 1, towards white), for the 3D faces.
    const shade = (hex, f) => {
        const n = parseInt(String(hex).slice(1, 7), 16);
        const c = [n >> 16, (n >> 8) & 255, n & 255].map(v => Math.round(f < 1 ? v * f : v + (255 - v) * (f - 1)));
        return `rgb(${c.join(",")})`;
    };
    const polygon = (ctx, points) => {
        ctx.beginPath();
        points.forEach(([x, y], i) => i ? ctx.lineTo(x, y) : ctx.moveTo(x, y));
        ctx.closePath();
        ctx.fill();
    };

    // ---- 3D look (Chart.js has none): drawn behind the chart's own bars and slices.
    // Columns / bars: a lighter top face and a darker side face receding up and to the right.
    const bar3d = {
        id: "bar3d",
        beforeDatasetsDraw(chart) {
            const ctx = chart.ctx, horizontal = chart.options.indexAxis === "y";
            chart.data.datasets.forEach((ds, di) => {
                const meta = chart.getDatasetMeta(di);
                if (meta.hidden) return;
                const color = typeof ds.backgroundColor === "string" ? ds.backgroundColor : blue;
                meta.data.forEach(bar => {
                    const { x, y, base, width, height } = bar.getProps(["x", "y", "base", "width", "height"]);
                    ctx.save();
                    if (!horizontal) {
                        const l = x - width / 2, r = x + width / 2, top = Math.min(y, base), bottom = Math.max(y, base);
                        const d = Math.min(14, width * 0.45);
                        ctx.fillStyle = shade(color, 0.62);
                        polygon(ctx, [[r, top], [r + d, top - d], [r + d, bottom - d], [r, bottom]]);
                        ctx.fillStyle = shade(color, 1.35);
                        polygon(ctx, [[l, top], [l + d, top - d], [r + d, top - d], [r, top]]);
                    } else {
                        const t = y - height / 2, b = y + height / 2, left = Math.min(x, base), right = Math.max(x, base);
                        const d = Math.min(14, height * 0.45);
                        ctx.fillStyle = shade(color, 1.35);
                        polygon(ctx, [[left, t], [left + d, t - d], [right + d, t - d], [right, t]]);
                        ctx.fillStyle = shade(color, 0.62);
                        polygon(ctx, [[right, t], [right + d, t - d], [right + d, b - d], [right, b]]);
                    }
                    ctx.restore();
                });
            });
        }
    };

    // Pie / doughnut: tilted (drawn squashed to an oval) with a darker edge below, like a thick disc. The pointer
    // position is un-squashed so hovering finds the right slice.
    const TILT = 0.6, DEPTH = 18;
    const pie3d = {
        id: "pie3d",
        beforeDatasetsDraw(chart) {
            const meta = chart.getDatasetMeta(0);
            if (!meta.data.length) return;
            const ctx = chart.ctx, { x: cx, y: cy } = meta.data[0].getProps(["x", "y"]);
            const colors = chart.data.datasets[0].backgroundColor;
            ctx.save();
            ctx.translate(cx, cy);
            ctx.scale(1, TILT);
            ctx.translate(-cx, -cy);
            for (let k = DEPTH / TILT; k > 0; k -= 1) {
                meta.data.forEach((arc, i) => {
                    const { startAngle, endAngle, innerRadius, outerRadius } = arc.getProps(["startAngle", "endAngle", "innerRadius", "outerRadius"]);
                    ctx.beginPath();
                    ctx.arc(cx, cy + k, outerRadius, startAngle, endAngle);
                    if (innerRadius > 0) ctx.arc(cx, cy + k, innerRadius, endAngle, startAngle, true);
                    else ctx.lineTo(cx, cy + k);
                    ctx.closePath();
                    ctx.fillStyle = shade(colors[i % colors.length], 0.68);
                    ctx.fill();
                });
            }
            // The squash stays on while the chart draws its slices; afterDatasetsDraw takes it off.
        },
        afterDatasetsDraw(chart) {
            if (chart.getDatasetMeta(0).data.length) chart.ctx.restore();
        },
        beforeEvent(chart, args) {
            const e = args.event, meta = chart.getDatasetMeta(0), area = chart.chartArea;
            if (!meta.data.length || e.x < area.left || e.x > area.right || e.y < area.top || e.y > area.bottom) return;
            const cy = meta.data[0].getProps(["y"]).y;
            e.y = cy + (e.y - cy) / TILT;
        }
    };

    // Desktop chart types (.NET SeriesChartType names) -> Chart.js:
    //   Column / StackedColumn = vertical bars, Bar / StackedBar = horizontal bars, Line (straight) / Spline (smooth) /
    //   StepLine / Point (markers only), Area / SplineArea / StackedArea = filled lines, Pie / Doughnut, Radar.
    // threeD: draw column / bar / pie / doughnut types with depth (the others stay flat).
    function config(type, labels, datasets, threeD) {
        const c = flatConfig(type, labels, datasets);
        if (!threeD) return c;
        if (type === "Pie" || type === "Doughnut")
            return { ...c, plugins: [pie3d] };
        if (["Column", "StackedColumn", "Bar", "StackedBar"].includes(type))
            return { ...c, plugins: [bar3d], options: { ...c.options, layout: { padding: { top: 16, right: 16 } } } };
        return c;
    }

    function flatConfig(type, labels, datasets) {
        const base = {
            responsive: true, maintainAspectRatio: false,
            plugins: { legend: { display: datasets.length > 1 || type === "Pie" || type === "Doughnut" }, tooltip: { callbacks: { label: c => `${c.dataset.label || c.label}: ${money(c.parsed.y ?? c.parsed.x ?? c.parsed.r ?? c.parsed)}` } } }
        };

        if (type === "Pie" || type === "Doughnut") {
            // A slice for every month (and series): the desktop labels pie slices "Invoice <month>" / "Purchase <month>".
            const slices = [], values = [];
            datasets.forEach(ds => labels.forEach((l, i) => { if (ds.data[i]) { slices.push(datasets.length > 1 ? `${ds.label} ${l}` : l); values.push(ds.data[i]); } }));
            return {
                type: type === "Pie" ? "pie" : "doughnut",
                data: { labels: slices, datasets: [{ data: values, backgroundColor: slices.map((_, i) => palette[i % palette.length]) }] },
                // Up to 24 slices: the legend at the side, so the pie keeps its size.
                options: { ...base, plugins: { ...base.plugins, legend: { display: true, position: "right", labels: { boxWidth: 12, font: { size: 11 } } }, tooltip: { callbacks: { label: c => `${c.label}: ${money(c.parsed)}` } } } }
            };
        }

        if (type === "Radar") {
            return {
                type: "radar",
                data: { labels, datasets: datasets.map(ds => ({ ...ds, backgroundColor: alpha(ds.borderColor, 0.2), pointRadius: 3, fill: true })) },
                options: { ...base, scales: { r: { beginAtZero: true, ticks: { callback: v => money(v), backdropColor: "transparent" } } } }
            };
        }

        const horizontal = type === "Bar" || type === "StackedBar";
        const stacked = type.startsWith("Stacked");
        const bars = ["Column", "StackedColumn", "Bar", "StackedBar"].includes(type);
        const filled = ["Area", "SplineArea", "StackedArea"].includes(type);
        const smooth = type === "Spline" || type === "SplineArea";
        const sets = datasets.map((ds, i) => ({
            ...ds,
            backgroundColor: filled ? alpha(ds.borderColor, 0.25) : ds.backgroundColor,
            showLine: type !== "Point",
            pointRadius: type === "Point" ? 5 : filled ? 2 : 3,
            tension: smooth ? 0.4 : 0,
            stepped: type === "StepLine" ? "middle" : false,
            // Stacked areas fill down to the series below; single areas to the axis.
            fill: filled ? (type === "StackedArea" && i > 0 ? "-1" : "origin") : false
        }));
        const valueAxis = { beginAtZero: true, stacked, ticks: { callback: v => money(v) } };
        const categoryAxis = { stacked };
        return {
            type: bars ? "bar" : "line",
            data: { labels, datasets: sets },
            options: {
                ...base,
                indexAxis: horizontal ? "y" : "x",
                interaction: { mode: "index", intersect: false },
                scales: horizontal ? { x: valueAxis, y: categoryAxis } : { x: categoryAxis, y: valueAxis }
            }
        };
    }

    const sales = document.getElementById("chart-sales");
    if (sales) new Chart(sales, config(d.salesType, d.labels, [{ label: "Invoice", data: d.sales, backgroundColor: blue, borderColor: blue }], d.sales3D));
    const salpur = document.getElementById("chart-salpur");
    if (salpur) new Chart(salpur, config(d.salesPurchaseType, d.labels, [
        { label: "Invoice", data: d.sales, backgroundColor: blue, borderColor: blue },
        { label: "Purchase", data: d.purchase, backgroundColor: orange, borderColor: orange }
    ], d.salesPurchase3D));
})();
