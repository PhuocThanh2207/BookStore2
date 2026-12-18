<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Invoice.aspx.cs" Inherits="InvoicePage" %>
<!DOCTYPE html>
<%-- Hoa don in duoc (R11): trang rieng, khong dung MasterPage. Chu don hoac quan tri vien moi xem duoc. --%>
<html lang="vi">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Hóa đơn</title>
    <link href="https://fonts.googleapis.com/css2?family=Be+Vietnam+Pro:wght@400;600;700;800&display=swap&subset=vietnamese" rel="stylesheet" />
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/tokens.css") %>" />
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Invoice.css") %>" />
</head>
<body>
    <asp:PlaceHolder ID="phFound" runat="server">
    <div class="toolbar">
        <a href="<%= Html.Query("~/OrderDetail.aspx", "id", O.Id) %>">← Về đơn hàng</a>
        <button type="button" onclick="window.print()">In hóa đơn</button>
    </div>

    <main class="invoice">
        <header class="invoice__head">
            <div class="brand">
                <img src="<%= ResolveUrl("~/Layout/img/cu-bong.svg") %>" alt="" width="54" />
                <div><strong>Nhà Sách SGK</strong><br /><span>Cao Lãnh – Đồng Tháp · 0900 000 001 · admin@sgk.vn</span></div>
            </div>
            <div class="invoice__no">
                <h1>HÓA ĐƠN BÁN HÀNG</h1>
                <span>Số: <b>HD<%= O.Id.ToString("000000") %></b></span><br />
                <span>Ngày: <%= O.CreatedAt.ToString("dd/MM/yyyy HH:mm") %></span>
            </div>
        </header>

        <section class="invoice__parties">
            <div>
                <h2>Người nhận</h2>
                <p><b><%: O.RecipientName %></b><br />ĐT: <%: O.Phone %><br /><%: O.Address %></p>
            </div>
            <div>
                <h2>Đơn hàng</h2>
                <p>Mã đơn: <b>#<%= O.Id %></b><br />Trạng thái: <%: O.StatusName %><br /><%: O.PaymentMethodName %> – <%: O.PaymentStatusName %></p>
            </div>
        </section>

        <table class="invoice__table">
            <thead><tr><th>STT</th><th>Tên sách</th><th class="num">SL</th><th class="num">Đơn giá</th><th class="num">Thành tiền</th></tr></thead>
            <tbody>
                <asp:Repeater ID="rptLines" runat="server">
                    <ItemTemplate>
                        <tr><td><%# Container.ItemIndex + 1 %></td><td><%#: Eval("Title") %></td><td class="num"><%# Eval("Quantity") %></td>
                            <td class="num"><%#: Format.Money(Eval("UnitPrice")) %></td><td class="num"><%#: Format.Money(Eval("LineTotal")) %></td></tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
            <tfoot>
                <tr><td colspan="4">Phí giao hàng</td><td class="num">0đ</td></tr>
                <tr class="grand"><td colspan="4">TỔNG CỘNG (<%= O.TotalQuantity %> cuốn)</td><td class="num"><%: Format.Money(O.Total) %></td></tr>
            </tfoot>
        </table>

        <% if (!string.IsNullOrEmpty(O.Note)) { %><p class="invoice__note"><b>Ghi chú:</b> <%: O.Note %></p><% } %>

        <footer class="invoice__sign">
            <div><b>Người mua hàng</b><br /><i>(Ký, ghi rõ họ tên)</i></div>
            <div><b>Người bán hàng</b><br /><i>(Ký, ghi rõ họ tên)</i></div>
        </footer>
        <p class="invoice__thanks">Cảm ơn bạn đã mua sách tại Nhà Sách SGK.</p>
    </main>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phNotFound" runat="server" Visible="false">
        <main class="invoice"><h1>Không tìm thấy hóa đơn</h1><p><a href="<%= ResolveUrl("~/Orders.aspx") %>">← Đơn hàng của tôi</a></p></main>
    </asp:PlaceHolder>
</body>
</html>
