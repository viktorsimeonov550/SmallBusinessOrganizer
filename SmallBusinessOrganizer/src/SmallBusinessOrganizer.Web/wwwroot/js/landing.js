// Колетия — landing page: floors, hero slider, side menu.
(function () {
  "use strict";
  const $ = (s, r = document) => r.querySelector(s);
  const $$ = (s, r = document) => Array.from(r.querySelectorAll(s));
  const body = document.body;
  const floors = $$("[data-floor]");
  const railLinks = $$("[data-floor-link]");
  const menuItems = $$("[data-menu-item]");
  const photos = $$("[data-menu-photo]");
  let current = floors[0]?.dataset.floor;

  /* ---------- Floors: entrance + which one is in view ---------- */
  function setFloor(id) {
    current = id;
    const f = floors.find((x) => x.dataset.floor === id);
    body.dataset.tone = f?.dataset.tone || "dark";
    railLinks.forEach((a) => a.classList.toggle("is-on", a.dataset.floorLink === id));
    showPhoto(id);
    slider?.setActive(id === "start");
  }
  const io = new IntersectionObserver((entries) => {
    entries.forEach((e) => {
      // replay the entrance every time a floor arrives, reset it once it is fully gone
      if (e.isIntersecting && e.intersectionRatio >= 0.2) e.target.classList.add("is-in");
      else if (!e.isIntersecting) e.target.classList.remove("is-in");
      if (e.intersectionRatio >= 0.55) setFloor(e.target.dataset.floor);
    });
  }, { threshold: [0, 0.2, 0.55] });
  floors.forEach((f) => io.observe(f));

  /* ---------- Smooth floor-to-floor travel (desktop, wheel + keys) ---------- */
  const reduce = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  const wide = window.matchMedia("(min-width: 901px) and (pointer: fine)");
  const DURATION = 1400;
  const ease = (t) => (t < 0.5 ? 4 * t * t * t : 1 - Math.pow(-2 * t + 2, 3) / 2); // easeInOutCubic: soft start, soft landing
  let travelling = false, quietUntil = 0;

  function glideTo(target) {
    const from = window.scrollY, to = target.offsetTop, dist = to - from;
    if (Math.abs(dist) < 2) return;
    travelling = true;
    const start = performance.now();
    const dur = Math.min(DURATION, 700 + Math.abs(dist) * 0.45); // short hops are quicker, long jumps stay calm
    (function step(now) {
      const t = Math.min(1, (now - start) / dur);
      window.scrollTo(0, from + dist * ease(t));
      if (t < 1) requestAnimationFrame(step);
      else { travelling = false; quietUntil = performance.now() + 450; } // swallow trackpad inertia
    })(start);
  }
  function indexNow() {
    const y = window.scrollY + window.innerHeight / 2;
    return Math.max(0, floors.findIndex((f) => y >= f.offsetTop && y < f.offsetTop + f.offsetHeight));
  }
  function go(delta) {
    const next = floors[Math.min(floors.length - 1, Math.max(0, indexNow() + delta))];
    if (next) glideTo(next);
  }

  if (!reduce) {
    const enable = () => document.documentElement.classList.toggle("lx-glide", wide.matches);
    enable();
    wide.addEventListener("change", enable);

    window.addEventListener("wheel", (e) => {
      if (!wide.matches || body.classList.contains("menu-open") || e.ctrlKey) return;
      if (Math.abs(e.deltaX) > Math.abs(e.deltaY)) return;
      e.preventDefault();
      const now = performance.now();
      if (travelling || now < quietUntil) {
        if (!travelling) quietUntil = now + 220; // inertia keeps streaming: wait for a real pause
        return;
      }
      if (Math.abs(e.deltaY) < 4) return;
      go(e.deltaY > 0 ? 1 : -1);
    }, { passive: false });

    document.addEventListener("keydown", (e) => {
      if (!wide.matches || body.classList.contains("menu-open") || e.target.closest("input, textarea, select, button")) return;
      const map = { ArrowDown: 1, PageDown: 1, " ": 1, ArrowUp: -1, PageUp: -1 };
      if (e.key in map) { e.preventDefault(); if (!travelling) go(e.shiftKey && e.key === " " ? -1 : map[e.key]); }
      if (e.key === "Home") { e.preventDefault(); glideTo(floors[0]); }
      if (e.key === "End") { e.preventDefault(); glideTo(floors[floors.length - 1]); }
    });

    // in-page links (floor rail, "scroll" cue) glide too
    document.addEventListener("click", (e) => {
      const a = e.target.closest('a[href^="#"]');
      const target = a && document.getElementById(a.getAttribute("href").slice(1));
      if (!target || !target.hasAttribute("data-floor")) return;
      e.preventDefault();
      glideTo(target);
    });
  }

  /* ---------- Hero slider ---------- */
  const slider = (function () {
    const root = $("[data-slider]");
    if (!root) return null;
    const slides = $$("[data-slide]", root);
    const bars = $$("[data-goto]", root);
    const ms = +root.dataset.interval || 6500;
    root.style.setProperty("--dur", ms + "ms");
    let i = 0, timer = null, active = true, hover = false;

    function show(n) {
      const prev = i;
      i = (n + slides.length) % slides.length;
      slides.forEach((s, k) => {
        s.classList.toggle("is-on", k === i);
        s.classList.toggle("is-prev", k === prev && k !== i);
        s.setAttribute("aria-hidden", k === i ? "false" : "true");
      });
      bars.forEach((b, k) => {
        b.classList.remove("is-on");
        b.classList.toggle("is-done", k < i);
      });
      void root.offsetWidth; // restart the bar animation
      bars[i]?.classList.add("is-on");
      schedule();
    }
    function schedule() {
      clearTimeout(timer);
      const run = active && !hover && !document.hidden;
      root.classList.toggle("is-paused", !run);
      if (run) timer = setTimeout(() => show(i + 1), ms);
    }
    $("[data-next]", root)?.addEventListener("click", () => show(i + 1));
    $("[data-prev]", root)?.addEventListener("click", () => show(i - 1));
    bars.forEach((b) => b.addEventListener("click", () => show(+b.dataset.goto)));
    root.addEventListener("mouseenter", () => { hover = true; schedule(); });
    root.addEventListener("mouseleave", () => { hover = false; schedule(); });
    document.addEventListener("visibilitychange", schedule);
    document.addEventListener("keydown", (e) => {
      if (!active || body.classList.contains("menu-open") || e.target.closest("input, textarea")) return;
      if (e.key === "ArrowRight") show(i + 1);
      if (e.key === "ArrowLeft") show(i - 1);
    });
    show(0);
    return { setActive(v) { if (active !== v) { active = v; schedule(); } } };
  })();

  /* ---------- Side menu ---------- */
  const menu = $("#lxMenu");
  const opener = $("[data-menu-open]");
  function showPhoto(id) { photos.forEach((p) => p.classList.toggle("is-on", p.dataset.menuPhoto === id)); }
  function openMenu() {
    menu.classList.add("is-open");
    menu.setAttribute("aria-hidden", "false");
    opener.setAttribute("aria-expanded", "true");
    body.classList.add("menu-open");
    showPhoto(current);
    setTimeout(() => $(".lx-menu__list a", menu)?.focus(), 350);
  }
  function closeMenu() {
    menu.classList.remove("is-open");
    menu.setAttribute("aria-hidden", "true");
    opener.setAttribute("aria-expanded", "false");
    body.classList.remove("menu-open");
    opener.focus();
  }
  opener?.addEventListener("click", openMenu);
  $$("[data-menu-close]", menu).forEach((b) => b.addEventListener("click", closeMenu));
  document.addEventListener("keydown", (e) => { if (e.key === "Escape" && menu.classList.contains("is-open")) closeMenu(); });
  menuItems.forEach((a) => {
    a.addEventListener("mouseenter", () => showPhoto(a.dataset.menuItem));
    a.addEventListener("focus", () => showPhoto(a.dataset.menuItem));
    a.addEventListener("click", closeMenu);
  });

  setFloor(current);
})();
