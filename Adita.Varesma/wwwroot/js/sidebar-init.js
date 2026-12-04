// Runs in <head> (blocking) so the saved collapsed state is applied before first paint.
if (localStorage.getItem("sidebar-collapsed") === "1") document.documentElement.classList.add("sidebar-collapsed");
