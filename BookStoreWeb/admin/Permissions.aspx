<%@ Page Title="Phân quyền menu – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="Permissions.aspx.cs" Inherits="AdminPermissionsPage" %>
<%-- Phan quyen truy cap tung menu quan tri cho tai khoan Admin (AdminMenus + AccountMenuPermissions). --%>

<asp:Content ContentPlaceHolderID="pageTitle" runat="server">Phân quyền menu</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <p class="muted" style="margin:0"><a href="<%= ResolveUrl("~/admin/Accounts.aspx") %>">← Quay lại danh sách tài khoản</a></p>
    <asp:Literal ID="litMsg" runat="server" />

    <asp:PlaceHolder ID="phForm" runat="server" Visible="false">
        <div class="card perm-card">
            <div class="perm-head">
                <div>
                    <h2 style="margin:0;font-size:var(--fs-lg)">
                        <%: TargetFullName %>
                        <span class="pill pill--admin" style="margin-left:var(--sp-1)">Quản trị</span>
                        <% if (TargetIsMe) { %><span class="pill pill--on">bạn</span><% } %>
                    </h2>
                    <p class="muted" style="margin:4px 0 0">@<%: TargetUsername %> · <%: TargetEmail %></p>
                </div>
                <div class="form-actions">
                    <button type="button" class="btn btn--ghost btn--sm" onclick="applyRoleTemplate(['home','orders','chat','reviews'])">Mẫu: NV Bán hàng</button>
                    <button type="button" class="btn btn--ghost btn--sm" onclick="applyRoleTemplate(['home','categories','books'])">Mẫu: NV Kho</button>
                    <button type="button" class="btn btn--ghost btn--sm" onclick="applyRoleTemplate(['home','chat','reviews'])">Mẫu: CSKH</button>
                    <button type="button" class="btn btn--ghost btn--sm" onclick="toggleAllMenus(true)">Chọn tất cả</button>
                    <button type="button" class="btn btn--ghost btn--sm" onclick="toggleAllMenus(false)">Bỏ chọn tất cả</button>
                </div>
            </div>

            <p class="muted" style="margin:0;font-size:var(--fs-sm)">
                Chọn các menu quản trị mà tài khoản này được phép nhìn thấy và truy cập. Thay đổi có hiệu lực ngay lập tức (kể cả khi gõ thẳng URL hoặc gọi API).
            </p>

            <div class="perm-grid">
                <asp:Repeater ID="rptMenus" runat="server" OnItemDataBound="rptMenus_ItemDataBound">
                    <ItemTemplate>
                        <label class="perm-item<%# (bool)Eval("Granted") ? " is-checked" : "" %>">
                            <asp:HiddenField ID="hfCode" runat="server" Value='<%# Eval("Code") %>' />
                            <asp:CheckBox ID="chkMenu" runat="server" Checked='<%# Eval("Granted") %>' CssClass="perm-chk" />
                            <span class="perm-item__icon" aria-hidden="true"><%# Eval("Icon") %></span>
                            <span class="perm-item__body">
                                <b><%#: Eval("Title") %></b>
                                <span class="muted"><%#: Eval("Description") %></span>
                                <small class="perm-item__url"><%#: ((string)Eval("Url")).Replace("~", "") %></small>
                                <asp:Literal ID="litNote" runat="server" />
                            </span>
                        </label>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <div class="form-actions" style="padding-top:var(--sp-2);border-top:var(--bw) solid var(--c-line)">
                <asp:Button ID="btnSave" runat="server" CssClass="btn btn--primary" Text="Lưu phân quyền" OnClick="btnSave_Click" CausesValidation="false" />
                <a class="btn btn--secondary" href="<%= ResolveUrl("~/admin/Accounts.aspx") %>">Quay lại</a>
            </div>
        </div>
    </asp:PlaceHolder>
</asp:Content>

<asp:Content ContentPlaceHolderID="scripts" runat="server">
    <script>
        function applyRoleTemplate(codes) {
            var set = {};
            for (var i = 0; i < codes.length; i++) set[codes[i]] = true;
            var items = document.querySelectorAll('.perm-grid .perm-item');
            for (var j = 0; j < items.length; j++) {
                var hf = items[j].querySelector('input[type="hidden"]');
                var cb = items[j].querySelector('input[type="checkbox"]');
                if (!hf || !cb || cb.disabled) continue;
                var on = !!set[hf.value];
                cb.checked = on;
                items[j].classList.toggle('is-checked', on);
            }
        }
        function toggleAllMenus(checked) {
            var boxes = document.querySelectorAll('.perm-grid input[type="checkbox"]');
            for (var i = 0; i < boxes.length; i++) {
                if (!boxes[i].disabled) {
                    boxes[i].checked = checked;
                    var item = boxes[i].closest('.perm-item');
                    if (item) item.classList.toggle('is-checked', checked);
                }
            }
        }
        document.addEventListener('change', function (e) {
            if (e.target && e.target.matches('.perm-grid input[type="checkbox"]')) {
                var item = e.target.closest('.perm-item');
                if (item) item.classList.toggle('is-checked', e.target.checked);
            }
        });
    </script>
</asp:Content>
