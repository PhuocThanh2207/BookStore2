<%@ Page Title="Sửa sách – Quản trị" Language="C#" MasterPageFile="~/Layout/Admin.master" AutoEventWireup="true" CodeFile="BookEdit.aspx.cs" Inherits="AdminBookEditPage" %>
<%-- R15: them / sua sach. Anh bia: FileUpload (jpg / png / gif <= 2 MB). Mo ta: trinh soan thao don gian,
     HTML duoc loc lai o may chu (HtmlSanitizer) truoc khi luu. --%>

<asp:Content ContentPlaceHolderID="pageTitle" runat="server"><asp:Literal ID="litTitle" runat="server" /></asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">
    <asp:Literal ID="litMsg" runat="server" />

    <asp:PlaceHolder ID="phForm" runat="server">
    <div class="edit-grid">
        <div class="card">
            <h2>Thông tin sách</h2>
            <div class="form-grid">
                <div class="field field--wide">
                    <label class="field__label" for="<%= txtTitle.ClientID %>">Tên sách <span class="req">*</span></label>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="input" MaxLength="200" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" CssClass="validator" Display="Dynamic" SetFocusOnError="true" ErrorMessage="Vui lòng nhập tên sách." />
                </div>
                <div class="field">
                    <label class="field__label" for="<%= ddlCat.ClientID %>">Lớp / nhóm <span class="req">*</span></label>
                    <asp:DropDownList ID="ddlCat" runat="server" CssClass="select" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlCat" InitialValue="0" CssClass="validator" Display="Dynamic" ErrorMessage="Hãy chọn lớp." />
                </div>
                <div class="field">
                    <label class="field__label" for="<%= txtAuthor.ClientID %>">Tác giả</label>
                    <asp:TextBox ID="txtAuthor" runat="server" CssClass="input" MaxLength="200" />
                </div>
                <div class="field">
                    <label class="field__label" for="<%= txtPrice.ClientID %>">Giá bán (đồng) <span class="req">*</span></label>
                    <asp:TextBox ID="txtPrice" runat="server" CssClass="input" TextMode="Number" min="0" step="500" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPrice" CssClass="validator" Display="Dynamic" ErrorMessage="Vui lòng nhập giá." />
                    <asp:RangeValidator runat="server" ControlToValidate="txtPrice" Type="Integer" MinimumValue="0" MaximumValue="100000000" CssClass="validator" Display="Dynamic" ErrorMessage="Giá là số nguyên từ 0 đến 100.000.000." />
                </div>
                <div class="field">
                    <label class="field__label" for="<%= txtStock.ClientID %>">Tồn kho <span class="req">*</span></label>
                    <asp:TextBox ID="txtStock" runat="server" CssClass="input" TextMode="Number" min="0" />
                    <span class="field__hint">Dưới 10 cuốn sẽ được cảnh báo “sắp hết hàng”.</span>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtStock" CssClass="validator" Display="Dynamic" ErrorMessage="Vui lòng nhập tồn kho." />
                    <asp:RangeValidator runat="server" ControlToValidate="txtStock" Type="Integer" MinimumValue="0" MaximumValue="1000000" CssClass="validator" Display="Dynamic" ErrorMessage="Tồn kho là số nguyên từ 0." />
                </div>
                <div class="field">
                    <label class="field__label" for="<%= txtPublisher.ClientID %>">Nhà xuất bản</label>
                    <asp:TextBox ID="txtPublisher" runat="server" CssClass="input" MaxLength="200" />
                </div>
                <div class="field field--wide">
                    <label class="field__label" for="<%= txtSummary.ClientID %>">Trích yếu (hiện dưới tên sách, tối đa 500 ký tự)</label>
                    <asp:TextBox ID="txtSummary" runat="server" CssClass="textarea" TextMode="MultiLine" Rows="2" MaxLength="500" ValidateRequestMode="Disabled" />
                </div>
                <div class="field field--wide">
                    <span class="field__label" id="lblContent">Nội dung giới thiệu</span>
                    <div class="rte">
                        <div class="rte__bar" role="toolbar" aria-label="Định dạng">
                            <button type="button" data-cmd="bold" title="Đậm"><b>B</b></button>
                            <button type="button" data-cmd="italic" title="Nghiêng"><i>I</i></button>
                            <button type="button" data-cmd="underline" title="Gạch dưới"><u>U</u></button>
                            <button type="button" data-cmd="formatBlock" data-arg="h3" title="Tiêu đề">H</button>
                            <button type="button" data-cmd="formatBlock" data-arg="p" title="Đoạn văn">¶</button>
                            <button type="button" data-cmd="insertUnorderedList" title="Danh sách chấm">• —</button>
                            <button type="button" data-cmd="insertOrderedList" title="Danh sách số">1.</button>
                            <button type="button" data-cmd="createLink" title="Chèn liên kết">🔗</button>
                            <button type="button" data-cmd="removeFormat" title="Bỏ định dạng">⌫</button>
                        </div>
                        <div class="rte__area" contenteditable="true" role="textbox" aria-multiline="true" aria-labelledby="lblContent" data-placeholder="Giới thiệu nội dung, đối tượng, điểm nổi bật…"></div>
                    </div>
                    <asp:TextBox ID="txtContent" runat="server" TextMode="MultiLine" CssClass="rte__source" ValidateRequestMode="Disabled" style="display:none" />
                </div>
            </div>
        </div>

        <div class="card">
            <h2>Ảnh bìa</h2>
            <div class="cover-preview"><img id="imgCover" src="<%= CoverUrl %>" alt="Ảnh bìa hiện tại" /></div>
            <div class="field">
                <label class="field__label" for="<%= fuCover.ClientID %>">Chọn ảnh mới</label>
                <asp:FileUpload ID="fuCover" runat="server" CssClass="input" accept=".jpg,.jpeg,.png,.gif,image/jpeg,image/png,image/gif" />
                <span class="field__hint">JPG, PNG hoặc GIF, tối đa 2 MB. Để trống = giữ ảnh cũ.</span>
                <span class="validator" id="coverErr" role="alert"></span>
            </div>
            <label class="check"><asp:CheckBox ID="chkHidden" runat="server" /> Ẩn sách (khách không thấy)</label>
            <asp:Literal ID="litMeta" runat="server" />
            <hr style="border:0;border-top:1px solid var(--c-line);margin:var(--sp-4) 0" />
            <div class="form-actions">
                <asp:Button ID="btnSave" runat="server" CssClass="btn btn--primary btn--block" Text="Lưu sách" OnClick="btnSave_Click" />
                <a class="btn btn--ghost btn--block" href="<%= ResolveUrl("~/admin/Books.aspx") %>">Quay lại danh sách</a>
            </div>
        </div>
    </div>
    </asp:PlaceHolder>
