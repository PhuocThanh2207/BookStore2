<%@ Page Title="Đặt hàng – Nhà Sách SGK" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="Checkout.aspx.cs" Inherits="CheckoutPage" %>
<%-- Dat hang (R8): nhap nguoi nhan, chon cach thanh toan, xac nhan. --%>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Catalog.css") %>" />
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Account.css") %>" />
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Orders.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <nav class="crumbs" aria-label="Vị trí">
        <a href="<%= ResolveUrl("~/") %>">Trang chủ</a><a href="<%= ResolveUrl("~/Cart.aspx") %>">Giỏ hàng</a><span aria-current="page">Đặt hàng</span>
    </nav>

    <ol class="checkout-steps" aria-label="Các bước">
        <li class="done">Giỏ hàng</li><li class="current">Thông tin giao hàng</li><li>Hoàn tất</li>
    </ol>

    <asp:Literal ID="litMsg" runat="server" />

    <div class="checkout">
        <asp:Panel ID="pnlForm" runat="server" CssClass="checkout__main" DefaultButton="btnPlace">
            <section class="card">
                <h2>1. Người nhận</h2>
                <div class="form-grid">
                    <div class="field">
                        <label class="field__label" for="<%= txtName.ClientID %>">Họ tên người nhận <span class="req">*</span></label>
                        <asp:TextBox ID="txtName" runat="server" ValidateRequestMode="Disabled" CssClass="input" MaxLength="100" autocomplete="name" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập tên người nhận." />
                    </div>
                    <div class="field">
                        <label class="field__label" for="<%= txtPhone.ClientID %>">Số điện thoại <span class="req">*</span></label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="input" TextMode="Phone" MaxLength="11" autocomplete="tel" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPhone" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập số điện thoại." />
                        <asp:RegularExpressionValidator runat="server" ControlToValidate="txtPhone" CssClass="validator" Display="Dynamic" SetFocusOnError="true"
                            ValidationExpression="^\s*0\d{9,10}\s*$" ErrorMessage="Số điện thoại gồm 10–11 số, bắt đầu bằng 0." />
                    </div>
                    <div class="field field--wide">
                        <label class="field__label" for="<%= txtAddress.ClientID %>">Địa chỉ giao hàng <span class="req">*</span></label>
                        <asp:TextBox ID="txtAddress" runat="server" ValidateRequestMode="Disabled" CssClass="input" MaxLength="200" autocomplete="street-address" placeholder="Số nhà, đường, phường/xã, quận/huyện, tỉnh" />
                        <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAddress" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập địa chỉ giao hàng." />
                    </div>
                    <div class="field field--wide">
                        <label class="field__label" for="<%= txtNote.ClientID %>">Ghi chú cho cửa hàng</label>
                        <asp:TextBox ID="txtNote" runat="server" ValidateRequestMode="Disabled" CssClass="textarea" TextMode="MultiLine" Rows="2" MaxLength="500" placeholder="Ví dụ: giao giờ hành chính, gọi trước khi giao…" />
                    </div>
                    <div class="field field--wide">
                        <label style="display:flex;align-items:center;gap:8px;font-size:var(--fs-sm);cursor:pointer">
                            <asp:CheckBox ID="chkSaveAddr" runat="server" Checked="true" />
                            <span>Lưu số điện thoại và địa chỉ này làm mặc định cho các lần mua sau</span>
                        </label>
                    </div>
                </div>
            </section>

            <section class="card">
                <h2>2. Cách thanh toán</h2>
                <div class="pay-options" role="radiogroup">
                    <label class="pay-option">
                        <asp:RadioButton ID="rbCod" runat="server" GroupName="pay" Checked="true" />
                        <span><b>Trả tiền khi nhận hàng (COD)</b><br /><span class="muted">Kiểm tra sách rồi mới trả tiền cho người giao.</span></span>
                    </label>
                    <label class="pay-option">
                        <asp:RadioButton ID="rbOnline" runat="server" GroupName="pay" />
                        <span><b>Thanh toán trực tuyến (chuyển khoản mã QR)</b> <span class="chip chip--new">VietQR</span><br />
                            <span class="muted"><%= OnlineReady ? "Đặt hàng xong sẽ hiện mã QR. Quét bằng app ngân hàng, số tiền và nội dung được điền sẵn."
                                : "Cửa hàng chưa khai báo tài khoản nhận tiền nên tạm thời chưa dùng được." %></span></span>
                    </label>
                </div>
            </section>
        </asp:Panel>

        <aside class="card checkout__sum">
            <h2>Đơn hàng (<%= Data.TotalQuantity %> cuốn)</h2>
            <ul class="mini-lines">
                <asp:Repeater ID="rptLines" runat="server">
                    <ItemTemplate>
                        <li>
                            <img src="<%#: ResolveUrl(Format.CoverUrl(Eval("Image"))) %>" alt="" loading="lazy" />
                            <span class="mini-lines__title"><%#: Eval("Title") %><br /><span class="muted">× <%# Eval("Quantity") %></span></span>
                            <span class="mini-lines__price"><%#: Format.Money(Eval("LineTotal")) %></span>
                        </li>
                    </ItemTemplate>
                </asp:Repeater>
            </ul>
            <dl class="sum-table">
                <dt>Tạm tính</dt><dd><%: Format.Money(Data.Subtotal) %></dd>
                <dt>Phí giao hàng</dt><dd class="text-success">Miễn phí</dd>
                <dt class="sum-table__grand">Tổng thanh toán</dt><dd class="sum-table__grand price price--lg"><%: Format.Money(Data.Subtotal) %></dd>
            </dl>
            <asp:Button ID="btnPlace" runat="server" Text="Xác nhận đặt hàng" CssClass="btn btn--cta btn--lg btn--block" OnClick="btnPlace_Click"
                UseSubmitBehavior="false"
                OnClientClick="if (typeof Page_ClientValidate === 'function' &amp;&amp; !Page_ClientValidate()) return false; this.disabled = true; this.value = 'Đang đặt hàng…';" />
            <p class="muted checkout__hint">Bấm đặt hàng là bạn đồng ý để cửa hàng gọi xác nhận đơn.</p>
            <a class="cart__more" href="<%= ResolveUrl("~/Cart.aspx") %>">← Sửa giỏ hàng</a>
        </aside>
    </div>
</asp:Content>
