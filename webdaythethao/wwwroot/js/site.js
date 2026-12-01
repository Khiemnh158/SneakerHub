(() => {
    const init = () => {
        const q = (s, r = document) => r.querySelector(s);
        const qa = (s, r = document) => [...r.querySelectorAll(s)];

        if ('IntersectionObserver' in window) {
            const io = new IntersectionObserver(entries => entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.classList.add('visible');
                    io.unobserve(entry.target);
                }
            }), { threshold: .08 });
            qa('.reveal').forEach(x => io.observe(x));
        } else {
            qa('.reveal').forEach(x => x.classList.add('visible'));
        }

        qa('.product-link').forEach(a => a.addEventListener('click', () => document.body.classList.add('page-exit')));

        const layout = q('.shop-layout');
        q('[data-filter-toggle]')?.addEventListener('click', () => layout?.classList.toggle('filter-open'));
        qa('[data-filter-close]').forEach(x => x.addEventListener('click', () => layout?.classList.remove('filter-open')));

        qa('[data-video-mute]').forEach(button => {
            const target = button.dataset.videoTarget === 'hero' ? q('[data-hero-video]') : q('[data-campaign-video]');
            const syncSound = () => {
                if (!target) return;
                button.classList.toggle('is-on', !target.muted);
                button.setAttribute('aria-label', target.muted ? 'Bật âm thanh' : 'Tắt âm thanh');
                const label = q('b', button);
                if (label) label.textContent = target.muted ? 'BẬT ÂM' : 'TẮT ÂM';
            };
            button.addEventListener('click', () => {
                if (!target) return;
                target.muted = !target.muted;
                target.play().catch(() => {});
                syncSound();
            });
            syncSound();
        });

        const detail = q('[data-product-detail]');
        if (detail && Array.isArray(window.productVariants) && Array.isArray(window.productImages)) {
            const sizeGrid = q('[data-size-grid]', detail);
            const gallery = q('[data-gallery]', detail);
            const colorLabel = q('[data-color-label]', detail);
            const variantInput = q('[data-variant-id]', detail);
            const addButton = q('[data-add-button]', detail);
            const stockNote = q('[data-stock-note]', detail);
            const canHoverZoom = window.matchMedia('(hover: hover) and (pointer: fine)').matches;
            let color = q('.color-swatch.active', detail)?.dataset.color || window.productVariants[0]?.ColorName || '';

            const initGalleryZoom = () => {
                if (!canHoverZoom || !gallery) return;
                qa('.gallery-cell', gallery).forEach(cell => {
                    if (q('.gallery-magnifier', cell)) return;
                    const img = q('img', cell);
                    if (!img) return;
                    const lens = document.createElement('div');
                    lens.className = 'gallery-magnifier';
                    cell.appendChild(lens);

                    const updateLens = event => {
                        const rect = cell.getBoundingClientRect();
                        const lensSize = 190;
                        const zoom = 2.25;
                        const x = Math.max(0, Math.min(event.clientX - rect.left, rect.width));
                        const y = Math.max(0, Math.min(event.clientY - rect.top, rect.height));
                        lens.style.left = `${x}px`;
                        lens.style.top = `${y}px`;
                        lens.style.backgroundImage = `url("${img.currentSrc || img.src}")`;
                        lens.style.backgroundSize = `${rect.width * zoom}px ${rect.height * zoom}px`;
                        lens.style.backgroundPosition = `${-(x * zoom - lensSize / 2)}px ${-(y * zoom - lensSize / 2)}px`;
                    };

                    cell.addEventListener('mouseenter', event => {
                        cell.classList.add('is-zooming');
                        updateLens(event);
                    });
                    cell.addEventListener('mousemove', updateLens);
                    cell.addEventListener('mouseleave', () => cell.classList.remove('is-zooming'));
                });
            };

            const renderGallery = selectedColor => {
                const images = window.productImages.filter(i => i.ColorName === selectedColor);
                if (!images.length || !gallery) return;
                gallery.classList.add('is-changing');
                window.setTimeout(() => {
                    gallery.innerHTML = images.map(i => `<div class="gallery-cell"><img src="${i.ImageUrl}" alt="${i.AltText || ''}"><span class="gallery-zoom-hint">DI CHUỘT ĐỂ PHÓNG TO CHI TIẾT</span></div>`).join('');
                    gallery.classList.remove('is-changing');
                    initGalleryZoom();
                }, 120);
            };

            const renderSizes = selectedColor => {
                if (!sizeGrid || !variantInput || !addButton || !stockNote) return;
                const variants = window.productVariants.filter(x => x.ColorName === selectedColor);
                sizeGrid.innerHTML = variants.map(x => `<button type="button" class="size-btn" data-id="${x.Id}" data-stock="${x.StockQuantity}" ${x.StockQuantity <= 0 ? 'disabled' : ''}><span>${x.Size}</span>${x.StockQuantity <= 0 ? '<small>HẾT</small>' : ''}</button>`).join('');
                variantInput.value = '';
                addButton.disabled = true;
                addButton.textContent = 'CHỌN SIZE ĐỂ THÊM VÀO GIỎ';
                stockNote.textContent = variants.some(x => x.StockQuantity > 0) ? 'Chọn một size còn hàng để tiếp tục.' : 'Màu này đang tạm hết hàng.';
                stockNote.classList.toggle('low', !variants.some(x => x.StockQuantity > 0));

                qa('.size-btn', sizeGrid).forEach(button => button.addEventListener('click', () => {
                    qa('.size-btn', sizeGrid).forEach(x => x.classList.remove('active'));
                    button.classList.add('active');
                    variantInput.value = button.dataset.id || '';
                    const stock = Number(button.dataset.stock || 0);
                    addButton.disabled = stock <= 0;
                    addButton.textContent = stock > 0 ? `THÊM SIZE ${button.querySelector('span')?.textContent || ''} VÀO GIỎ →` : 'HẾT HÀNG';
                    stockNote.textContent = stock <= 0 ? 'Size này đã hết hàng.' : stock <= 3 ? `Chỉ còn ${stock} đôi ở size này.` : `Còn hàng · ${stock} đôi`;
                    stockNote.classList.toggle('low', stock <= 3);
                }));
            };

            const chooseColor = selectedColor => {
                color = selectedColor;
                if (colorLabel) colorLabel.textContent = selectedColor;
                qa('.color-swatch', detail).forEach(x => {
                    const active = x.dataset.color === selectedColor;
                    x.classList.toggle('active', active);
                    x.setAttribute('aria-pressed', active ? 'true' : 'false');
                });
                renderGallery(selectedColor);
                renderSizes(selectedColor);
            };

            qa('.color-swatch', detail).forEach(button => button.addEventListener('click', () => chooseColor(button.dataset.color || '')));
            initGalleryZoom();
            chooseColor(color);

            const addForm = q('[data-add-form]', detail);
            addForm?.addEventListener('submit', event => {
                if (!variantInput?.value) {
                    event.preventDefault();
                    stockNote.textContent = 'Vui lòng chọn size trước khi thêm vào giỏ.';
                    stockNote.classList.add('low');
                    return;
                }
                if (addButton && !addButton.disabled) {
                    addButton.classList.add('is-loading');
                    addButton.textContent = 'ĐANG THÊM VÀO GIỎ...';
                }
            });
        }

        qa('form[data-wishlist-form]').forEach(form => form.addEventListener('submit', async event => {
            event.preventDefault();
            const button = q('button[type="submit"]', form);
            if (!button || button.disabled) return;
            button.disabled = true;
            try {
                const response = await fetch(form.action, {
                    method: 'POST',
                    body: new FormData(form),
                    credentials: 'same-origin',
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                });
                if (!response.ok) throw new Error('wishlist');
                const data = await response.json();
                const saved = Boolean(data.saved);
                form.classList.toggle('is-saved', saved);
                button.classList.toggle('is-saved', saved);
                button.setAttribute('aria-pressed', saved ? 'true' : 'false');
                const heart = q('.wishlist-heart', button);
                if (heart) {
                    heart.textContent = saved ? '♥' : '♡';
                    const label = heart.nextElementSibling;
                    if (label) label.textContent = saved ? 'ĐÃ LƯU YÊU THÍCH' : 'THÊM VÀO YÊU THÍCH';
                } else {
                    button.textContent = saved ? '♥' : '♡';
                }
            } catch {
                form.submit();
            } finally {
                button.disabled = false;
            }
        }));

        if (window.location.hash?.startsWith('#product-')) {
            requestAnimationFrame(() => document.querySelector(window.location.hash)?.scrollIntoView({ block: 'center' }));
        }

        window.setTimeout(() => qa('.toast-message').forEach(t => {
            t.style.opacity = '0';
            window.setTimeout(() => t.remove(), 250);
        }), 3500);
    };

    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', init, { once: true });
    else window.setTimeout(init, 0);
})();
