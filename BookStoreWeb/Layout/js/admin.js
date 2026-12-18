/* Trang quan tri: chon tat ca, hoi lai truoc khi xoa hang loat, thong bao flash. */
(function () {
    'use strict';
    // O "chon tat ca" (data-check-all="ten-nhom") bat / tat moi o cung nhom (data-check="ten-nhom")
    document.querySelectorAll('[data-check-all]').forEach(function (all) {
        var group = all.getAttribute('data-check-all');
        all.addEventListener('change', function () {
            document.querySelectorAll('[data-check="' + group + '"] input[type=checkbox]').forEach(function (c) { c.checked = all.checked; });
        });
    });

    // Nut hang loat: can it nhat 1 o duoc chon; data-confirm thi hoi lai
    window.adminBulk = function (btn, group) {
        var n = document.querySelectorAll('[data-check="' + group + '"] input[type=checkbox]:checked').length;
        if (n === 0) { alert('Bạn chưa chọn dòng nào.'); return false; }
        var msg = btn.getAttribute('data-confirm');
        return msg ? confirm(msg.replace('{n}', n)) : true;
    };

    var flash = document.querySelector('[data-flash]');
    if (flash && flash.textContent.trim()) {
        var t = document.createElement('div');
        t.className = 'toast show';
        t.setAttribute('role', 'status');
        t.textContent = flash.textContent.trim();
        document.body.appendChild(t);
        setTimeout(function () { t.classList.remove('show'); }, 3600);
    }
})();
