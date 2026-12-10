(function () {
    var items = document.querySelectorAll("[data-user-action]");

    // Targets are not wired yet (no profile/settings/about pages or authentication).
    // Set a real href on an item to navigate; placeholder "#" links are ignored.
    items.forEach(function (item) {
        item.addEventListener("click", function (e) {
            if (item.getAttribute("href") === "#") {
                e.preventDefault();
            }
        });
    });
})();
