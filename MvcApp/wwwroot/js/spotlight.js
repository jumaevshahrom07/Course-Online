// ============================================================
// SPOTLIGHT / CURSOR-GLOW EFFECT
// ============================================================
// The effect: a soft radial light follows the mouse cursor while it
// hovers over an element with class="spotlight" — a light "torch" that
// reveals a subtle glow exactly where the cursor is, then fades out
// when the cursor leaves. This is the effect used on Linear, Stripe,
// Vercel dashboards on cards/buttons.
//
// HOW IT WORKS:
// 1. Every .spotlight element gets a ::before pseudo-element (defined in
//    site.css) that renders a radial-gradient positioned at CSS custom
//    properties --spot-x / --spot-y (in pixels, relative to the element).
// 2. On mousemove, we compute the cursor position relative to the
//    element's bounding box and write it into those two CSS variables.
// 3. The browser repaints the gradient's position — no JS-driven redraw
//    of anything else, so it's cheap even with dozens of cards on screen.
//
// PERFORMANCE: one delegated 'pointermove' listener on `document`
// instead of one listener per card (there can be 50+ course cards on a
// page), and the actual DOM write is wrapped in requestAnimationFrame so
// fast mouse movement doesn't queue more style writes than the browser
// can paint.
// ============================================================
(function () {
  let pendingEvent = null;
  let rafScheduled = false;

  const SPOTLIGHT_SELECTOR = '.spotlight, .card, .stat-card, .auth-card, .bz-card, .btn-primary, .auth-split-brand';

  function applySpotlight(event) {
    const target = event.target.closest(SPOTLIGHT_SELECTOR);
    if (!target) return;

    const rect = target.getBoundingClientRect();
    const x = event.clientX - rect.left;
    const y = event.clientY - rect.top;

    target.style.setProperty('--spot-x', `${x}px`);
    target.style.setProperty('--spot-y', `${y}px`);
    target.classList.add('spotlight-active');
  }

  document.addEventListener('pointermove', (event) => {
    pendingEvent = event;
    if (rafScheduled) return;
    rafScheduled = true;
    requestAnimationFrame(() => {
      if (pendingEvent) applySpotlight(pendingEvent);
      rafScheduled = false;
    });
  });

  // Remove the glow when the cursor leaves a spotlight element — 'pointerout'
  // bubbles, so this one delegated listener covers every card.
  document.addEventListener('pointerout', (event) => {
    const target = event.target.closest(SPOTLIGHT_SELECTOR);
    if (target && !target.contains(event.relatedTarget)) {
      target.classList.remove('spotlight-active');
    }
  });
})();
