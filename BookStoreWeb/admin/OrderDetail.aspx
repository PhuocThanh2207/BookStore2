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
                <% if (O.IsCancelRequested) { %><span class="pill pill--bad">⚠ Khách yêu cầu hủy</span><% } %>
                <span class="pill <%= O.PaymentStatus == 1 ? "pill--on" : O.PaymentStatus == 2 ? "pill--bad" : "pill--off" %>"><%: O.PaymentMethodName %> · <%: O.PaymentStatusName %></span>
                <p class="muted" style="margin:var(--sp-2) 0 0">Đặt lúc <%= O.CreatedAt.ToString("HH:mm, dd/MM/yyyy") %> · tài khoản @<%: O.Username %></p>
            </div>
            <div class="form-actions">
                <asp:Button ID="btnPaid" runat="server" CssClass="btn btn--cta" Text="✓ Đã nhận tiền chuyển khoản" OnClick="btnPaid_Click" CausesValidation="false" />
                <asp:Button ID="btnNext" runat="server" CssClass="btn btn--primary" OnClick="btnNext_Click" CausesValidation="false" />
                <asp:PlaceHolder ID="phCancelBtn" runat="server">
                    <button type="button" class="btn btn--danger" onclick="openAdminCancel()">Hủy đơn</button>
                </asp:PlaceHolder>
                <a class="btn btn--ghost" href="<%= Html.Query("~/Invoice.aspx", "id", O.Id) %>" target="_blank" rel="noopener">🧾 Hóa đơn</a>
            </div>
        </div>

        <asp:PlaceHolder ID="phCancelModal" runat="server">
            <div id="adminCancelModal" style="display:none;position:fixed;inset:0;z-index:1000;background:rgba(15,23,42,.45);place-items:center;padding:16px">
                <div class="card" style="width:min(94vw,460px);display:grid;gap:12px">
                    <h2 style="margin:0;font-size:var(--fs-lg)">Chọn lý do hủy đơn #<%= O.Id %></h2>
                    <p class="muted" style="margin:0;font-size:var(--fs-sm)">Bắt buộc chọn lý do để lưu lịch sử và thông báo cho khách:</p>
                    <div style="display:grid;gap:8px;font-size:var(--fs-sm)">
                        <label style="display:flex;align-items:center;gap:8px;cursor:pointer"><input type="radio" name="admCancelOpt" value="Khách hàng yêu cầu hủy đơn" /> Khách hàng yêu cầu hủy đơn</label>
                        <label style="display:flex;align-items:center;gap:8px;cursor:pointer"><input type="radio" name="admCancelOpt" value="Sách tạm hết hàng trong kho" /> Sách tạm hết hàng trong kho</label>
                        <label style="display:flex;align-items:center;gap:8px;cursor:pointer"><input type="radio" name="admCancelOpt" value="Không liên hệ được với người nhận" /> Không liên hệ được với người nhận</label>
                        <label style="display:flex;align-items:center;gap:8px;cursor:pointer"><input type="radio" name="admCancelOpt" value="Đơn hàng chưa hoàn tất thanh toán" /> Đơn hàng chưa hoàn tất thanh toán</label>
                        <label style="display:flex;align-items:center;gap:8px;cursor:pointer"><input type="radio" name="admCancelOpt" value="__other__" /> Lý do khác</label>
                    </div>
                    <input id="txtAdmOther" type="text" class="input" maxlength="250" placeholder="Nhập lý do khác…" style="display:none" />
                    <p id="admCancelErr" class="field__error" style="display:none;margin:0"></p>
                    <asp:HiddenField ID="hfCancelReason" runat="server" />
                    <div style="display:flex;justify-content:flex-end;gap:8px;padding-top:4px">
                        <button type="button" class="btn btn--secondary btn--sm" onclick="closeAdminCancel()">Đóng</button>
                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn--danger btn--sm" Text="Xác nhận hủy đơn" OnClick="btnCancel_Click" CausesValidation="false"
                            OnClientClick="return submitAdminCancel();" />
                    </div>
                </div>
            </div>
            <script>
                function openAdminCancel() { var m = document.getElementById('adminCancelModal'); if (m) m.style.display = 'grid'; }
                function closeAdminCancel() { var m = document.getElementById('adminCancelModal'); if (m) m.style.display = 'none'; }
                document.addEventListener('change', function (e) {
                    if (e.target && e.target.name === 'admCancelOpt') {
                        document.getElementById('txtAdmOther').style.display = e.target.value === '__other__' ? 'block' : 'none';
                        document.getElementById('admCancelErr').style.display = 'none';
                    }
                });
                function submitAdminCancel() {
                    var sel = document.querySelector('input[name="admCancelOpt"]:checked');
                    var err = document.getElementById('admCancelErr');
                    if (!sel) { err.textContent = 'Vui lòng chọn lý do hủy đơn.'; err.style.display = 'block'; return false; }
                    var val = sel.value;
                    if (val === '__other__') {
                        val = (document.getElementById('txtAdmOther').value || '').trim();
                        if (!val) { err.textContent = 'Vui lòng nhập cụ thể lý do hủy đơn.'; err.style.display = 'block'; return false; }
                    }
                    document.getElementById('<%= hfCancelReason.ClientID %>').value = val;
                    return true;
                }
            </script>
        </asp:PlaceHolder>
        <asp:PlaceHolder ID="phCancelRequest" runat="server" Visible="false">
            <div class="alert alert--warning" style="display:flex;flex-wrap:wrap;align-items:center;justify-content:space-between;gap:12px">
                <div>
                    <b>⚠ Khách hàng yêu cầu hủy đơn #<%= O.Id %></b><br />
                    Lý do khách chọn: <b><%: O.CancelReason %></b>
                </div>
                <div style="display:flex;gap:8px;flex-wrap:wrap">
                    <asp:Button ID="btnApproveCancel" runat="server" CssClass="btn btn--danger btn--sm" Text="✓ Xác nhận hủy đơn"
                        OnClick="btnApproveCancel_Click" CausesValidation="false"
                        OnClientClick="return confirm('Xác nhận HỦY đơn hàng này và hoàn lại tồn kho cho khách?');" />
                    <asp:Button ID="btnRejectCancel" runat="server" CssClass="btn btn--secondary btn--sm" Text="✕ Từ chối hủy (giữ đơn)"
                        OnClick="btnRejectCancel_Click" CausesValidation="false"
                        OnClientClick="return confirm('Từ chối yêu cầu hủy và giữ lại đơn hàng để tiếp tục xử lý?');" />
                </div>
            </div>
        </asp:PlaceHolder>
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
