// Cart sidebar (offcanvas) helpers
(function () {
    function getToken() {
        return document.querySelector('#cartAntiForgeryForm input[name="__RequestVerificationToken"]')?.value
            || document.querySelector('input[name="__RequestVerificationToken"]')?.value
            || '';
    }

    function updateBadge(count) {
        var badge = document.getElementById('cartBadge');
        if (!badge) return;
        badge.textContent = String(count);
        badge.classList.toggle('d-none', !count || count <= 0);
    }

    function refreshBadgeFromDom(html) {
        var match = html.match(/Your cart \((\d+)\)/);
        if (match) updateBadge(parseInt(match[1], 10));
        else updateBadge(0);
    }

    function replaceDrawer(html) {
        var body = document.getElementById('cartOffcanvasBody');
        if (!body) return;
        body.innerHTML = html;
        refreshBadgeFromDom(html);
    }

    function postCart(url, data) {
        var form = new FormData();
        Object.keys(data).forEach(function (k) { form.append(k, data[k]); });
        form.append('__RequestVerificationToken', getToken());

        return fetch(url, {
            method: 'POST',
            body: form,
            credentials: 'same-origin',
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        }).then(function (res) {
            if (!res.ok) throw new Error('Cart update failed');
            return res.text();
        }).then(replaceDrawer);
    }

    document.addEventListener('click', function (e) {
        var btn = e.target.closest('[data-action][data-product-id]');
        if (!btn || !btn.closest('#cartOffcanvas')) return;

        var productId = btn.getAttribute('data-product-id');
        var action = btn.getAttribute('data-action');
        if (!productId || !action) return;

        e.preventDefault();

        if (action === 'remove') {
            postCart('/Cart/RemoveAjax', { productId: productId });
            return;
        }

        var item = btn.closest('.cart-drawer-item');
        var qtyEl = item && item.querySelector('.cart-qty-value');
        var qty = qtyEl ? parseInt(qtyEl.textContent, 10) || 1 : 1;

        if (action === 'increase') qty += 1;
        if (action === 'decrease') qty -= 1;

        postCart('/Cart/UpdateAjax', { productId: productId, quantity: qty });
    });

    // Keep badge in sync when drawer is shown (in case another tab changed cart)
    document.addEventListener('DOMContentLoaded', function () {
        var offcanvas = document.getElementById('cartOffcanvas');
        if (!offcanvas) return;

        offcanvas.addEventListener('show.bs.offcanvas', function () {
            fetch('/Cart/Drawer', { credentials: 'same-origin' })
                .then(function (r) { return r.text(); })
                .then(replaceDrawer)
                .catch(function () { /* keep existing content */ });
        });
    });
})();

// Restrained cinematic reveals for editorial sections.
(function () {
    function initializeLuxuryMotion() {
        var elements = document.querySelectorAll('.reveal-on-scroll');
        if (!elements.length) return;

        if (window.matchMedia('(prefers-reduced-motion: reduce)').matches
            || !('IntersectionObserver' in window)) {
            elements.forEach(function (element) {
                element.classList.add('is-visible');
            });
            return;
        }

        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (!entry.isIntersecting) return;
                entry.target.classList.add('is-visible');
                observer.unobserve(entry.target);
            });
        }, {
            threshold: 0.14,
            rootMargin: '0px 0px -6% 0px'
        });

        elements.forEach(function (element) {
            observer.observe(element);
        });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initializeLuxuryMotion);
    } else {
        initializeLuxuryMotion();
    }
})();
