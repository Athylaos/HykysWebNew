// Mobile menu. Event delegation keeps it working after Blazor enhanced navigation.
(() => {
    const header = () => document.querySelector("[data-nav]");
    const toggle = () => document.querySelector("[data-nav-toggle]");
    const isOpen = () => header()?.hasAttribute("data-open") ?? false;

    function setOpen(open, returnFocus) {
        const h = header(), t = toggle();
        if (!h || !t) return;
        h.toggleAttribute("data-open", open);
        t.setAttribute("aria-expanded", String(open));
        if (open) h.querySelector(".nav-links a")?.focus();
        else if (returnFocus) t.focus();
    }

    document.addEventListener("click", (e) => {
        if (e.target.closest("[data-nav-toggle]")) { setOpen(!isOpen()); return; }
        if (!isOpen()) return;
        if (e.target.closest(".nav-links a") || !e.target.closest("[data-nav]")) setOpen(false);
    });

    document.addEventListener("keydown", (e) => {
        if (e.key === "Escape" && isOpen()) setOpen(false, true);
    });

    matchMedia("(min-width: 721px)").addEventListener("change", (m) => { if (m.matches) setOpen(false); });
})();
