(function () {
    var dataEl = document.getElementById("dashboardData");
    if (!dataEl || !window.Chart) return;

    var data = JSON.parse(dataEl.textContent);
    var root = document.documentElement;
    var rupiah = new Intl.NumberFormat("id-ID", { style: "currency", currency: "IDR", maximumFractionDigits: 0 });
    var number = new Intl.NumberFormat("id-ID");
    var compact = new Intl.NumberFormat("id-ID", { notation: "compact", maximumFractionDigits: 1 });
    var palette = ["#0f6cbd", "#107c10", "#bc4b09", "#8764b8", "#00b7c3", "#c239b3"];
    var charts = [];

    var cssVar = function (name) {
        return getComputedStyle(root).getPropertyValue(name).trim();
    };

    var themeColors = function () {
        return { text: cssVar("--fl-text-secondary"), grid: cssVar("--fl-stroke"), surface: cssVar("--fl-bg") };
    };

    var baseOptions = function (colors) {
        return {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { display: false } }
        };
    };

    var axes = function (colors, formatTick) {
        return {
            x: { grid: { display: false }, ticks: { color: colors.text } },
            y: { beginAtZero: true, grid: { color: colors.grid }, ticks: { color: colors.text, callback: formatTick } }
        };
    };

    var register = function (canvasId, config) {
        var canvas = document.getElementById(canvasId);
        if (!canvas) return;
        charts.push(new Chart(canvas, config));
    };

    var lineChart = function (canvasId, label, values, color) {
        var colors = themeColors();
        var options = baseOptions(colors);
        options.interaction = { mode: "index", intersect: false };
        options.plugins.tooltip = {
            callbacks: { label: function (ctx) { return ctx.dataset.label + ": " + rupiah.format(ctx.parsed.y); } }
        };
        options.scales = axes(colors, function (v) { return "Rp " + compact.format(v); });

        register(canvasId, {
            type: "line",
            data: {
                labels: data.labels,
                datasets: [{
                    label: label,
                    data: values,
                    borderColor: color,
                    backgroundColor: color + "22",
                    borderWidth: 2,
                    fill: true,
                    tension: 0.35,
                    pointRadius: 3,
                    pointHoverRadius: 5,
                    pointBackgroundColor: color
                }]
            },
            options: options
        });
    };

    var ageChart = function () {
        var colors = themeColors();
        var options = baseOptions(colors);
        options.plugins.legend = { display: true, position: "bottom", labels: { color: colors.text, boxWidth: 12 } };
        options.plugins.tooltip = {
            callbacks: { label: function (ctx) { return ctx.dataset.label + ": " + number.format(ctx.parsed.y) + " orang"; } }
        };
        options.scales = axes(colors, function (v) { return number.format(v); });

        register("ageChart", {
            type: "bar",
            data: {
                labels: data.age.labels,
                datasets: [
                    { label: "Laki-laki", data: data.age.male, backgroundColor: "#0f6cbd", borderRadius: 3 },
                    { label: "Perempuan", data: data.age.female, backgroundColor: "#c239b3", borderRadius: 3 }
                ]
            },
            options: options
        });
    };

    var doughnutChart = function (canvasId, series, formatValue, colorsOverride) {
        var colors = themeColors();
        var options = baseOptions(colors);
        options.cutout = "62%";
        options.plugins.legend = { display: true, position: "bottom", labels: { color: colors.text, boxWidth: 12 } };
        options.plugins.tooltip = {
            callbacks: { label: function (ctx) { return ctx.label + ": " + formatValue(ctx.parsed); } }
        };

        register(canvasId, {
            type: "doughnut",
            data: {
                labels: series.labels,
                datasets: [{
                    data: series.values,
                    backgroundColor: colorsOverride || palette,
                    borderColor: colors.surface,
                    borderWidth: 2
                }]
            },
            options: options
        });
    };

    lineChart("cashBalanceChart", "Saldo kas", data.balance, "#0f6cbd");
    lineChart("incomeChart", "Uang masuk", data.income, "#107c10");
    ageChart();
    doughnutChart("expenseChart", data.expense, function (v) { return rupiah.format(v); });
    doughnutChart("complaintChart", data.complaint, function (v) { return v + " pengaduan"; }, ["#107c10", "#bc4b09", "#0f6cbd"]);

    // Colors are read from CSS variables, so refresh them when the theme changes.
    new MutationObserver(function () {
        var colors = themeColors();
        charts.forEach(function (chart) {
            var opts = chart.options;
            if (opts.scales && opts.scales.x) {
                opts.scales.x.ticks.color = colors.text;
                opts.scales.y.ticks.color = colors.text;
                opts.scales.y.grid.color = colors.grid;
            }
            if (opts.plugins.legend && opts.plugins.legend.labels) {
                opts.plugins.legend.labels.color = colors.text;
            }
            if (chart.config.type === "doughnut") {
                chart.data.datasets[0].borderColor = colors.surface;
            }
            chart.update();
        });
    }).observe(root, { attributes: true, attributeFilter: ["data-bs-theme"] });
})();
