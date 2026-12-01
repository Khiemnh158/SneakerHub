(() => {
  'use strict';
  const reduced = window.matchMedia('(prefers-reduced-motion: reduce)');
  const hero = document.querySelector('[data-showcase]');
  const stage = document.querySelector('[data-shoe-theatre]');
  const edits = [
    { file: 'dn8.webp', name: 'NIKE AIR MAX DN8' },
    { file: 'air270.webp', name: 'NIKE AIR MAX 270' },
    { file: 'p6000.webp', name: 'NIKE P-6000' }
  ];
  let paused = reduced.matches, current = 0, visible = true, timer, swapping = false;
  const motionButton = document.querySelector('[data-motion-toggle]');
  function schedule() {
    clearInterval(timer);
    if (hero && !paused && !document.hidden && visible) timer = setInterval(() => selectEdit((current + 1) % edits.length), 6500);
  }
  function selectEdit(index) {
    if (!stage || swapping || index === current) return;
    swapping = true;
    stage.classList.add('is-swapping');
    window.setTimeout(() => {
      current = index;
      const main = stage.querySelector('.theatre-shoe--main');
      const left = stage.querySelector('.theatre-shoe--left');
      const right = stage.querySelector('.theatre-shoe--right');
      [main, left, right].forEach((img, offset) => {
        const edit = edits[(index + offset) % edits.length];
        img.src = '/images/showcase/' + edit.file;
        img.alt = offset === 0 ? edit.name : '';
      });
      document.querySelector('[data-edit-name]').textContent = edits[index].name;
      document.querySelectorAll('[data-edit]').forEach(button => {
        const active = Number(button.dataset.edit) === index;
        button.classList.toggle('is-active', active);
        button.setAttribute('aria-pressed', String(active));
      });
      stage.classList.remove('is-swapping');
      swapping = false;
    }, reduced.matches ? 0 : 350);
  }
  document.querySelectorAll('[data-edit]').forEach(button => button.addEventListener('click', () => {
    selectEdit(Number(button.dataset.edit)); schedule();
  }));
  function updateMotion() {
    hero?.classList.toggle('is-paused', paused);
    if (motionButton) {
      motionButton.textContent = paused ? 'Bật chuyển động' : 'Dừng chuyển động';
      motionButton.setAttribute('aria-pressed', String(paused));
    }
    schedule();
  }
  motionButton?.addEventListener('click', () => { paused = !paused; updateMotion(); });
  reduced.addEventListener('change', () => {
    paused = reduced.matches;
    if (reduced.matches) films.forEach(film => { film.stopped = true; });
    updateMotion(); updateFilms();
  });
  if (hero) new IntersectionObserver(entries => {
    visible = entries[0].isIntersecting; schedule();
  }).observe(hero);
  let pointerFrame = 0;
  hero?.addEventListener('pointermove', event => {
    if (paused || reduced.matches || event.pointerType !== 'mouse' || pointerFrame) return;
    pointerFrame = requestAnimationFrame(() => {
      stage.style.setProperty('--mx', ((event.clientX / window.innerWidth - .5) * 10) + 'deg');
      pointerFrame = 0;
    });
  });
  hero?.addEventListener('pointerleave', () => stage.style.setProperty('--mx', '0deg'));
  updateMotion();

  const films = [...document.querySelectorAll('[data-cinema-video]')].map(video => ({
    video, section: video.closest('.cinema-film'), visible: false, stopped: reduced.matches, loaded: false
  }));
  function updateFilms() {
    films.forEach(film => {
      const shouldPlay = film.visible && !film.stopped && !document.hidden;
      if (shouldPlay && !film.loaded) {
        film.video.querySelectorAll('source[data-src]').forEach(source => { source.src = source.dataset.src; });
        film.video.load(); film.loaded = true;
      }
      const button = film.section.querySelector('[data-film-toggle]');
      if (shouldPlay) {
        film.video.play().then(() => {
          if (!film.visible || document.hidden || film.stopped) film.video.pause();
        }).catch(() => { film.stopped = true; updateFilms(); });
      } else film.video.pause();
      if (button) {
        button.textContent = shouldPlay ? 'Dừng video' : 'Phát video';
        button.setAttribute('aria-pressed', String(shouldPlay));
      }
    });
  }
  const filmObserver = new IntersectionObserver(entries => {
    entries.forEach(entry => {
      const film = films.find(item => item.video === entry.target);
      film.visible = entry.isIntersecting;
    });
    updateFilms();
  }, { threshold: .15 });
  films.forEach(film => {
    filmObserver.observe(film.video);
    film.section.querySelector('[data-film-toggle]')?.addEventListener('click', () => {
      film.stopped = !film.stopped;
      updateFilms();
    });
  });
  document.addEventListener('visibilitychange', () => { schedule(); updateFilms(); });
  const sceneObserver = new IntersectionObserver(entries => {
    entries.forEach(entry => entry.target.classList.toggle('in-scene', entry.isIntersecting));
  }, { threshold: .2 });
  document.querySelectorAll('[data-scene]').forEach(scene => sceneObserver.observe(scene));

  document.querySelectorAll('[data-password-toggle]').forEach(button => button.addEventListener('click', () => {
    const input = document.getElementById(button.dataset.passwordToggle);
    const show = input.type === 'password';
    input.type = show ? 'text' : 'password';
    button.textContent = show ? 'Ẩn' : 'Hiện';
    button.setAttribute('aria-pressed', String(show));
  }));
  document.querySelectorAll('[data-member-form]').forEach(form => {
    const password = form.querySelector('[name="Password"]');
    const confirm = form.querySelector('[name="ConfirmPassword"]');
    function validateMatch() {
      confirm?.setCustomValidity(confirm.value && confirm.value !== password.value ? 'Mật khẩu xác nhận chưa khớp.' : '');
    }
    password?.addEventListener('input', validateMatch);
    confirm?.addEventListener('input', validateMatch);
    form.addEventListener('submit', event => {
      validateMatch();
      if (!form.reportValidity()) { event.preventDefault(); return; }
      const button = form.querySelector('[data-submit-label]');
      button.dataset.originalLabel = button.textContent;
      button.textContent = button.dataset.submitLabel;
      button.disabled = true;
    });
  });
  window.addEventListener('pageshow', () => {
    document.querySelectorAll('[data-original-label]').forEach(button => {
      button.disabled = false; button.textContent = button.dataset.originalLabel;
    });
    schedule();
  });
})();
