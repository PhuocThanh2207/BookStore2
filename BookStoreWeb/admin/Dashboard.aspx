<%@ Page Title="Thống kê – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="AdminDashboardPage" %>
<%-- R19: the KPI, doanh thu theo ngay / 12 thang (Chart.js, so lieu JSON tu GET api/admin/dashboard),
     top 10 sach, doanh thu theo cap hoc, loc khoang ngay. Doanh thu chi tinh don "Giao thanh cong". --%>

<asp:Content ContentPlaceHolderID="pageTitle" runat="server">Thống kê doanh thu</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <%-- Bo loc: 1 hang phia tren moi bieu do --%>
    <div class="card toolbar dash-filter" role="search" aria-label="Khoảng thống kê">
        <div class="field"><label class="field__label" for="dFrom">Từ ngày</label><input id="dFrom" type="date" class="input" /></div>
        <div class="field"><label class="field__label" for="dTo">Đến ngày</label><input id="dTo" type="date" class="input" /></div>
        <button type="button" class="btn btn--primary" id="dApply">Xem</button>
        <button type="button" class="btn btn--secondary" id="dExport" onclick="exportDashCsv()">⬇ Xuất Excel (CSV)</button>
        <div class="dash-quick" role="group" aria-label="Chọn nhanh">
            <button type="button" class="btn btn--ghost btn--sm" data-days="7">7 ngày</button>
            <button type="button" class="btn btn--ghost btn--sm" data-days="30">30 ngày</button>
            <button type="button" class="btn btn--ghost btn--sm" data-range="month">Tháng này</button>
            <button type="button" class="btn btn--ghost btn--sm" data-range="90">90 ngày</button>
        </div>
        <span class="muted dash-note">Doanh thu chỉ tính đơn <b>Giao thành công</b>, theo ngày đặt.</span>
    </div>
    <div id="dErr" class="alert alert--danger" role="alert" hidden></div>

    <div class="kpis" id="kpis" aria-live="polite">
        <div class="card kpi"><span>Doanh thu trong khoảng</span><b id="kRange">—</b><small class="muted" id="kRangeSub"></small></div>
        <div class="card kpi"><span>Doanh thu hôm nay</span><b id="kToday">—</b><small class="muted" id="kMonth"></small></div>
        <div class="card kpi"><span>Đơn đặt trong khoảng</span><b id="kOrders">—</b><small class="muted" id="kAvg"></small></div>
        <div class="card kpi"><span>Đơn chờ xác nhận</span><b id="kPending">—</b><a href="<%= ResolveUrl("~/admin/Orders.aspx?tt=0") %>">Xử lý ngay →</a></div>
        <div class="card kpi"><span>Khách hàng mới</span><b id="kNew">—</b><small class="muted">tài khoản tạo trong khoảng</small></div>
    </div>

    <section class="card chart-card">
        <header><h2>Doanh thu theo ngày</h2><span class="muted" id="cDailySub"></span></header>
        <div class="chart-box chart-box--wide"><canvas id="cDaily" role="img" aria-label="Biểu đồ cột doanh thu theo ngày"></canvas></div>
        <details class="chart-table"><summary>Xem bảng số liệu</summary><div id="tDaily"></div></details>
    </section>

    <div class="dash-grid">
        <section class="card chart-card">
            <header><h2>Doanh thu 12 tháng gần nhất</h2></header>
            <div class="chart-box"><canvas id="cMonthly" role="img" aria-label="Biểu đồ cột doanh thu 12 tháng"></canvas></div>
            <details class="chart-table"><summary>Xem bảng số liệu</summary><div id="tMonthly"></div></details>
        </section>
        <section class="card chart-card">
            <header><h2>Doanh thu theo cấp học</h2><span class="muted">trong khoảng đã chọn</span></header>
            <div class="chart-box"><canvas id="cLevel" role="img" aria-label="Biểu đồ thanh doanh thu theo cấp học"></canvas></div>
            <details class="chart-table"><summary>Xem bảng số liệu</summary><div id="tLevel"></div></details>
        </section>
    </div>

    <section class="card chart-card">
        <header><h2>Top 10 sách bán chạy</h2><span class="muted">theo số cuốn, trong khoảng đã chọn</span></header>
        <div class="admin-table-wrap" style="border:0"><table class="admin-table">
            <thead><tr><th>#</th><th></th><th>Sách</th><th>Lớp</th><th class="num">Số cuốn</th><th class="num">Doanh thu</th></tr></thead>
            <tbody id="tTop"><tr><td colspan="6" class="muted">Đang tải…</td></tr></tbody>
        </table></div>
    </section>
</asp:Content>

