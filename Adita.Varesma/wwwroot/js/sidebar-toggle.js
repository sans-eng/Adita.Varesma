(function () {
    var toggle = document.getElementById("sidebarToggle");
    if (!toggle) return;

    var root = document.documentElement;
    var sync = function () {
        var collapsed = root.classList.contains("sidebar-collapsed");
        toggle.setAttribute("aria-expanded", String(!collapsed));
        toggle.setAttribute("aria-label", collapsed ? "Expand navigation" : "Collapse navigation");
    };

    toggle.addEventListener("click", function () {
        var collapsed = root.classList.toggle("sidebar-collapsed");
        localStorage.setItem("sidebar-collapsed", collapsed ? "1" : "0");
        sync();
    });
    sync();
})();
