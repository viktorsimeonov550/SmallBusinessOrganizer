// SmallBusinessOrganizer — UI behaviour (no external libraries besides Bootstrap).
(function () {
  "use strict";

  const $ = (sel, root = document) => root.querySelector(sel);
  const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));

  /* ---------- Topbar shadow ---------- */
  const bars = $$(".topbar");
  const onScroll = () => bars.forEach((b) => b.classList.toggle("is-scrolled", window.scrollY > 8));
  window.addEventListener("scroll", onScroll, { passive: true });
  onScroll();

  /* ---------- Sidebar on mobile ---------- */
  $$("[data-toggle-nav]").forEach((b) => b.addEventListener("click", () => document.body.classList.toggle("nav-open")));
  document.addEventListener("click", (e) => {
    if (document.body.classList.contains("nav-open") && !e.target.closest(".sidebar") && !e.target.closest("[data-toggle-nav]"))
      document.body.classList.remove("nav-open");
  });

  /* ---------- Confirm before destructive actions ---------- */
  document.addEventListener("submit", (e) => {
    const message = e.target.dataset.confirm;
    if (message && !window.confirm(message)) e.preventDefault();
  });

  /* ---------- Toasts ---------- */
  $$(".toast-s").forEach((t) => {
    const close = () => { t.classList.add("is-leaving"); setTimeout(() => t.remove(), 400); };
    $(".toast-s__close", t)?.addEventListener("click", close);
    setTimeout(close, t.classList.contains("toast-s--error") ? 8000 : 5000);
  });
})();
