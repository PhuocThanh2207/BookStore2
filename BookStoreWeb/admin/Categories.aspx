<%@ Page Title="Danh mục – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="Categories.aspx.cs" Inherits="AdminCategoriesPage" %>
<%-- R14 (bai mau Chuong 7): chon cap hoc -> danh sach lop; them / sua / xoa; xoa hang loat co hoi lai.
     Khong xoa danh muc con sach hoac con lop ben trong. --%>

<asp:Content ContentPlaceHolderID="pageTitle" runat="server">Danh mục sách</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <asp:Literal ID="litMsg" runat="server" />

    <div class="card toolbar">
        <div class="field">
            <label class="field__label" for="<%= ddlParent.ClientID %>">Đang xem</label>
            <asp:DropDownList ID="ddlParent" runat="server" CssClass="select" AutoPostBack="true" OnSelectedIndexChanged="ddlParent_Changed" />
        </div>
        <span class="toolbar__spacer"></span>
        <asp:Button ID="btnNew" runat="server" CssClass="btn btn--cta" Text="+ Thêm danh mục" OnClick="btnNew_Click" CausesValidation="false" />
    </div>

    <asp:Panel ID="pnlEdit" runat="server" CssClass="card" Visible="false" DefaultButton="btnSave">
        <h2 style="font-size:var(--fs-lg)"><asp:Literal ID="litEditTitle" runat="server" /></h2>
        <asp:HiddenField ID="hfId" runat="server" />
        <div class="form-grid">
            <div class="field">
                <label class="field__label" for="<%= txtName.ClientID %>">Tên danh mục <span class="req">*</span></label>
                <asp:TextBox ID="txtName" runat="server" CssClass="input" MaxLength="200" />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ValidationGroup="cat" CssClass="validator" Display="Dynamic" ErrorMessage="Vui lòng nhập tên." />
            </div>
            <div class="field">
                <label class="field__label" for="<%= txtPos.ClientID %>">Thứ tự hiển thị <span class="req">*</span></label>
                <asp:TextBox ID="txtPos" runat="server" CssClass="input" TextMode="Number" min="1" max="255" />
                <asp:RangeValidator runat="server" ControlToValidate="txtPos" ValidationGroup="cat" Type="Integer" MinimumValue="1" MaximumValue="255"
                    CssClass="validator" Display="Dynamic" ErrorMessage="Thứ tự từ 1 đến 255." />
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPos" ValidationGroup="cat" CssClass="validator" Display="Dynamic" ErrorMessage="Vui lòng nhập thứ tự." />
            </div>
            <div class="field field--wide">
                <label class="check"><asp:CheckBox ID="chkHidden" runat="server" /> Ẩn danh mục (khách không thấy, sách bên trong cũng ẩn theo)</label>
            </div>
        </div>
        <div class="form-actions">
            <asp:Button ID="btnSave" runat="server" CssClass="btn btn--primary" Text="Lưu" ValidationGroup="cat" OnClick="btnSave_Click" />
            <asp:Button ID="btnCancelEdit" runat="server" CssClass="btn btn--ghost" Text="Hủy" CausesValidation="false" OnClick="btnCancelEdit_Click" />
        </div>
    </asp:Panel>

    <div class="admin-table-wrap">
        <table class="admin-table">
            <thead>
                <tr>
                    <th class="chk"><input type="checkbox" data-check-all="cat" aria-label="Chọn tất cả" /></th>
                    <th>Mã</th><th>Tên</th><th class="num">Thứ tự</th>
                    <% if (IsRoot) { %><th class="num">Số lớp</th><% } %>
                    <th class="num">Số sách</th><th>Trạng thái</th><th></th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptRows" runat="server" OnItemCommand="rptRows_ItemCommand">
                    <ItemTemplate>
                        <tr class="<%# (bool)Eval("IsHidden") ? "is-hidden" : "" %>">
                            <td class="chk" data-check="cat"><asp:CheckBox ID="chk" runat="server" /><asp:HiddenField ID="hfRowId" runat="server" Value='<%# Eval("Id") %>' /></td>
                            <td><%# Eval("Id") %></td>
                            <td class="title">
                                <%# IsRoot ? "<a href=\"" + ResolveUrl("~/admin/Categories.aspx?parent=" + Eval("Id")) + "\">" + Server.HtmlEncode((string)Eval("Name")) + " ›</a>"
                                           : Server.HtmlEncode((string)Eval("Name")) %>
                            </td>
                            <td class="num"><%# Eval("Position") %></td>
                            <%# IsRoot ? "<td class=\"num\">" + Eval("ChildCount") + "</td>" : "" %>
                            <td class="num"><a href="<%# ResolveUrl("~/admin/Books.aspx?cat=" + Eval("Id")) %>"><%# Eval("BookCount") %></a></td>
                            <td><span class="pill <%# (bool)Eval("IsHidden") ? "pill--off" : "pill--on" %>"><%# (bool)Eval("IsHidden") ? "Đang ẩn" : "Đang hiện" %></span></td>
                            <td>
                                <div class="row-actions">
                                    <asp:LinkButton runat="server" CommandName="edit" CommandArgument='<%# Eval("Id") %>' CausesValidation="false">Sửa</asp:LinkButton>
                                    <asp:LinkButton runat="server" CssClass="danger" CommandName="delete" CommandArgument='<%# Eval("Id") %>' CausesValidation="false"
                                        OnClientClick='<%# "return confirm(\"Xóa danh mục “" + HttpUtility.JavaScriptStringEncode((string)Eval("Name")) + "”?\");" %>'>Xóa</asp:LinkButton>
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
        <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false"><p class="empty" style="padding:var(--sp-6)">Chưa có danh mục nào ở đây.</p></asp:PlaceHolder>
        <div class="bulkbar">
            Với các dòng đã chọn:
            <asp:Button ID="btnBulkDelete" runat="server" CssClass="btn btn--danger btn--sm" Text="Xóa mục đã chọn" CausesValidation="false" OnClick="btnBulkDelete_Click"
                data-confirm="Xóa {n} danh mục đã chọn? Danh mục còn sách hoặc còn lớp sẽ được giữ lại." OnClientClick="return adminBulk(this, 'cat');" />
        </div>
    </div>
</asp:Content>
