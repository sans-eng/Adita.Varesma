(function () {
    var btn = document.getElementById("themeToggle");
    if (!btn) return;

    var root = document.documentElement;
    var icon = document.getElementById("themeIcon");
    var label = document.getElementById("themeLabel");
    var sync = function () {
        var dark = root.getAttribute("data-bs-theme") === "dark";
        icon.className = dark ? "bi bi-sun" : "bi bi-moon-stars";
        label.textContent = dark ? "Mode Terang" : "Mode Gelap";
    };

    btn.addEventListener("click", function () {
        var next = root.getAttribute("data-bs-theme") === "dark" ? "light" : "dark";
        root.setAttribute("data-bs-theme", next);
        localStorage.setItem("theme", next);
        sync();
    });
    sync();
})();
