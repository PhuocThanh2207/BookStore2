<%@ Page Title="Xử lý đơn – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="OrderDetail.aspx.cs" Inherits="AdminOrderDetailPage" %>
<%-- R16: chi hien nut buoc ke tiep + Huy; hien trang thai thanh toan. Doi trang thai -> email cho khach. --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Orders.css") %>" />
</asp:Content>
<asp:Content ContentPlaceHolderID="pageTitle" runat="server">Đơn #<asp:Literal ID="litId" runat="server" /></asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <asp:Literal ID="litMsg" runat="server" />

    <asp:PlaceHolder ID="phFound" runat="server">
        <div class="card order-admin-head">
            <div>
                <span class="chip status--<%= O.Status %>"><%: O.StatusName %></span>
                <span class="pill <%= O.PaymentStatus == 1 ? "pill--on" : O.PaymentStatus == 2 ? "pill--bad" : "pill--off" %>"><%: O.PaymentMethodName %> · <%: O.PaymentStatusName %></span>
                <p class="muted" style="margin:var(--sp-2) 0 0">Đặt lúc <%= O.CreatedAt.ToString("HH:mm, dd/MM/yyyy") %> · tài khoản @<%: O.Username %></p>
            </div>
            <div class="form-actions">
                <asp:Button ID="btnPaid" runat="server" CssClass="btn btn--cta" Text="✓ Đã nhận tiền chuyển khoản" OnClick="btnPaid_Click" CausesValidation="false" />
                <asp:Button ID="btnNext" runat="server" CssClass="btn btn--primary" OnClick="btnNext_Click" CausesValidation="false" />
                <asp:HiddenField ID="hfCancelReason" runat="server" />
                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn--danger" Text="Hủy đơn" OnClick="btnCancel_Click" CausesValidation="false"
                    OnClientClick="var r = prompt('Nhập lý do hủy đơn (lưu vào lịch sử & gửi khách):', 'Hết hàng hoặc khách yêu cầu hủy'); if (r === null) return false; document.getElementById(this.id.replace('btnCancel','hfCancelReason')).value = r; return true;" />
                <a class="btn btn--ghost" href="<%= Html.Query("~/Invoice.aspx", "id", O.Id) %>" target="_blank" rel="noopener">🧾 Hóa đơn</a>
            </div>
        </div>
        <asp:Literal ID="litWait" runat="server" />

        <div class="card order-progress"><asp:Literal ID="litSteps" runat="server" /></div>

        <div class="order-detail">
            <section class="card">
                <h2>Sách trong đơn</h2>
                <ul class="mini-lines mini-lines--lg">
                    <asp:Repeater ID="rptLines" runat="server">
                        <ItemTemplate>
                            <li>
                                <img src="<%#: ResolveUrl(Format.CoverUrl(Eval("Image"))) %>" alt="" loading="lazy" />
                                <span class="mini-lines__title"><a href="<%# ResolveUrl("~/admin/BookEdit.aspx?id=" + Eval("BookId")) %>"><%#: Eval("Title") %></a><br />
                                    <span class="muted"><%#: Format.Money(Eval("UnitPrice")) %> × <%# Eval("Quantity") %></span></span>
                                <span class="mini-lines__price"><%#: Format.Money(Eval("LineTotal")) %></span>
                            </li>
                        </ItemTemplate>
                    </asp:Repeater>
                </ul>
                <dl class="sum-table">
                    <dt class="sum-table__grand">Tổng cộng (<%= O.TotalQuantity %> cuốn)</dt><dd class="sum-table__grand price price--lg"><%: Format.Money(O.Total) %></dd>
                </dl>
            </section>
            <aside class="card order-ship">
                <h2>Giao tới</h2>
                <p><b><%: O.RecipientName %></b><br /><a href="tel:<%: O.Phone %>"><%: O.Phone %></a><br /><%: O.Address %></p>
                <% if (!string.IsNullOrEmpty(O.Note)) { %><h3>Ghi chú của khách</h3><p class="muted"><%: O.Note %></p><% } %>
                <% if (O.Status == 5 && !string.IsNullOrEmpty(O.CancelReason)) { %><div class="alert alert--warning"><b>Lý do hủy đơn:</b> <%: O.CancelReason %></div><% } %>
                <h3>Đánh giá</h3>
                <% if (O.Review != null) { %>
                    <p><span class="stars" style="--v:<%= O.Review.Stars %>" aria-label="<%= O.Review.Stars %> trên 5 sao"></span> <b><%= O.Review.Stars %>/5</b><br />
                       <span class="muted"><%: O.Review.Content ?? "(không có nhận xét)" %></span></p>
                <% } else { %><p class="muted">Chưa có đánh giá.</p><% } %>
                <a class="cart__more" href="<%= ResolveUrl("~/admin/Orders.aspx") %>">← Tất cả đơn hàng</a>
            </aside>
        </div>
    </asp:PlaceHolder>
</asp:Content>
