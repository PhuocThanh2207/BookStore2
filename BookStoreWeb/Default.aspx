<%@ Page Title="Nhà Sách SGK – Trọn bộ sách giáo khoa lớp 1–12" Language="C#" MasterPageFile="~/Layout/Site.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="DefaultPage" %>

<asp:Content ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="<%= Format.Asset("~/Layout/Home.css") %>" />
</asp:Content>

<asp:Content ContentPlaceHolderID="hero" runat="server">
    <!-- ===== Hero: man hinh dau tien ===== -->
    <section class="hero">
        <div class="container hero__in">
            <div>
                <h1>Đủ bộ sách giáo khoa cho lớp của con</h1>
                <p class="hero__lead">Chọn lớp 1 đến 12, cửa hàng gom đủ sách các môn và giao tận nhà trong Đồng Tháp. Trả tiền khi nhận sách hoặc chuyển khoản bằng mã QR.</p>
                <div class="hero__cta">
                    <a class="btn btn--cta btn--lg" href="#bo-sach">Chọn bộ sách theo lớp</a>
                    <a class="btn btn--secondary btn--lg" href="#sach-moi">Truyện tranh và sách giải bài tập</a>
                </div>
            </div>
            <div class="hero__art" aria-hidden="true">
                <asp:Repeater ID="rptHero" runat="server">
                    <ItemTemplate>
                        <div class="book3d b<%# Container.ItemIndex + 1 %>"><div class="book3d__cover">
                            <img src="<%#: ResolveUrl(Format.CoverUrl(Container.DataItem)) %>" alt="" />
                        </div></div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>
    <div class="container">
        <dl class="facts">
            <div><dt><asp:Literal ID="litBookTotal" runat="server" /> đầu sách</dt><dd>Sách giáo khoa lớp 1 đến 12 và sách tham khảo</dd></div>
            <div><dt>Giao trong 2 – 3 ngày</dt><dd>Miễn phí giao hàng khắp Đồng Tháp</dd></div>
            <div><dt>Trả tiền khi nhận sách</dt><dd>Hoặc chuyển khoản trước bằng mã QR</dd></div>
            <div><dt>Hỏi Cú Bông</dt><dd>Nhân viên trả lời từ 7h30 đến 21h</dd></div>
        </dl>
    </div>
</asp:Content>

<asp:Content ContentPlaceHolderID="main" runat="server">

    <!-- ===== Bo sach theo lop ===== -->
    <section class="section" id="bo-sach">
        <div class="section__head">
            <div>
                <h2>Chọn lớp, nhận trọn bộ</h2>
                <p>Mỗi bộ gồm đủ sách giáo khoa các môn của lớp đó.</p>
            </div>
            <nav class="level-links" aria-label="Xem theo cấp học">
                <a class="chip chip--th" href="<%= ResolveUrl("~/BookLists.aspx?id=1") %>">Tiểu học</a>
                <a class="chip chip--thcs" href="<%= ResolveUrl("~/BookLists.aspx?id=2") %>">THCS</a>
                <a class="chip chip--thpt" href="<%= ResolveUrl("~/BookLists.aspx?id=3") %>">THPT</a>
            </nav>
        </div>
        <div class="grid-sets">
            <asp:Repeater ID="rptSets" runat="server">
                <ItemTemplate>
                    <a class="set-card set-card--<%#: Eval("LevelCode") %>" href="<%# ResolveUrl("~/BookLists.aspx?id=" + Eval("CategoryId")) %>">
                        <div class="set-card__stack">
                            <asp:Repeater runat="server" DataSource='<%# Eval("Covers") %>'>
                                <ItemTemplate><img src="<%#: ResolveUrl(Format.CoverUrl(Container.DataItem)) %>" alt="" loading="lazy" /></ItemTemplate>
                            </asp:Repeater>
                        </div>
                        <div class="set-card__name"><h3><%#: Eval("Name") %></h3><span class="chip chip--<%#: Eval("LevelCode") %>"><%#: Eval("LevelName") %></span></div>
                        <div class="set-card__meta"><span><%# Eval("BookCount") %> cuốn</span><span>Cả bộ <b class="price"><%#: Format.Money(Eval("TotalPrice")) %></b></span></div>
                        <span class="btn btn--secondary btn--block">Xem bộ sách</span>
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <!-- ===== Sach moi ===== -->
    <section class="section" id="sach-moi">
        <div class="section__head">
            <div><h2>Sách tham khảo mới về</h2><p class="muted">Truyện tranh, truyện cổ tích và sách giải bài tập.</p></div>
        </div>
        <asp:Literal ID="litNew" runat="server" />
    </section>

    <!-- ===== Xem nhieu ===== -->
    <section class="section">
        <div class="section__head">
            <div><h2>Được xem nhiều</h2></div>
        </div>
        <asp:Literal ID="litPopular" runat="server" />
    </section>

</asp:Content>
