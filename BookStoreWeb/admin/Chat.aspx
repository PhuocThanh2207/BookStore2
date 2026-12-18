<%@ Page Title="Chat với khách – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="Chat.aspx.cs" Inherits="AdminChatPage" %>
<%-- R20: danh sach cuoc tro chuyen + so tin chua doc (hoi lai moi 5 giay), khung chat (hoi lai moi 3 giay).
     So lieu qua API: GET admin/chat/threads, GET/POST admin/chat/{username}. --%>

<asp:Content ContentPlaceHolderID="pageTitle" runat="server">Chat với khách hàng</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <div class="achat card">
        <aside class="achat__list" aria-label="Cuộc trò chuyện">
            <div class="achat__list-head"><b>Cuộc trò chuyện</b><span class="pill pill--off" id="aTotal">0 chưa đọc</span></div>
            <ul id="aThreads" role="list"><li class="muted achat__empty">Đang tải…</li></ul>
        </aside>
        <section class="achat__main" aria-live="polite">
            <header class="achat__head" id="aHead"><span class="muted">Chọn một cuộc trò chuyện bên trái.</span></header>
            <div class="achat__log" id="aLog" role="log"></div>
            <div class="achat__form">
                <input type="text" id="aInput" class="input" maxlength="1000" autocomplete="off" placeholder="Nhập câu trả lời… (Enter để gửi)" aria-label="Câu trả lời" disabled="disabled" />
                <button type="button" class="btn btn--primary" id="aSend" disabled="disabled">Gửi</button>
            </div>
        </section>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="scripts" runat="server">
<script>
(function () {
    'use strict';
    var root = '<%= ResolveUrl("~/") %>', current = null, lastId = 0, busy = false;
    var $ = function (id) { return document.getElementById(id); };
    function call(method, path, body) {
        return fetch(root + 'api/' + path, {
            method: method, credentials: 'same-origin',
            headers: { 'Content-Type': 'application/json', 'Accept': 'application/json', 'X-Requested-With': 'XMLHttpRequest' },
            body: body ? JSON.stringify(body) : undefined
        }).then(function (r) { return r.json().then(function (j) { if (!r.ok) throw new Error(j.error || 'Lỗi'); return j; }); });
    }
    function el(tag, cls, text) { var e = document.createElement(tag); if (cls) e.className = cls; if (text != null) e.textContent = text; return e; }
    function when(iso) {
        var d = new Date(iso); if (isNaN(d)) return '';
        var today = new Date().toDateString() === d.toDateString();
        return today ? d.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' }) : d.toLocaleDateString('vi-VN') + ' ' + d.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit' });
    }

    function loadThreads() {
        call('GET', 'admin/chat/threads').then(function (list) {
            var ul = $('aThreads'); ul.innerHTML = '';
            var unread = 0;
            if (!list.length) ul.appendChild(el('li', 'muted achat__empty', 'Chưa có khách nào nhắn.'));
            list.forEach(function (t) {
                unread += t.unread;
                var li = el('li'), b = el('button', 'achat__item' + (t.username === current ? ' is-on' : ''));
                b.type = 'button';
                var top = el('span', 'achat__item-top');
                top.appendChild(el('b', null, t.fullName || t.username));
                top.appendChild(el('small', 'muted', when(t.lastAt)));
                b.appendChild(top);
                var bottom = el('span', 'achat__item-bottom');
                bottom.appendChild(el('span', 'achat__preview', (t.lastFromStaff ? 'Bạn: ' : '') + t.lastContent));
                if (t.unread > 0) bottom.appendChild(el('span', 'badge-count', String(t.unread)));
                b.appendChild(bottom);
                b.addEventListener('click', function () { openThread(t.username, t.fullName); });
                li.appendChild(b); ul.appendChild(li);
            });
            $('aTotal').textContent = unread + ' chưa đọc';
            $('aTotal').className = 'pill ' + (unread ? 'pill--bad' : 'pill--off');
        }).catch(function () { });
    }

    function openThread(username, name) {
        current = username; lastId = 0;
        $('aLog').innerHTML = '';
        var h = $('aHead'); h.innerHTML = '';
        h.appendChild(el('b', null, name || username));
        h.appendChild(el('span', 'muted', ' @' + username));
        var link = el('a', null, 'Đơn của khách →'); link.href = root + 'admin/Orders.aspx?q=' + encodeURIComponent(username);
        h.appendChild(link);
        $('aInput').disabled = false; $('aSend').disabled = false; $('aInput').focus();
        pollThread(); loadThreads();
    }

    function pollThread() {
        if (!current || busy) return;
        var who = current;
        call('GET', 'admin/chat/' + encodeURIComponent(who) + '?after=' + lastId).then(function (d) {
            if (who !== current) return;
            d.messages.forEach(function (m) {
                if (m.id <= lastId) return;
                lastId = m.id;
                var b = el('div', 'chatw__msg ' + (m.fromStaff ? 'chatw__msg--me' : 'chatw__msg--staff'));
                b.appendChild(el('p', null, m.content));
                b.appendChild(el('small', null, (m.fromStaff ? 'Cửa hàng · ' : '') + when(m.createdAt)));
                $('aLog').appendChild(b);
                $('aLog').scrollTop = $('aLog').scrollHeight;
            });
        }).catch(function () { });
    }

    function send() {
        var text = $('aInput').value.trim();
        if (!text || !current) return;
        busy = true; $('aSend').disabled = true;
        call('POST', 'admin/chat/' + encodeURIComponent(current), { content: text })
            .then(function () { $('aInput').value = ''; })
            .catch(function (e) { alert(e.message); })
            .then(function () { busy = false; $('aSend').disabled = false; pollThread(); loadThreads(); $('aInput').focus(); });
    }
    $('aSend').addEventListener('click', send);
    $('aInput').addEventListener('keydown', function (e) { if (e.key === 'Enter') { e.preventDefault(); send(); } });

    loadThreads();
    setInterval(loadThreads, 5000);
    setInterval(pollThread, 3000);
    var p = new URLSearchParams(location.search).get('u');
    if (p) openThread(p, p);
})();
</script>
</asp:Content>
