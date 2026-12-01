(() => {
  'use strict';
  const $ = selector => document.querySelector(selector);
  const all = selector => [...document.querySelectorAll(selector)];
  const systemTheme = matchMedia('(prefers-color-scheme: dark)');
  let themePreference;
  try { themePreference = localStorage.getItem('sneakerhub-theme'); } catch { }
  function applyTheme(theme) {
    const dark = theme === 'dark';
    document.documentElement.dataset.theme = dark ? 'dark' : 'light';
    document.documentElement.style.colorScheme = dark ? 'dark' : 'light';
    all('[data-theme-toggle]').forEach(button => {
      const label = dark ? 'Chuyển sang chế độ sáng' : 'Chuyển sang chế độ tối';
      button.setAttribute('aria-label', label);
      button.setAttribute('aria-pressed', String(dark));
      button.title = label;
    });
    $('meta[name="theme-color"]')?.setAttribute('content', dark ? '#171d16' : '#fafbf8');
  }
  all('[data-theme-toggle]').forEach(button => button.addEventListener('click', () => {
    themePreference = document.documentElement.dataset.theme === 'dark' ? 'light' : 'dark';
    try { localStorage.setItem('sneakerhub-theme', themePreference); } catch { }
    applyTheme(themePreference);
  }));
  systemTheme.addEventListener('change', event => {
    if (themePreference !== 'dark' && themePreference !== 'light') applyTheme(event.matches ? 'dark' : 'light');
  });
  window.addEventListener('storage', event => {
    if (event.key !== 'sneakerhub-theme') return;
    themePreference = event.newValue;
    applyTheme(themePreference === 'dark' || (themePreference !== 'light' && systemTheme.matches) ? 'dark' : 'light');
  });
  applyTheme(document.documentElement.dataset.theme || 'light');
  const reduced = matchMedia('(prefers-reduced-motion: reduce)');
  const shoes = all('[data-stage-shoe]');
  let current = 0, paused = reduced.matches, stageVisible = true, timer, captionAnimation, intent = 0;
  function schedule() {
    clearTimeout(timer);
    if (shoes.length > 1 && !paused && !document.hidden && stageVisible)
      timer = setTimeout(() => select(current + 1), 6000);
  }
  function select(index, animate = true) {
    if (!shoes.length) return;
    current = (index + shoes.length) % shoes.length;
    const product = shoes[current].dataset;
    shoes.forEach((shoe, i) => {
      const offset = (i - current + shoes.length) % shoes.length;
      shoe.dataset.position = offset === 0 ? 'center' : offset === 1 ? 'right' : 'left';
      shoe.querySelector('img').style.viewTransitionName = i === current ? 'selected-shoe' : 'none';
      shoe.setAttribute('aria-label', `${i === current ? 'Khám phá' : 'Chuyển sang'} ${shoe.dataset.name} ${shoe.dataset.color}`);
    });
    all('[data-stage-dot]').forEach((button, i) => button.setAttribute('aria-pressed', String(i === current)));
    $('[data-stage-detail]').href = product.url;
    const update = () => {
      $('[data-stage-name]').textContent = product.name;
      $('[data-stage-color]').textContent = product.color;
    };
    const token = ++intent;
    captionAnimation?.cancel();
    if (animate && !reduced.matches) {
      const caption = $('.caption-mask');
      captionAnimation = caption.animate([{ transform: 'translateY(0)', opacity: 1 }, { transform: 'translateY(15px)', opacity: 0 }], { duration: 230, easing: 'ease-in', fill: 'forwards' });
      captionAnimation.finished.then(() => {
        if (token !== intent) return;
        update();
        captionAnimation = caption.animate([{ transform: 'translateY(-20px)', opacity: 0 }, { transform: 'translateY(0)', opacity: 1 }], { duration: 800, easing: 'cubic-bezier(.22,1,.36,1)', fill: 'forwards' });
      }).catch(() => {});
    } else update();
    schedule();
  }
  shoes.forEach((shoe, i) => shoe.addEventListener('click', () => {
    if (i === current) window.location.assign(shoe.dataset.url);
    else select(i);
  }));
  $('[data-stage-next]')?.addEventListener('click', () => select(current + 1));
  $('[data-stage-prev]')?.addEventListener('click', () => select(current - 1));
  all('[data-stage-dot]').forEach((b, i) => b.addEventListener('click', () => select(i)));
  const stage = $('.shoe-stage');
  stage?.addEventListener('keydown', e => {
    if (e.key === 'ArrowRight' || e.key === 'ArrowLeft') {
      e.preventDefault(); select(current + (e.key === 'ArrowRight' ? 1 : -1));
    }
  });
  let start, swipe = false;
  stage?.addEventListener('pointerdown', e => { start = { x: e.clientX, y: e.clientY }; swipe = false; });
  stage?.addEventListener('pointerup', e => {
    if (!start) return;
    const dx = e.clientX - start.x, dy = e.clientY - start.y;
    if (Math.abs(dx) > 45 && Math.abs(dx) > Math.abs(dy)) { swipe = true; select(current + (dx < 0 ? 1 : -1)); }
    start = null;
  });
  stage?.addEventListener('pointercancel', () => { start = null; swipe = false; });
  stage?.addEventListener('click', e => { if (swipe) { e.preventDefault(); e.stopImmediatePropagation(); swipe = false; } }, true);
  function updateMotion() {
    document.body.classList.toggle('motion-paused', paused);
    const button = $('[data-motion-toggle]');
    if (button) { button.textContent = paused ? 'Bật tự chuyển' : 'Dừng tự chuyển'; button.setAttribute('aria-pressed', String(paused)); }
    schedule();
  }
  $('[data-motion-toggle]')?.addEventListener('click', () => { paused = !paused; updateMotion(); });
  if (stage) new IntersectionObserver(entries => { stageVisible = entries[0].isIntersecting; schedule(); }).observe(stage);
  select(0, false); updateMotion();

  // Original campaign files are loaded lazily, played only while visible, with explicit controls.
  const films = all('[data-gentle-video]').map(video => ({ video, section: video.closest('.gentle-film'), visible: false, loaded: false, stopped: reduced.matches, failed: false }));
  function syncFilm(film) {
    const button = film.section.querySelector('[data-film-play]');
    button.textContent = film.failed ? 'Thử phát lại video' : film.video.paused ? 'Phát video' : 'Dừng video';
    button.setAttribute('aria-pressed', String(!film.video.paused));
  }
  function updateFilm(film) {
    const shouldPlay = film.visible && !film.stopped && !document.hidden;
    if (shouldPlay) {
      if (!film.loaded) {
        film.video.querySelectorAll('source[data-src]').forEach(source => { source.src = source.dataset.src; });
        film.video.load(); film.loaded = true;
      }
      film.video.play().catch(() => { film.stopped = true; syncFilm(film); });
    } else film.video.pause();
    syncFilm(film);
  }
  const filmObserver = new IntersectionObserver(entries => entries.forEach(entry => {
    const film = films.find(f => f.video === entry.target);
    film.visible = entry.isIntersecting; updateFilm(film);
  }), { threshold: .18 });
  films.forEach(film => {
    filmObserver.observe(film.video);
    ['play', 'pause'].forEach(event => film.video.addEventListener(event, () => syncFilm(film)));
    film.video.addEventListener('error', () => { film.failed = true; film.stopped = true; syncFilm(film); });
    film.section.querySelector('[data-film-play]').addEventListener('click', () => {
      if (film.failed) { film.loaded = false; film.failed = false; film.stopped = false; }
      else film.stopped = !film.video.paused;
      updateFilm(film);
    });
    film.section.querySelector('[data-film-sound]').addEventListener('click', e => {
      film.video.muted = !film.video.muted;
      e.currentTarget.textContent = film.video.muted ? 'Bật âm thanh' : 'Tắt âm thanh';
      e.currentTarget.setAttribute('aria-pressed', String(!film.video.muted));
    });
  });
  reduced.addEventListener('change', () => {
    paused = reduced.matches; updateMotion();
    if (reduced.matches) films.forEach(film => { film.stopped = true; updateFilm(film); });
  });
  document.addEventListener('visibilitychange', () => { schedule(); films.forEach(updateFilm); });

  all('[data-password-toggle]').forEach(button => button.addEventListener('click', () => {
    const input = document.getElementById(button.dataset.passwordToggle), show = input.type === 'password';
    input.type = show ? 'text' : 'password'; button.textContent = show ? 'Ẩn' : 'Hiện'; button.setAttribute('aria-pressed', String(show));
  }));
  all('[data-member-form]').forEach(form => {
    const password = form.querySelector('[name="Password"]'), confirm = form.querySelector('[name="ConfirmPassword"]');
    function match() { if (confirm) confirm.setCustomValidity(confirm.value && confirm.value !== password.value ? 'Mật khẩu xác nhận chưa khớp.' : ''); }
    password?.addEventListener('input', match); confirm?.addEventListener('input', match);
    form.addEventListener('submit', e => {
      match(); if (!form.reportValidity()) { e.preventDefault(); return; }
      const button = form.querySelector('[data-submit-label]');
      button.dataset.originalLabel = button.textContent; button.textContent = button.dataset.submitLabel; button.disabled = true;
    });
  });
  window.addEventListener('pageshow', () => {
    all('[data-original-label]').forEach(button => { button.disabled = false; button.textContent = button.dataset.originalLabel; });
    schedule(); films.forEach(updateFilm);
  });
})();
