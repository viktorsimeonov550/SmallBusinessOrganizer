// Колетия — landing page: floors that glide into each other.
(function () {
  "use strict";
  const $ = (s, r = document) => r.querySelector(s);
  const $$ = (s, r = document) => Array.from(r.querySelectorAll(s));
  const body = document.body;
  const floors = $$("[data-floor]");
  const railLinks = $$("[data-floor-link]");
  let current = floors[0]?.dataset.floor;

  /* ---------- Floors: entrance + which one is in view ---------- */
  function setFloor(id) {
    current = id;
    const f = floors.find((x) => x.dataset.floor === id);
    body.dataset.tone = f?.dataset.tone || "dark";
    railLinks.forEach((a) => a.classList.toggle("is-on", a.dataset.floorLink === id));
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
      if (!wide.matches || e.ctrlKey) return;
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
      if (!wide.matches || e.target.closest("input, textarea, select, button")) return;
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

  setFloor(current);
})();