</asp:Content>

<asp:Content ContentPlaceHolderID="scripts" runat="server">
<script>
(function () {
    var area = document.querySelector('.rte__area'), src = document.getElementById('<%= txtContent.ClientID %>');
    if (!area || !src) return;
    area.innerHTML = src.value;   // HTML da loc o may chu
    document.querySelectorAll('.rte__bar button').forEach(function (b) {
        b.addEventListener('mousedown', function (e) { e.preventDefault(); });   // giu vung chon trong o soan
        b.addEventListener('click', function () {
            var cmd = b.getAttribute('data-cmd'), arg = b.getAttribute('data-arg');
            if (cmd === 'createLink') { arg = prompt('Địa chỉ liên kết (https://…):', 'https://'); if (!arg) return; }
            document.execCommand(cmd, false, arg);
            area.focus();
        });
    });
    // Gui form: chep HTML trong o soan vao o an de gui len may chu
    document.forms[0].addEventListener('submit', function () { src.value = area.innerHTML; });

    // Anh: kiem tra loai / dung luong ngay tren trinh duyet va xem truoc (may chu van kiem lai)
    var fu = document.getElementById('<%= fuCover.ClientID %>'), err = document.getElementById('coverErr'), img = document.getElementById('imgCover');
    fu.addEventListener('change', function () {
        err.textContent = '';
        var f = fu.files[0];
        if (!f) return;
        if (!/\.(jpe?g|png|gif)$/i.test(f.name)) { err.textContent = 'Chỉ nhận ảnh .jpg, .png hoặc .gif.'; fu.value = ''; return; }
        if (f.size > 2 * 1024 * 1024) { err.textContent = 'Ảnh tối đa 2 MB.'; fu.value = ''; return; }
        img.src = URL.createObjectURL(f);
    });
})();
</script>
</asp:Content>