<asp:Content ContentPlaceHolderID="scripts" runat="server">
<%-- Chart.js 4 tu CDN (khong can tai ve may). Khong nap duoc thi trang van hien KPI + bang so lieu. --%>
<script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.1/dist/chart.umd.min.js" crossorigin="anonymous"></script>
<script>
(function () {
    'use strict';
    var api = '<%= ResolveUrl("~/api/admin/dashboard") %>', bookUrl = '<%= ResolveUrl("~/admin/BookEdit.aspx?id=") %>',
        coverBase = '<%= ResolveUrl("~/uploads/iconpages/") %>';
    var css = getComputedStyle(document.documentElement);
    function tok(n) { return css.getPropertyValue(n).trim(); }
    var C = { bar: tok('--c-primary') || '#14794F', ink: tok('--c-ink-2') || '#3A4A42', mute: tok('--c-mute') || '#5E6B64',
              grid: tok('--c-line') || '#E8E1D0', surface: tok('--c-surface') || '#fff' };
    var money = new Intl.NumberFormat('vi-VN');
    function vnd(v) { return money.format(v) + 'đ'; }
    function short(v) { return v >= 1e6 ? (v / 1e6).toLocaleString('vi-VN', { maximumFractionDigits: 1 }) + ' tr' : v >= 1e3 ? Math.round(v / 1e3) + 'k' : v; }
    function esc(s) { var d = document.createElement('div'); d.textContent = s == null ? '' : s; return d.innerHTML; }
    function iso(d) { return d.getFullYear() + '-' + String(d.getMonth() + 1).padStart(2, '0') + '-' + String(d.getDate()).padStart(2, '0'); }

    var charts = {}, hasChart = typeof window.Chart !== 'undefined';
    if (hasChart) {
        Chart.defaults.font.family = '"Be Vietnam Pro", system-ui, sans-serif';
        Chart.defaults.color = C.mute;
    }

    // Cot mong, bo goc 4px o dau du lieu, 1 truc, luoi nhat; tooltip khi re chuot (mac dinh Chart.js)
    function barChart(id, labels, values, opts) {
        if (!hasChart) return;
        if (charts[id]) charts[id].destroy();
        var horizontal = opts && opts.horizontal;
        charts[id] = new Chart(document.getElementById(id), {
            type: 'bar',
            data: { labels: labels, datasets: [{ data: values, backgroundColor: C.bar, hoverBackgroundColor: tok('--c-leaf-800') || '#0B4F33',
                    borderRadius: { topLeft: horizontal ? 0 : 4, topRight: 4, bottomRight: horizontal ? 4 : 0, bottomLeft: 0 },
                    borderSkipped: false, maxBarThickness: horizontal ? 26 : 22, categoryPercentage: 0.8, barPercentage: 0.9 }] },
            options: {
                indexAxis: horizontal ? 'y' : 'x', responsive: true, maintainAspectRatio: false, animation: { duration: 250 },
                plugins: { legend: { display: false }, tooltip: { displayColors: false, padding: 10, callbacks: {
                    label: function (c) { return 'Doanh thu: ' + vnd(c.parsed[horizontal ? 'x' : 'y']); },
                    afterLabel: opts && opts.after ? function (c) { return opts.after(c.dataIndex); } : undefined } } },
                scales: {
                    x: horizontal ? { beginAtZero: true, grid: { color: C.grid }, border: { display: false }, ticks: { callback: short } }
                                  : { grid: { display: false }, ticks: { autoSkip: true, maxRotation: 0, maxTicksLimit: 10 } },
                    y: horizontal ? { grid: { display: false }, ticks: { color: C.ink } }
                                  : { beginAtZero: true, grid: { color: C.grid }, border: { display: false }, ticks: { callback: short, maxTicksLimit: 5 } }
                }
            }
        });
    }

    function table(el, head, rows) {
        document.getElementById(el).innerHTML = '<table class="admin-table"><thead><tr>' + head.map(function (h, i) { return '<th' + (i ? ' class="num"' : '') + '>' + h + '</th>'; }).join('') +
            '</tr></thead><tbody>' + rows.map(function (r) { return '<tr>' + r.map(function (c, i) { return '<td' + (i ? ' class="num"' : '') + '>' + c + '</td>'; }).join('') + '</tr>'; }).join('') + '</tbody></table>';
    }

    function render(d) {
        var k = d.kpis;
        document.getElementById('kRange').textContent = vnd(k.revenueInRange);
        document.getElementById('kRangeSub').textContent = k.deliveredInRange + ' đơn giao thành công';
        document.getElementById('kToday').textContent = vnd(k.revenueToday);
        document.getElementById('kMonth').textContent = 'Tháng này: ' + vnd(k.revenueThisMonth);
        document.getElementById('kOrders').textContent = k.ordersInRange;
        document.getElementById('kAvg').textContent = 'Giá trị TB đơn đã giao: ' + vnd(k.averageOrderValue);
        document.getElementById('kPending').textContent = k.pendingOrders;
        document.getElementById('kNew').textContent = k.newCustomersInRange;
        document.getElementById('cDailySub').textContent = d.daily.length + ' ngày';

        barChart('cDaily', d.daily.map(function (p) { return p.label; }), d.daily.map(function (p) { return p.revenue; }),
                 { after: function (i) { return d.daily[i].orders + ' đơn giao thành công'; } });
        table('tDaily', ['Ngày', 'Số đơn', 'Doanh thu'], d.daily.filter(function (p) { return p.orders > 0; })
              .map(function (p) { return [p.label, p.orders, vnd(p.revenue)]; }));

        barChart('cMonthly', d.monthly.map(function (p) { return p.label; }), d.monthly.map(function (p) { return p.revenue; }),
                 { after: function (i) { return d.monthly[i].orders + ' đơn'; } });
        table('tMonthly', ['Tháng', 'Số đơn', 'Doanh thu'], d.monthly.map(function (p) { return [p.label, p.orders, vnd(p.revenue)]; }));

        barChart('cLevel', d.byLevel.map(function (l) { return l.name; }), d.byLevel.map(function (l) { return l.revenue; }),
                 { horizontal: true, after: function (i) { return d.byLevel[i].quantity + ' cuốn'; } });
        table('tLevel', ['Cấp học', 'Số cuốn', 'Doanh thu'], d.byLevel.map(function (l) { return [esc(l.name), l.quantity, vnd(l.revenue)]; }));

        document.getElementById('tTop').innerHTML = d.topBooks.length === 0
            ? '<tr><td colspan="6" class="muted">Chưa có đơn giao thành công trong khoảng này.</td></tr>'
            : d.topBooks.map(function (b, i) {
                return '<tr><td>' + (i + 1) + '</td><td><img class="thumb" alt="" src="' + coverBase + encodeURIComponent(b.image || 'noimage.png') + '" /></td>' +
                       '<td class="title"><a href="' + bookUrl + b.id + '">' + esc(b.title) + '</a></td><td>' + esc(b.categoryName) + '</td>' +
                       '<td class="num"><b>' + b.quantity + '</b></td><td class="num">' + vnd(b.revenue) + '</td></tr>';
            }).join('');
    }

    var from = document.getElementById('dFrom'), to = document.getElementById('dTo'), err = document.getElementById('dErr');
    function load() {
        err.hidden = true;
        var q = '?from=' + encodeURIComponent(from.value) + '&to=' + encodeURIComponent(to.value);
        if (history.replaceState) history.replaceState(null, '', location.pathname + q);
        fetch(api + q, { credentials: 'same-origin', headers: { 'Accept': 'application/json' } })
            .then(function (r) { return r.json().then(function (j) { if (!r.ok) throw new Error(j.error || 'Không tải được số liệu.'); return j; }); })
            .then(function (d) { from.value = d.from.substring(0, 10); to.value = d.to.substring(0, 10); render(d); })
            .catch(function (e) { err.textContent = e.message; err.hidden = false; });
    }
    function range(days) { var t = new Date(); var f = new Date(); f.setDate(t.getDate() - days + 1); from.value = iso(f); to.value = iso(t); load(); }

    document.getElementById('dApply').addEventListener('click', load);
    document.querySelectorAll('.dash-quick button').forEach(function (b) {
        b.addEventListener('click', function () {
            var r = b.getAttribute('data-range');
            if (r === 'month') { var t = new Date(); from.value = iso(new Date(t.getFullYear(), t.getMonth(), 1)); to.value = iso(t); load(); }
            else range(parseInt(b.getAttribute('data-days') || r, 10));
        });
    });
    if (!hasChart) {
        err.textContent = 'Không nạp được thư viện biểu đồ (Chart.js từ mạng). Số liệu vẫn có ở các bảng bên dưới.';
        err.className = 'alert alert--warning'; err.hidden = false;
        document.querySelectorAll('.chart-table').forEach(function (d) { d.open = true; });
    }
    var p = new URLSearchParams(location.search);
    from.value = p.get('from') || ''; to.value = p.get('to') || '';
    load();
})();
function exportDashCsv() {
    var f = document.getElementById('dFrom').value;
    var t = document.getElementById('dTo').value;
    var q = '?export=csv' + (f ? '&from=' + encodeURIComponent(f) : '') + (t ? '&to=' + encodeURIComponent(t) : '');
    window.location.href = '<%= ResolveUrl("~/admin/Dashboard.aspx") %>' + q;
}
</script>
</asp:Content>
