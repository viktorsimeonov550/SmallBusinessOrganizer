// SmallBusinessOrganizer — UI behaviour (no external libraries besides Bootstrap).
(function () {
  "use strict";

  const $ = (sel, root = document) => root.querySelector(sel);
  const $$ = (sel, root = document) => Array.from(root.querySelectorAll(sel));
  const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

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

  /* ---------- Navigation progress bar ---------- */
  const progress = $(".nav-progress");
  const startProgress = () => {
    if (!progress) return;
    progress.classList.remove("is-done");
    void progress.offsetWidth;
    progress.classList.add("is-active");
  };
  document.addEventListener("click", (e) => {
    const a = e.target.closest("a[href]");
    if (!a || a.target === "_blank" || a.hasAttribute("download") || e.ctrlKey || e.metaKey || e.shiftKey) return;
    const href = a.getAttribute("href");
    if (!href || href.startsWith("#") || href.startsWith("javascript") || a.dataset.bsToggle) return;
    if (a.origin === location.origin) startProgress();
  });
  window.addEventListener("pageshow", () => progress && progress.classList.add("is-done"));

  /* ---------- Confirm dialog for destructive actions ---------- */
  const dialog = document.createElement("div");
  dialog.className = "modal fade";
  dialog.tabIndex = -1;
  dialog.innerHTML = `<div class="modal-dialog modal-dialog-centered"><div class="modal-content">
      <div class="modal-body p-4"><h5 class="mb-2">Потвърдете действието</h5><p class="mb-0 text-muted" data-message></p></div>
      <div class="modal-footer"><button type="button" class="btn-s btn-s--ghost" data-bs-dismiss="modal">Отказ</button><button type="button" class="btn-s btn-s--danger" data-ok>Потвърди</button></div>
    </div></div>`;
  document.body.appendChild(dialog);
  const modal = new bootstrap.Modal(dialog);
  let pending = null;
  $("[data-ok]", dialog).addEventListener("click", () => {
    const form = pending;
    pending = null;
    modal.hide();
    if (form) { form.dataset.confirmed = "1"; form.requestSubmit(); }
  });
  document.addEventListener("submit", (e) => {
    const form = e.target;
    if (form.dataset.confirm && !form.dataset.confirmed) {
      e.preventDefault();
      pending = form;
      $("[data-message]", dialog).textContent = form.dataset.confirm;
      modal.show();
      return;
    }
    if (!form.checkValidity()) return;
    startProgress();
    $$("button[type=submit]", form).forEach((b) => b.classList.add("is-loading"));
  });

  /* ---------- Reveal on scroll ---------- */
  $$("[data-stagger]").forEach((parent) => {
    Array.from(parent.children).forEach((child, i) => {
      child.style.setProperty("--i", i);
      child.classList.add("reveal");
    });
  });
  $$("table[data-rows] tbody tr").forEach((tr, i) => {
    tr.style.setProperty("--i", Math.min(i, 20));
    tr.classList.add("row-in");
  });

  const animated = $$(".reveal, [data-count]");
  const activate = (el) => {
    el.classList.add("is-in");
    if (el.hasAttribute("data-count")) countUp(el);
  };
  if ("IntersectionObserver" in window && !reduceMotion) {
    const io = new IntersectionObserver((entries) => {
      entries.forEach((entry) => {
        if (!entry.isIntersecting) return;
        activate(entry.target);
        io.unobserve(entry.target);
      });
    }, { threshold: 0.12, rootMargin: "0px 0px -40px 0px" });
    animated.forEach((el) => io.observe(el));
  } else {
    animated.forEach(activate);
  }

  /* ---------- Count-up numbers ---------- */
  function countUp(el) {
    const target = parseFloat(el.dataset.count || "0");
    const fmt = new Intl.NumberFormat("bg-BG");
    if (reduceMotion) return;
    const start = performance.now();
    const tick = (now) => {
      const t = Math.min(1, (now - start) / 1200);
      el.textContent = fmt.format(Math.round(target * (1 - Math.pow(1 - t, 4))));
      if (t < 1) requestAnimationFrame(tick);
    };
    requestAnimationFrame(tick);
  }

  /* ---------- Button ripple ---------- */
  document.addEventListener("pointerdown", (e) => {
    const btn = e.target.closest(".btn-s");
    if (!btn || reduceMotion) return;
    const r = btn.getBoundingClientRect();
    const size = Math.max(r.width, r.height);
    const ripple = document.createElement("span");
    ripple.className = "ripple";
    ripple.style.width = ripple.style.height = size + "px";
    ripple.style.left = e.clientX - r.left - size / 2 + "px";
    ripple.style.top = e.clientY - r.top - size / 2 + "px";
    btn.appendChild(ripple);
    setTimeout(() => ripple.remove(), 700);
  });

  /* ---------- Tooltips for icon buttons ---------- */
  $$(".btn-s--icon[title]").forEach((el) => new bootstrap.Tooltip(el, { trigger: "hover" }));

  /* ---------- Toasts ---------- */
  $$(".toast-s").forEach((t) => {
    const close = () => { t.classList.add("is-leaving"); setTimeout(() => t.remove(), 400); };
    $(".toast-s__close", t)?.addEventListener("click", close);
    setTimeout(close, t.classList.contains("toast-s--error") ? 8000 : 5000);
  });
})();
