<%@ Page Title="Sách – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="Books.aspx.cs" Inherits="AdminBooksPage" %>
<%-- R15: loc theo lop / tu khoa / trang thai; an - hien - xoa (tung dong va hang loat); canh bao ton kho < 10. --%>

<asp:Content ContentPlaceHolderID="pageTitle" runat="server">Sách</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <asp:Literal ID="litMsg" runat="server" />
    <asp:Literal ID="litLow" runat="server" />

    <asp:Panel ID="pnlFilter" runat="server" CssClass="card toolbar" DefaultButton="btnFilter">
        <div class="field">
            <label class="field__label" for="<%= ddlCat.ClientID %>">Lớp / nhóm</label>
            <asp:DropDownList ID="ddlCat" runat="server" CssClass="select" />
        </div>
        <div class="field">
            <label class="field__label" for="<%= ddlStatus.ClientID %>">Trạng thái</label>
            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="select">
                <asp:ListItem Value="" Text="Tất cả" />
                <asp:ListItem Value="dang-ban" Text="Đang bán" />
                <asp:ListItem Value="dang-an" Text="Đang ẩn" />
                <asp:ListItem Value="sap-het" Text="Sắp hết hàng (< 10)" />
            </asp:DropDownList>
        </div>
        <div class="field grow">
            <label class="field__label" for="<%= txtKey.ClientID %>">Tìm (tên, mã, tác giả)</label>
            <asp:TextBox ID="txtKey" runat="server" CssClass="input" MaxLength="100" placeholder="vd. toan 6, #12" />
        </div>
        <asp:Button ID="btnFilter" runat="server" CssClass="btn btn--secondary" Text="Lọc" OnClick="btnFilter_Click" CausesValidation="false" />
        <span class="toolbar__spacer"></span>
        <a class="btn btn--cta" href="<%= ResolveUrl("~/admin/BookEdit.aspx") %>">+ Thêm sách</a>
    </asp:Panel>

    <div class="admin-table-wrap">
        <table class="admin-table">
            <thead>
                <tr>
                    <th class="chk"><input type="checkbox" data-check-all="book" aria-label="Chọn tất cả" /></th>
                    <th></th><th>Tên sách</th><th>Lớp</th><th class="num">Giá</th><th class="num">Tồn kho</th><th class="num">Lượt xem</th><th>Trạng thái</th><th></th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptRows" runat="server" OnItemCommand="rptRows_ItemCommand">
                    <ItemTemplate>
                        <tr class="<%# (bool)Eval("IsHidden") ? "is-hidden" : "" %>">
                            <td class="chk" data-check="book"><asp:CheckBox ID="chk" runat="server" /><asp:HiddenField ID="hfRowId" runat="server" Value='<%# Eval("Id") %>' /></td>
                            <td><img class="thumb" src="<%#: ResolveUrl(Format.CoverUrl(Eval("Image"))) %>" alt="" loading="lazy" /></td>
                            <td class="title"><a href="<%# ResolveUrl("~/admin/BookEdit.aspx?id=" + Eval("Id")) %>"><%#: Eval("Title") %></a><br /><span class="muted">#<%# Eval("Id") %></span></td>
                            <td><span class="chip chip--<%#: Eval("LevelCode") %>"><%#: Eval("CategoryName") %></span></td>
                            <td class="num"><%#: Format.Money(Eval("Price")) %></td>
                            <td class="num <%# (bool)Eval("IsLowStock") ? "stock-low" : "" %>"><%# Eval("Stock") %><%# (bool)Eval("IsLowStock") ? " ⚠" : "" %></td>
                            <td class="num"><%# Eval("Views") %></td>
                            <td><span class="pill <%# (bool)Eval("IsHidden") ? "pill--off" : "pill--on" %>"><%# (bool)Eval("IsHidden") ? "Đang ẩn" : "Đang bán" %></span></td>
                            <td>
                                <div class="row-actions">
                                    <a href="<%# ResolveUrl("~/admin/BookEdit.aspx?id=" + Eval("Id")) %>">Sửa</a>
                                    <asp:LinkButton runat="server" CommandName='<%# (bool)Eval("IsHidden") ? "show" : "hide" %>' CommandArgument='<%# Eval("Id") %>' CausesValidation="false"><%# (bool)Eval("IsHidden") ? "Hiện" : "Ẩn" %></asp:LinkButton>
                                    <asp:LinkButton runat="server" CssClass="danger" CommandName="delete" CommandArgument='<%# Eval("Id") %>' CausesValidation="false"
                                        OnClientClick='<%# "return confirm(\"Xóa sách “" + HttpUtility.JavaScriptStringEncode((string)Eval("Title")) + "”? Không hoàn tác được.\");" %>'>Xóa</asp:LinkButton>
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
        <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false"><p class="empty" style="padding:var(--sp-6)">Không có sách nào khớp bộ lọc.</p></asp:PlaceHolder>
        <div class="bulkbar">
            <span><asp:Literal ID="litCount" runat="server" /> · Với các dòng đã chọn:</span>
            <asp:Button ID="btnBulkShow" runat="server" CssClass="btn btn--secondary btn--sm" Text="Hiện" CausesValidation="false" OnClick="btnBulk_Click" CommandName="show" OnClientClick="return adminBulk(this, 'book');" />
            <asp:Button ID="btnBulkHide" runat="server" CssClass="btn btn--secondary btn--sm" Text="Ẩn" CausesValidation="false" OnClick="btnBulk_Click" CommandName="hide" OnClientClick="return adminBulk(this, 'book');" />
            <asp:Button ID="btnBulkDelete" runat="server" CssClass="btn btn--danger btn--sm" Text="Xóa" CausesValidation="false" OnClick="btnBulk_Click" CommandName="delete"
                data-confirm="Xóa {n} sách đã chọn? Sách đã có trong đơn hàng sẽ được giữ lại." OnClientClick="return adminBulk(this, 'book');" />
        </div>
    </div>
    <asp:Literal ID="litPager" runat="server" />
</asp:Content>
