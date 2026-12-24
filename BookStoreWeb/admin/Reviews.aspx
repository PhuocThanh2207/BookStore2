<%@ Page Title="Đánh giá – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="Reviews.aspx.cs" Inherits="AdminReviewsPage" %>
<%-- Quan ly danh gia: xem, an/hien nhan xet spam va phan hoi cua cua hang. --%>

<asp:Content ContentPlaceHolderID="pageTitle" runat="server">Quản lý đánh giá</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <asp:Literal ID="litMsg" runat="server" />

    <div class="card toolbar">
        <div class="form-actions">
            <a class="btn <%= Filter == "" ? "btn--primary" : "btn--ghost" %> btn--sm" href="<%= ResolveUrl("~/admin/Reviews.aspx") %>">Tất cả</a>
            <a class="btn <%= Filter == "unreplied" ? "btn--primary" : "btn--ghost" %> btn--sm" href="<%= ResolveUrl("~/admin/Reviews.aspx?f=unreplied") %>">Chưa phản hồi</a>
            <a class="btn <%= Filter == "visible" ? "btn--primary" : "btn--ghost" %> btn--sm" href="<%= ResolveUrl("~/admin/Reviews.aspx?f=visible") %>">Đang hiện</a>
            <a class="btn <%= Filter == "hidden" ? "btn--primary" : "btn--ghost" %> btn--sm" href="<%= ResolveUrl("~/admin/Reviews.aspx?f=hidden") %>">Đang ẩn</a>
        </div>
        <span class="muted" style="margin-left:auto;font-size:var(--fs-sm)">Tổng: <b><%= Total %></b> đánh giá</span>
    </div>

    <div class="admin-table-wrap">
        <table class="admin-table">
            <thead><tr><th>Đơn / Khách</th><th>Số sao</th><th>Nhận xét &amp; Phản hồi</th><th>Trạng thái</th><th></th></tr></thead>
            <tbody>
                <asp:Repeater ID="rptRows" runat="server" OnItemCommand="rptRows_ItemCommand">
                    <ItemTemplate>
                        <tr class="<%# (bool)Eval("IsHidden") ? "is-hidden" : "" %>">
                            <td>
                                <a href="<%# ResolveUrl("~/admin/OrderDetail.aspx?id=" + Eval("OrderId")) %>"><b>Đơn #<%# Eval("OrderId") %></b></a><br />
                                <span class="muted">@<%#: Eval("Username") %> · <%# ((DateTime)Eval("CreatedAt")).ToString("dd/MM/yyyy") %></span>
                            </td>
                            <td style="white-space:nowrap"><b><%# Eval("Stars") %> ★</b></td>
                            <td style="min-width:280px">
                                <div><%#: string.IsNullOrEmpty((string)Eval("Content")) ? "(không có nhận xét)" : (string)Eval("Content") %></div>
                                <asp:PlaceHolder runat="server" Visible='<%# !string.IsNullOrEmpty((string)Eval("AdminReply")) %>'>
                                    <div style="margin-top:6px;padding:6px 8px;border-left:3px solid var(--c-primary);background:var(--c-paper);font-size:var(--fs-xs)">
                                        <b>Cửa hàng:</b> <%#: Eval("AdminReply") %>
                                    </div>
                                </asp:PlaceHolder>
                                <div style="margin-top:8px;display:flex;gap:6px">
                                    <asp:TextBox ID="txtReply" runat="server" CssClass="input" Text='<%# Eval("AdminReply") %>' MaxLength="500" placeholder="Nhập phản hồi của cửa hàng…" style="font-size:var(--fs-xs);padding:4px 8px" />
                                    <asp:Button runat="server" CssClass="btn btn--secondary btn--sm" Text="Gửi" CommandName="reply" CommandArgument='<%# Eval("Id") %>' CausesValidation="false" />
                                </div>
                            </td>
                            <td>
                                <span class="pill <%# (bool)Eval("IsHidden") ? "pill--bad" : "pill--on" %>"><%# (bool)Eval("IsHidden") ? "Đang ẩn" : "Hiển thị" %></span>
                            </td>
                            <td>
                                <div class="row-actions">
                                    <asp:LinkButton runat="server" CssClass='<%# (bool)Eval("IsHidden") ? "" : "danger" %>'
                                        CommandName='<%# (bool)Eval("IsHidden") ? "show" : "hide" %>'
                                        CommandArgument='<%# Eval("Id") %>' CausesValidation="false"><%# (bool)Eval("IsHidden") ? "Hiện lại" : "Ẩn" %></asp:LinkButton>
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
        <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false"><p class="empty" style="padding:var(--sp-6)">Chưa có đánh giá nào.</p></asp:PlaceHolder>
    </div>
    <asp:Literal ID="litPager" runat="server" />
</asp:Content>
