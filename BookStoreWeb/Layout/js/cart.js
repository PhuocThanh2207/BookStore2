/* Gio hang Ajax (JSON) cho moi trang khach:
 *  - nut ".js-add-cart" (the sach) -> POST api/cart/items, cap nhat so tren nut gio, hien thong bao
 *  - window.Cart.call(...) de trang khac dung lai
 *  Header X-Requested-With bat buoc cho request ghi (chong CSRF, xem ValidateAjaxRequestFilter). */
(function () {
    'use strict';
    var root = document.body.getAttribute('data-root') || '/';
    var toastEl, toastTimer;

    function toast(message, isError) {
        if (!toastEl) {
            toastEl = document.createElement('div');
            toastEl.className = 'toast';
            toastEl.setAttribute('role', 'status');
            toastEl.setAttribute('aria-live', 'polite');
            document.body.appendChild(toastEl);
        }
        toastEl.textContent = message;
        toastEl.classList.toggle('err', !!isError);
        toastEl.classList.add('show');
        clearTimeout(toastTimer);
        toastTimer = setTimeout(function () { toastEl.classList.remove('show'); }, 3200);
    }

    function setCount(n) {
        document.querySelectorAll('[data-cart-count]').forEach(function (el) {
            el.textContent = n;
            el.classList.remove('is-bump');
            void el.offsetWidth;            // chay lai hieu ung
            el.classList.add('is-bump');
        });
    }

    function call(method, path, body) {
        return fetch(root + path, {
            method: method,
            credentials: 'same-origin',
            headers: { 'Content-Type': 'application/json', 'Accept': 'application/json', 'X-Requested-With': 'XMLHttpRequest' },
            body: body ? JSON.stringify(body) : undefined
        }).catch(function () {
            // fetch chi loi khi khong ket noi duoc may chu (mat mang / web dang tat)
            throw new Error('Không kết nối được máy chủ. Bạn kiểm tra mạng rồi thử lại nhé.');
        }).then(function (res) {
            return res.json().catch(function () { return {}; }).then(function (data) {
                if (!res.ok) throw new Error(data.error || 'Có lỗi xảy ra, bạn thử lại nhé.');
                return data;
            });
        });
    }

    document.addEventListener('click', function (e) {
        var btn = e.target.closest('.js-add-cart');
        if (!btn || btn.disabled) return;
        e.preventDefault();
        btn.disabled = true;
        btn.classList.add('is-loading');
        call('POST', 'api/cart/items', { bookId: Number(btn.getAttribute('data-book')), quantity: 1 })
            .then(function (d) { setCount(d.totalQuantity); toast(d.message); })
            .catch(function (err) { toast(err.message, true); })
            .then(function () { btn.disabled = false; btn.classList.remove('is-loading'); });
    });

    // Thong bao chuyen tu trang truoc (vd. sau khi dang nhap gop gio)
    var flash = document.querySelector('[data-flash]');
    if (flash && flash.textContent.trim()) toast(flash.textContent.trim());

    window.Cart = { call: call, toast: toast, setCount: setCount };
})();
