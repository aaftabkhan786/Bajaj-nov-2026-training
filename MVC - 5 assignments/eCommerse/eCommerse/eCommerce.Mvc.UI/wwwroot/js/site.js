document.addEventListener("DOMContentLoaded", function () {
    const header = document.getElementById("store-header");
    const menuButton = document.querySelector(".menu-button");
    const menu = document.getElementById("store-links");

    window.addEventListener("scroll", function () {
        header?.classList.toggle("scrolled", window.scrollY > 8);
    }, { passive: true });

    menuButton?.addEventListener("click", function () {
        const open = menu?.classList.toggle("open") ?? false;
        menuButton.setAttribute("aria-expanded", open ? "true" : "false");
    });

    menu?.querySelectorAll("a").forEach(function (link) {
        link.addEventListener("click", function () {
            menu.classList.remove("open");
            menuButton?.setAttribute("aria-expanded", "false");
        });
    });
});
