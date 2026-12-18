/* Khung chat noi o moi trang khach:
 *  - Tab "Cu Bong": chatbot tra loi theo tu khoa (POST api/chatbot/ask), co link sach / bo sach.
 *  - Tab "Nhan vien": chat voi cua hang (R20) - can dang nhap; hoi lai moi 3 giay khi dang mo tab,
 *    moi 20 giay khi dong de hien cham do tin moi.
 * Dung window.Cart.call (cart.js) de goi API kem header chong CSRF. */
(function () {
    'use strict';
    var box = document.getElementById('chatw');
    if (!box || !window.Cart) return;
    var root = document.body.getAttribute('data-root') || '/';
    var role = box.getAttribute('data-user');
    var $ = function (id) { return document.getElementById(id); };
    var botLog = $('chatwBot'), staffLog = $('chatwStaff'), input = $('chatwInput'), chips = $('chatwChips');
    var tab = 'bot', lastId = 0, fastTimer = null, slowTimer = null, staffLoaded = false, greeted = false;

    function bubble(log, who, text, extra) {
        var b = document.createElement('div');
        b.className = 'chatw__msg chatw__msg--' + who;
        var p = document.createElement('p');
        p.textContent = text;
        b.appendChild(p);
        if (extra) b.appendChild(extra);
        log.appendChild(b);
        log.scrollTop = log.scrollHeight;
        return b;
    }
    function time(iso) { var d = new Date(iso); return isNaN(d) ? '' : d.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' }); }

    // ---------- mo / dong ----------
    function open() {
        box.hidden = false;
        $('mascotBtn').setAttribute('aria-expanded', 'true');
        $('mascotBubble').hidden = true;
        if (!greeted) {
            greeted = true;
            bubble(botLog, 'bot', 'Chào bạn, mình là Cú Bông. Bạn cần tìm sách lớp mấy, hỏi giá trọn bộ, giao hàng hay thanh toán?');
        }
        show(tab);
        input.focus();
    }
    function close() {
        box.hidden = true;
        $('mascotBtn').setAttribute('aria-expanded', 'false');
        stopFast();
        $('mascotBtn').focus();
    }
    $('mascotBtn').addEventListener('click', function () { box.hidden ? open() : close(); });
    $('mascotBubble').addEventListener('click', open);
    $('chatwClose').addEventListener('click', close);
    document.addEventListener('keydown', function (e) { if (e.key === 'Escape' && !box.hidden) close(); });

    // ---------- tab ----------
    function show(t) {
        tab = t;
        $('tabBot').setAttribute('aria-selected', t === 'bot');
        $('tabStaff').setAttribute('aria-selected', t === 'staff');
        botLog.hidden = t !== 'bot';
        staffLog.hidden = t !== 'staff';
        chips.hidden = t !== 'bot';
        $('chatwTitle').textContent = t === 'bot' ? 'Cú Bông' : 'Nhân viên cửa hàng';
        $('chatwSub').textContent = t === 'bot' ? 'Trợ lý tự động · trả lời ngay' : 'Thường trả lời trong giờ hành chính';
        input.placeholder = t === 'bot' ? 'Hỏi Cú Bông…' : 'Nhắn cho cửa hàng…';
        if (t === 'staff') openStaff(); else stopFast();
    }
    $('tabBot').addEventListener('click', function () { show('bot'); });
    $('tabStaff').addEventListener('click', function () { show('staff'); });

    // ---------- chatbot ----------
    function askBot(text) {
        bubble(botLog, 'me', text);
        var wait = bubble(botLog, 'bot', '…');
        Cart.call('POST', 'api/chatbot/ask', { question: text }).then(function (r) {
            wait.remove();
            var extra = null;
            if ((r.links && r.links.length) || r.suggestStaff) {
                extra = document.createElement('div');
                extra.className = 'chatw__links';
                (r.links || []).forEach(function (l) {
                    var a = document.createElement('a');
                    a.href = root + (l.kind === 'grade' ? 'BookLists.aspx?id=' : 'ViewBook.aspx?id=') + l.id;
                    a.innerHTML = '<b></b><span></span>';
                    a.firstChild.textContent = l.title;
                    a.lastChild.textContent = l.note || '';
                    extra.appendChild(a);
                });
                if (r.suggestStaff) {
                    var s = document.createElement('button');
                    s.type = 'button'; s.className = 'btn btn--secondary btn--sm'; s.textContent = 'Gặp nhân viên';
                    s.addEventListener('click', function () { show('staff'); });
                    extra.appendChild(s);
                }
            }
            bubble(botLog, 'bot', r.text, extra);
        }).catch(function (e) { wait.remove(); bubble(botLog, 'bot', e.message); });
    }
    chips.querySelectorAll('button').forEach(function (c) {
        c.addEventListener('click', function () { askBot(c.textContent); });
    });

    // ---------- chat voi nhan vien ----------
    function openStaff() {
        if (role === 'guest') {
            staffLog.innerHTML = '';
            var a = document.createElement('a');
            a.href = box.getAttribute('data-login'); a.className = 'btn btn--primary btn--sm'; a.textContent = 'Đăng nhập';
            bubble(staffLog, 'bot', 'Bạn đăng nhập để chat với nhân viên nhé — cửa hàng sẽ trả lời ngay trong khung này.', a);
            return;
        }
        if (role === 'admin') {
            staffLog.innerHTML = '';
            var l = document.createElement('a');
            l.href = box.getAttribute('data-admin-chat'); l.className = 'btn btn--primary btn--sm'; l.textContent = 'Mở trang trả lời khách';
            bubble(staffLog, 'bot', 'Bạn là quản trị viên: trả lời khách ở trang quản trị.', l);
            return;
        }
        if (!staffLoaded) { staffLoaded = true; staffLog.innerHTML = ''; }
        poll();
        stopFast();
        fastTimer = setInterval(poll, 3000);
    }
    function stopFast() { if (fastTimer) { clearInterval(fastTimer); fastTimer = null; } }

    function render(msgs) {
        msgs.forEach(function (m) {
            if (m.id <= lastId) return;
            lastId = m.id;
            var t = document.createElement('small');
            t.textContent = (m.fromStaff ? 'Nhân viên · ' : '') + time(m.createdAt);
            bubble(staffLog, m.fromStaff ? 'staff' : 'me', m.content, t);
        });
        if (staffLog.children.length === 0)
            bubble(staffLog, 'bot', 'Bạn cần hỏi gì cứ nhắn, nhân viên cửa hàng sẽ trả lời tại đây.');
    }
    function poll() {
        Cart.call('GET', 'api/chat/messages?after=' + lastId).then(function (r) {
            if (staffLog.querySelector('.chatw__msg--bot') && r.messages.length) staffLog.innerHTML = '';
            render(r.messages);
            setDot(false);
        }).catch(function () { /* mat mang tam thoi: lan sau thu lai */ });
    }
    function sendStaff(text) {
        input.disabled = true;
        Cart.call('POST', 'api/chat/messages', { content: text })
            .then(function () { poll(); })
            .catch(function (e) { Cart.toast(e.message, true); })
            .then(function () { input.disabled = false; input.focus(); });
    }

    // Cham do tin moi khi khung dang dong
    function setDot(on) { $('mascotDot').hidden = !on; $('tabDot').hidden = !on; }
    if (role === 'customer') {
        var check = function () {
            if (!box.hidden && tab === 'staff') return;
            Cart.call('GET', 'api/chat/unread').then(function (r) { setDot(r.unread > 0); }).catch(function () { });
        };
        check();
        slowTimer = setInterval(check, 20000);
    }

    // ---------- gui ----------
    function send() {
        var text = input.value.trim();
        if (!text) return;
        input.value = '';
        if (tab === 'bot') askBot(text);
        else if (role === 'customer') sendStaff(text);
    }
    $('chatwSend').addEventListener('click', send);
    input.addEventListener('keydown', function (e) { if (e.key === 'Enter') { e.preventDefault(); send(); } });
})();
