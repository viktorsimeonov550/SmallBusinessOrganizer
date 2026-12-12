// SmallBusinessOrganizer — UI behaviour (no external libraries besides Bootstrap).
(function () {
  "use strict";

  const $ = (sel, root = document) => root.querySelector(sel);
  const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));

  /* ---------- Toasts ---------- */
  $$(".toast-s").forEach((t) => {
    const close = () => { t.classList.add("is-leaving"); setTimeout(() => t.remove(), 400); };
    $(".toast-s__close", t)?.addEventListener("click", close);
    setTimeout(close, t.classList.contains("toast-s--error") ? 8000 : 5000);
  });
})();
