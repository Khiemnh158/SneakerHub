(() => {
  const q = (s, r = document) => r.querySelector(s);
  const qa = (s, r = document) => [...r.querySelectorAll(s)];

  const header = q('.site-header');
  const syncHeader = () => header?.classList.toggle('scrolled', window.scrollY > 18);
  syncHeader();
  window.addEventListener('scroll', syncHeader, { passive: true });

  qa('.mega-parent').forEach(item => {
    let timer;
    const open = () => {
      clearTimeout(timer);
      item.classList.add('mega-open');
      document.body.classList.add('mega-active');
    };
    const close = () => {
      timer = setTimeout(() => {
        item.classList.remove('mega-open');
        if (!q('.mega-parent.mega-open')) document.body.classList.remove('mega-active');
      }, 90);
    };
    item.addEventListener('mouseenter', open);
    item.addEventListener('mouseleave', close);
    item.addEventListener('focusin', open);
    item.addEventListener('focusout', close);
  });

  const visual = q('.hero-v2__visual');
  if (visual && !window.matchMedia('(prefers-reduced-motion: reduce)').matches) {
    visual.addEventListener('pointermove', e => {
      const r = visual.getBoundingClientRect();
      const x = (e.clientX - r.left) / r.width - .5;
      const y = (e.clientY - r.top) / r.height - .5;
      visual.style.setProperty('--mx', `${x * 12}px`);
      visual.style.setProperty('--my', `${y * 8}px`);
    });
    visual.addEventListener('pointerleave', () => {
      visual.style.setProperty('--mx', '0px');
      visual.style.setProperty('--my', '0px');
    });
  }

  qa('.product-rail--premium').forEach(rail => {
    rail.addEventListener('wheel', e => {
      if (Math.abs(e.deltaY) <= Math.abs(e.deltaX)) return;
      const atStart = rail.scrollLeft <= 0 && e.deltaY < 0;
      const atEnd = Math.ceil(rail.scrollLeft + rail.clientWidth) >= rail.scrollWidth && e.deltaY > 0;
      if (atStart || atEnd) return;
      e.preventDefault();
      rail.scrollLeft += e.deltaY * .85;
    }, { passive: false });
  });

  const layout = q('.shop-layout--premium');
  const filterToggle = q('[data-filter-toggle]');
  const closeFilter = () => {
    layout?.classList.remove('filter-open');
    document.body.classList.remove('filter-lock');
  };
  filterToggle?.addEventListener('click', () => setTimeout(() => {
    if (layout?.classList.contains('filter-open')) document.body.classList.add('filter-lock');
  }, 0));
  qa('[data-filter-close]').forEach(el => el.addEventListener('click', closeFilter));

  const mobileMenu = q('[data-mobile-menu]');
  const mobileToggle = q('[data-mobile-menu-toggle]');
  const setMobileMenu = open => {
    if (!open && mobileMenu?.contains(document.activeElement)) mobileToggle?.focus({ preventScroll: true });
    document.body.classList.toggle('mobile-menu-open', open);
    mobileToggle?.setAttribute('aria-expanded', open ? 'true' : 'false');
    mobileMenu?.setAttribute('aria-hidden', open ? 'false' : 'true');
    if (mobileMenu) mobileMenu.inert = !open;
    if (open) q('[data-mobile-menu-close]', mobileMenu)?.focus({ preventScroll: true });
  };
  setMobileMenu(false);
  mobileToggle?.addEventListener('click', () => setMobileMenu(!document.body.classList.contains('mobile-menu-open')));
  qa('[data-mobile-menu-close]').forEach(el => el.addEventListener('click', () => setMobileMenu(false)));
  qa('.mobile-menu a').forEach(a => a.addEventListener('click', () => setMobileMenu(false)));

  document.addEventListener('keydown', e => {
    if (e.key === 'Tab' && document.body.classList.contains('mobile-menu-open')) {
      const focusable = qa('a[href],button,input', mobileMenu).filter(el => !el.disabled && el.getClientRects().length);
      const first = focusable[0], last = focusable.at(-1);
      if (e.shiftKey && document.activeElement === first) { e.preventDefault(); last?.focus(); }
      else if (!e.shiftKey && document.activeElement === last) { e.preventDefault(); first?.focus(); }
    }
    if (e.key !== 'Escape') return;
    closeFilter();
    setMobileMenu(false);
  });

  let lastScrollY = window.scrollY;
  window.addEventListener('scroll', () => {
    if (!header || window.innerWidth > 980 || document.body.classList.contains('mobile-menu-open')) return;
    const current = window.scrollY;
    header.classList.toggle('header-hidden', current > lastScrollY && current > 130);
    if (current < 40) header.classList.remove('header-hidden');
    lastScrollY = current;
  }, { passive: true });
})();
