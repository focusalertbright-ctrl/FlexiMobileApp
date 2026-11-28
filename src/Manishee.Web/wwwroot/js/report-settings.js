// Report › Setting (frm_setting_reportform): add, move and delete the column rows of a report view, renumbered
// before saving; choosing a column fills its alias and aggregate as the desktop expects them.
(() => {
    const form = document.getElementById("report-settings-form");
    const body = document.getElementById("report-settings-rows");
    const template = document.getElementById("report-settings-template");
    if (!form || !body || !template) return;
    let dirty = false;

    // Index (the row's place) and the field names follow the rows' order.
    const renumber = () => {
        body.querySelectorAll("tr[data-row]").forEach((tr, i) => {
            tr.querySelector("[data-number]").textContent = String(i + 1);
            tr.querySelectorAll("[name^='Input.Rows[']").forEach(el => {
                el.name = el.name.replace(/^Input\.Rows\[[^\]]*\]/, `Input.Rows[${i}]`);
            });
        });
    };

    // A column chosen: the alias defaults to its name, and sum is kept for amount / quantity (Double) columns only.
    const columnChosen = select => {
        const tr = select.closest("tr");
        const option = select.selectedOptions[0];
        const dataType = option ? option.dataset.type || "" : "";
        const alias = tr.querySelector("[data-field='Alias']");
        const aggregate = tr.querySelector("[data-field='Aggregate']");
        if (alias && !alias.value.trim() && select.value) alias.value = select.value;
        if (aggregate && select.value && (!aggregate.value || (aggregate.value === "sum" && dataType !== "Double")))
            aggregate.value = dataType === "Double" ? "sum" : "max";
    };

    document.getElementById("report-settings-add")?.addEventListener("click", () => {
        body.appendChild(template.content.cloneNode(true));
        renumber();
        dirty = true;
        body.querySelector("tr[data-row]:last-child [data-field='Column']")?.focus();
    });

    body.addEventListener("click", e => {
        const button = e.target.closest("button");
        if (!button) return;
        const tr = button.closest("tr[data-row]");
        if (button.hasAttribute("data-delete")) {
            const column = tr.querySelector("[data-field='Column']").value;
            // As the desktop's right-click Delete: asked first; removed from the report when saved.
            if (column && !confirm(`You want to delete this ${column}?`)) return;
            tr.remove();
        } else if (button.dataset.move === "-1" && tr.previousElementSibling) {
            body.insertBefore(tr, tr.previousElementSibling);
        } else if (button.dataset.move === "1" && tr.nextElementSibling) {
            body.insertBefore(tr.nextElementSibling, tr);
        } else {
            return;
        }
        renumber();
        dirty = true;
        button.isConnected && button.focus();
    });

    body.addEventListener("change", e => {
        dirty = true;
        if (e.target.matches("[data-field='Column']")) columnChosen(e.target);
    });
    form.addEventListener("input", () => { dirty = true; });
    form.addEventListener("submit", () => { renumber(); dirty = false; });

    // Another view, or Close, with changes not saved: asked first.
    const leave = () => !dirty || confirm("The changes are not saved. Leave without saving?");
    const mode = document.getElementById("settings-mode");
    if (mode) {
        const current = mode.value;
        mode.addEventListener("change", () => {
            if (leave()) mode.form.submit();
            else mode.value = current;
        });
    }
    document.getElementById("report-settings-close")?.addEventListener("click", e => { if (!leave()) e.preventDefault(); });
})();
