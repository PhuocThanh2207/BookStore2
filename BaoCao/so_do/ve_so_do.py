# -*- coding: utf-8 -*-
"""
Ve 5 so do cho bao cao (muc 3 cua bao cao) thanh file SVG, roi dung Edge chay an doi sang PNG.
  1-kien-truc.svg       Clean Architecture 4 project + chieu phu thuoc
  2-erd.svg             10 bang CSDL BOOKSTORE + khoa ngoai
  3-tuan-tu-dat-hang.svg   Dat hang COD (Checkout -> Use Case -> Domain -> CSDL -> email)
  4-tuan-tu-vnpay.svg      Thanh toan VNPay (tao link, tra ve, IPN, chong xu ly trung)
  5-use-case.svg        Tac nhan va chuc nang
Chay: python BaoCao/so_do/ve_so_do.py
"""
import html, os, subprocess

HERE = os.path.dirname(os.path.abspath(__file__))
EDGE = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"
FONT = "Segoe UI, Arial, sans-serif"
INK, MUTE, LINE = "#1E2A24", "#5E6B64", "#C9C2B2"
LEAF, LEAF_BG, SUN_BG, CORAL, CORAL_BG, SKY, SKY_BG, GRAPE, GRAPE_BG = (
    "#14794F", "#E6F4EC", "#FFF4D6", "#C2410C", "#FDEDE6", "#1E6FB8", "#E5F1FB", "#5146C8", "#ECEBFB")


def esc(s):
    return html.escape(str(s), quote=True)


class Svg:
    def __init__(self, w, h, title):
        self.w, self.h, self.parts = w, h, []
        self.parts.append(f'<rect width="{w}" height="{h}" fill="#FFFFFF"/>')
        self.text(24, 36, title, 22, INK, "bold")

    def rect(self, x, y, w, h, fill="#fff", stroke=LINE, r=10, sw=1.5, dash=None):
        d = f' stroke-dasharray="{dash}"' if dash else ""
        self.parts.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{r}" fill="{fill}" stroke="{stroke}" stroke-width="{sw}"{d}/>')

    def text(self, x, y, s, size=14, color=INK, weight="normal", anchor="start", italic=False):
        st = ' font-style="italic"' if italic else ""
        self.parts.append(f'<text x="{x}" y="{y}" font-family="{FONT}" font-size="{size}" fill="{color}" '
                          f'font-weight="{weight}" text-anchor="{anchor}"{st}>{esc(s)}</text>')

    def line(self, x1, y1, x2, y2, color=MUTE, sw=1.6, arrow=True, dash=None):
        d = f' stroke-dasharray="{dash}"' if dash else ""
        m = ' marker-end="url(#arr)"' if arrow else ""
        self.parts.append(f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{color}" stroke-width="{sw}"{d}{m}/>')

    def path(self, d, color=MUTE, sw=1.6, arrow=False, dash=None):
        da = f' stroke-dasharray="{dash}"' if dash else ""
        m = ' marker-end="url(#arr)"' if arrow else ""
        self.parts.append(f'<path d="{d}" fill="none" stroke="{color}" stroke-width="{sw}"{da}{m}/>')

    def ellipse(self, cx, cy, rx, ry, fill, stroke):
        self.parts.append(f'<ellipse cx="{cx}" cy="{cy}" rx="{rx}" ry="{ry}" fill="{fill}" stroke="{stroke}" stroke-width="1.5"/>')

    def save(self, name):
        defs = ('<defs><marker id="arr" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="8" markerHeight="8" orient="auto-start-reverse">'
                f'<path d="M0,0 L10,5 L0,10 z" fill="{MUTE}"/></marker></defs>')
        svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{self.w}" height="{self.h}" viewBox="0 0 {self.w} {self.h}">'
               + defs + "".join(self.parts) + "</svg>")
        path = os.path.join(HERE, name + ".svg")
        open(path, "w", encoding="utf-8").write(svg)
        png = os.path.join(HERE, name + ".png")
        page = os.path.join(HERE, "_tam.html")
        open(page, "w", encoding="utf-8").write(f'<html><body style="margin:0">{svg}</body></html>')
        subprocess.run([EDGE, "--headless=new", "--disable-gpu", "--hide-scrollbars", f"--window-size={self.w},{self.h}",
                        f"--screenshot={png}", "file:///" + page.replace("\\", "/")], check=False,
                       stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
        os.remove(page)
        print("  " + name + (" (+png)" if os.path.exists(png) else ""))


# ---------------------------------------------------------------- 1. Kien truc
def wrap(t, n):
    words, line, lines = t.split(" "), "", []
    for w_ in words:
        if len(line + " " + w_) > n: lines.append(line); line = w_
        else: line = (line + " " + w_).strip()
    lines.append(line)
    return lines


def column(s, x, w, title, color, bg, items, top=70, height=470, chars=30):
    s.rect(x, top, w, height, bg, color, 14, 2)
    s.text(x + w / 2, top + 30, title, 15, color, "bold", "middle")
    y = top + 50
    for t in items:
        lines = wrap(t, chars)
        h = 18 + len(lines) * 17
        s.rect(x + 12, y, w - 24, h, "#fff", color, 8, 1)
        for j, l in enumerate(lines):
            s.text(x + w / 2, y + 22 + j * 17, l, 12.5, INK, "normal", "middle")
        y += h + 10


def kien_truc():
    s = Svg(1240, 660, "Hình 3.1 – Clean Architecture: 4 project và chiều phụ thuộc")
    column(s, 30, 260, "BookStoreWeb (Presentation)", CORAL, CORAL_BG,
           ["Trang .aspx + MasterPage (Site / Admin)", "BasePage · CustomerPage · ShopperPage · AdminPage",
            "Web API 2: Books, Cart, Orders, Payments, Chat, Admin…", "Adapter: SessionCurrentUser, SessionCartStore, SiteLinks",
            "CompositionRoot – nơi DUY NHẤT dùng DataAccess"])
    s.rect(380, 70, 480, 470, GRAPE_BG, GRAPE, 14, 2)
    s.text(620, 100, "BookStore.Application (Use Case)", 15, GRAPE, "bold", "middle")
    y = 120
    for t in ["Use Case: Catalog, Cart, Accounts, PasswordReset, Orders, OrderEmails, Payments, Reviews, Chat, ChatBot, Admin…",
              "UseCaseBase: Query / Run / RunWithRetry · Result<T>",
              "PORT (interface): IUnitOfWork, I*Repository, IEmailSender, IPaymentGateway, IImageStorage, ICurrentUser, ICartStore, IClock, IOtpService…",
              "DTO trả cho trang / API (không trả Entity)"]:
        lines = wrap(t, 64)
        h = 18 + len(lines) * 17
        s.rect(396, y, 448, h, "#fff", GRAPE, 8, 1)
        for j, l in enumerate(lines):
            s.text(620, y + 22 + j * 17, l, 12.5, INK, "normal", "middle")
        y += h + 8
    s.rect(410, 380, 420, 144, LEAF_BG, LEAF, 12, 2)
    s.text(620, 406, "BookStore.Domain (Entity – lõi nghiệp vụ)", 15, LEAF, "bold", "middle")
    for j, t in enumerate(["Book, Category, Account, Cart, Order + OrderLine, Payment,",
                           "PasswordReset, Review, ChatMessage · Money, Quantity, Rating",
                           "Luật: TakeStock / ReturnStock, MoveNext, Cancel, OTP 10 phút…",
                           "Không tham chiếu project nào (không System.Web / System.Data)"]):
        s.text(620, 432 + j * 22, t, 12.5, INK, "normal", "middle")
    column(s, 950, 260, "DataAccess (Infrastructure)", SKY, SKY_BG,
           ["BookStore.dbml (LINQ to SQL) + LinqUnitOfWork", "Linq*Repository (10 bảng) + EntityMapper",
            "Md5PasswordHasher · Sha256OtpService · SystemClock", "SmtpEmailSender / PickupDirectoryEmailSender",
            "VnPayGateway (HMAC-SHA512) · FileImageStorage · FileAppLog"])
    s.line(290, 250, 376, 250, CORAL, 2.4)
    s.text(333, 236, "gọi Use Case", 12, CORAL, "bold", "middle")
    s.text(333, 270, "nhận DTO", 12, CORAL, "bold", "middle")
    s.line(950, 250, 864, 250, SKY, 2.4)
    s.text(907, 236, "hiện thực", 12, SKY, "bold", "middle")
    s.text(907, 270, "PORT", 12, SKY, "bold", "middle")
    s.path("M160,540 C160,630 1080,630 1080,546", CORAL, 2, True, "6 4")
    s.text(620, 568, "CompositionRoot.cs tạo Adapter của DataAccess và tiêm vào Use Case (Global.asax gọi 1 lần)", 12.5, CORAL, "normal", "middle", True)
    s.text(620, 645, "Mũi tên liền = “phụ thuộc vào”. Mọi phụ thuộc hướng VÀO TRONG: Domain không biết tầng nào khác.", 12.5, MUTE, "normal", "middle", True)
    s.save("1-kien-truc")


# ---------------------------------------------------------------- 2. ERD
def erd():
    s = Svg(1240, 800, "Hình 3.2 – Lược đồ CSDL BOOKSTORE (10 bảng) – mũi tên: khóa ngoại → bảng cha")
    T = {
        "Accounts": (60, 80, ["Username (PK)", "Password (MD5)", "Fullname", "Permission 0/1", "Email (UNIQUE)", "Lock", "Phone, Address", "CreaDate"], LEAF),
        "Carts": (340, 80, ["Username (PK, FK)", "ID_P (PK, FK)", "Quantity 1–999", "CreaDate"], CORAL),
        "Orders": (640, 80, ["ID_OD (PK)", "Username (FK)", "Fullname, Phone, Address", "Note, Total, CreaDate", "Status 0–5", "PaymentMethod 0 COD / 1 VNPay", "PaymentStatus 0/1/2"], CORAL),
        "Payments": (940, 80, ["ID_PM (PK)", "ID_OD (FK)", "Amount", "TxnRef (UNIQUE)", "BankCode, ResponseCode", "PayDate, RawData"], SKY),
        "Menus": (60, 440, ["ID_MN (PK)", "Parent (0 = cấp học)", "Pos", "Lable", "Hide"], LEAF),
        "PageItems": (340, 420, ["ID_P (PK)", "ID_MN (FK → Menus)", "Title, Sumary, Contents", "Image, Author, Publisher", "Price, Stock", "OrderKey (lượt xem)", "CreaDate, ModiDate, Hide"], LEAF),
        "OrderDetails": (640, 420, ["ID_OD (PK, FK)", "ID_P (PK, FK)", "Quantity", "Price (giá chốt)"], CORAL),
        "Reviews": (940, 330, ["ID_DG (PK)", "ID_OD (FK, UNIQUE)", "Username (FK)", "Stars 1–5", "Contents, CreaDate"], GRAPE),
        "PasswordResets": (940, 530, ["ID_RS (PK)", "Username (FK)", "OtpHash (SHA-256)", "ExpireAt, Used", "Attempts, CreaDate"], GRAPE),
        "ChatMessages": (60, 680, ["ID_TN (PK) · Username (FK) · AdminUser (FK)", "Contents · FromAdmin · IsRead · CreaDate"], GRAPE),
    }
    for name, (x, y, cols, color) in T.items():
        w = 520 if name == "ChatMessages" else 230
        h = 34 + len(cols) * 20 + 8
        s.rect(x, y, w, h, "#fff", color, 8, 1.6)
        s.rect(x, y, w, 30, color, color, 8, 1.6)
        s.rect(x, y + 20, w, 10, color, color, 0, 0)
        s.text(x + 12, y + 21, name, 14, "#fff", "bold")
        for i, c in enumerate(cols):
            s.text(x + 12, y + 50 + i * 20, c, 12.5, INK, "bold" if "PK" in c else "normal")

    def fk(d, label=None, lx=0, ly=0, dash=None):
        s.path(d, MUTE, 1.5, True, dash)
        if label: s.text(lx, ly, label, 11, MUTE, "normal", "middle", True)

    fk("M340,120 L294,120", "n–1", 317, 112)                       # Carts -> Accounts
    fk("M455,206 L455,416", "n–1", 470, 320)                       # Carts -> PageItems
    fk("M640,250 L600,250 L600,275 L294,275", "n–1", 450, 268)     # Orders -> Accounts
    fk("M340,480 L294,480", "n–1", 317, 472)                       # PageItems -> Menus
    fk("M755,420 L755,276", "n–1", 770, 350)                       # OrderDetails -> Orders
    fk("M640,470 L574,470", "n–1", 607, 462)                       # OrderDetails -> PageItems
    fk("M940,120 L874,120", "n–1", 907, 112)                       # Payments -> Orders
    fk("M940,370 L905,370 L905,200 L874,200", "1–1", 920, 290)     # Reviews -> Orders
    fk("M1170,370 L1205,370 L1205,58 L175,58 L175,76", "n–1 (Username)", 690, 52, "5 4")   # Reviews -> Accounts
    fk("M1170,570 L1205,570 L1205,370", None, 0, 0, "5 4")                                 # PasswordResets -> (noi vao duong tren)
    fk("M60,720 L32,720 L32,180 L56,180", "n–1", 22, 450, "5 4")                          # ChatMessages -> Accounts
    s.text(620, 790, "Khóa chính sinh Max + 1 trong code (theo giáo trình) · trùng khóa khi 2 người cùng lưu → UseCaseBase.RunWithRetry thử lại", 11.5, MUTE, "normal", "middle", True)
    s.save("2-erd")


# ---------------------------------------------------------------- So do tuan tu
def tuan_tu(name, title, lanes, msgs, height):
    W = 1240
    s = Svg(W, height, title)
    n = len(lanes)
    gap = (W - 80) / n
    xs = [40 + gap * i + gap / 2 for i in range(n)]
    for i, (lab, color, bg) in enumerate(lanes):
        s.rect(xs[i] - gap / 2 + 8, 56, gap - 16, 46, bg, color, 8, 1.6)
        for j, part in enumerate(lab.split("\n")):
            s.text(xs[i], 76 + j * 16, part, 12.5, color, "bold", "middle")
        s.line(xs[i], 102, xs[i], height - 20, LINE, 1.2, False, "4 4")
    y = 130
    for m in msgs:
        kind = m[0]
        if kind == "note":
            _, a, b, text_ = m
            x1, x2 = min(xs[a], xs[b]) - gap / 2 + 14, max(xs[a], xs[b]) + gap / 2 - 14
            s.rect(x1, y - 16, x2 - x1, 26, SUN_BG, "#E0B84A", 6, 1)
            s.text((x1 + x2) / 2, y + 2, text_, 12, INK, "normal", "middle", True)
            y += 36
            continue
        _, a, b, text_ = m
        ret = kind == "ret"
        color = MUTE if ret else INK
        if a == b:
            s.path(f"M{xs[a]},{y} h40 v18 h-36", color, 1.5, True)
            s.text(xs[a] + 48, y + 12, text_, 12, color, "normal", "start", ret)
            y += 48
            continue
        s.line(xs[a], y, xs[b] - (6 if b > a else -6), y, color, 1.5, True, "6 4" if ret else None)
        s.text((xs[a] + xs[b]) / 2, y - 6, text_, 12, color, "normal", "middle", ret)
        y += 34
    s.save(name)


def tuan_tu_dat_hang():
    lanes = [("Khách\n(trình duyệt)", INK, "#F4F1EA"), ("Checkout.aspx", CORAL, CORAL_BG), ("OrderUseCases", GRAPE, GRAPE_BG),
             ("Order / Book\n(Domain)", LEAF, LEAF_BG), ("LinqUnitOfWork\n+ CSDL", SKY, SKY_BG), ("OrderEmails\n→ Gmail", SKY, SKY_BG)]
    msgs = [
        ("msg", 0, 1, "Bấm “Xác nhận đặt hàng” (postback)"),
        ("msg", 1, 1, "Validator kiểm tra tên, SĐT, địa chỉ"),
        ("msg", 1, 2, "PlaceOrder(PlaceOrderRequest)"),
        ("msg", 2, 4, "Carts.Get(username) · Books.Get(id)"),
        ("ret", 4, 2, "giỏ + sách (Entity)"),
        ("msg", 2, 3, "Order.Place(…): kiểm tra + book.TakeStock(qty)"),
        ("ret", 3, 2, "Order mới (giá chốt, Status = Chờ xác nhận)"),
        ("msg", 2, 4, "Books.Update · Orders.Add · Carts.Save(giỏ rỗng)"),
        ("msg", 2, 4, "Commit() → 1 giao dịch SubmitChanges"),
        ("note", 2, 4, "Trùng khóa / người khác vừa mua cuốn cuối → RunWithRetry đọc lại và thử lại"),
        ("ret", 4, 2, "đã lưu"),
        ("msg", 2, 5, "OrderPlaced(id) – SAU khi đã lưu"),
        ("ret", 5, 2, "gửi lỗi → chỉ ghi App_Data/Logs, đơn vẫn thành công"),
        ("ret", 2, 1, "Result<long> = mã đơn"),
        ("ret", 1, 0, "Redirect OrderDetail.aspx?id=…&new=1 – “Đặt hàng thành công”"),
    ]
    tuan_tu("3-tuan-tu-dat-hang", "Hình 3.3 – Sơ đồ tuần tự: đặt hàng (COD)", lanes, msgs, 700)


def tuan_tu_vnpay():
    lanes = [("Khách\n(trình duyệt)", INK, "#F4F1EA"), ("Web (Checkout /\nPaymentReturn)", CORAL, CORAL_BG),
             ("PaymentUseCases", GRAPE, GRAPE_BG), ("VnPayGateway\n(HMAC-SHA512)", SKY, SKY_BG), ("CSDL\n(Orders, Payments)", SKY, SKY_BG),
             ("VNPay\n(sandbox)", INK, "#F4F1EA")]
    msgs = [
        ("msg", 0, 1, "Đặt hàng, chọn VNPay"),
        ("msg", 1, 2, "PlaceOrder (trừ kho) rồi StartVnPay(orderId, ip)"),
        ("msg", 2, 3, "CreatePaymentUrl(TxnRef = mã đơn-thời gian, số tiền ×100)"),
        ("ret", 3, 2, "URL đã ký vnp_SecureHash"),
        ("ret", 1, 0, "Redirect sang VNPay"),
        ("msg", 0, 5, "Nhập thẻ / OTP, xác nhận (hoặc hủy)"),
        ("ret", 5, 0, "Redirect PaymentReturn.aspx?vnp_…&vnp_SecureHash=…"),
        ("msg", 0, 1, "GET PaymentReturn.aspx"),
        ("msg", 1, 2, "HandleCallback(query)"),
        ("msg", 2, 3, "ParseCallback: ký lại và so chữ ký"),
        ("ret", 3, 2, "sai chữ ký → từ chối (97)"),
        ("msg", 2, 4, "kiểm số tiền · TxnRef đã có trong Payments?"),
        ("note", 2, 4, "Đã có → “đã xử lý” (02), không làm lần 2"),
        ("msg", 2, 4, "Thêm Payments · thành công: MarkPaid / lỗi: MarkPaymentFailed + hoàn kho"),
        ("ret", 2, 1, "PaymentOutcome"),
        ("ret", 1, 0, "“Thanh toán thành công” + email xác nhận"),
        ("msg", 5, 1, "IPN: GET api/payments/vnpay/ipn (máy chủ ↔ máy chủ)"),
        ("ret", 1, 5, "{\"RspCode\":\"00\" | \"02\" | \"97\" …} – cùng HandleCallback"),
    ]
    tuan_tu("4-tuan-tu-vnpay", "Hình 3.4 – Sơ đồ tuần tự: thanh toán VNPay (trang trả về + IPN, chống xử lý trùng)", lanes, msgs, 800)


# ---------------------------------------------------------------- 5. Use case
def use_case():
    s = Svg(1240, 760, "Hình 3.5 – Sơ đồ use case")
    def actor(x, y, name):
        s.parts.append(f'<circle cx="{x}" cy="{y}" r="14" fill="#fff" stroke="{INK}" stroke-width="1.8"/>')
        s.line(x, y + 14, x, y + 52, INK, 1.8, False); s.line(x - 22, y + 28, x + 22, y + 28, INK, 1.8, False)
        s.line(x, y + 52, x - 18, y + 80, INK, 1.8, False); s.line(x, y + 52, x + 18, y + 80, INK, 1.8, False)
        for j, p in enumerate(name.split("\n")):
            s.text(x, y + 100 + j * 16, p, 13, INK, "bold", "middle")
    s.rect(230, 60, 780, 680, "#FBFAF6", LINE, 16, 1.5)
    s.text(620, 86, "Hệ thống Nhà Sách SGK", 15, MUTE, "bold", "middle")
    groups = [
        (110, LEAF, LEAF_BG, ["Xem sách, bộ sách theo lớp", "Tìm kiếm (tên, lớp, khoảng giá)", "Giỏ hàng (Session)", "Hỏi chatbot Cú Bông", "Đăng ký / Đăng nhập", "Quên mật khẩu (OTP email)"]),
        (330, CORAL, CORAL_BG, ["Giỏ lưu CSDL, gộp giỏ", "Đặt hàng COD", "Thanh toán VNPay", "Đơn của tôi · hủy · hóa đơn", "Đánh giá đơn đã giao", "Chat với nhân viên"]),
        (550, GRAPE, GRAPE_BG, ["Quản lý danh mục", "Quản lý sách (ảnh, mô tả)", "Xử lý đơn 6 trạng thái", "Khóa / phân quyền tài khoản", "Thống kê doanh thu (Chart.js)", "Trả lời chat của khách"]),
    ]
    centers = []
    for y0, color, bg, items in groups:
        row = []
        for i, t in enumerate(items):
            cx = 360 + (i % 3) * 250; cy = y0 + 20 + (i // 3) * 80
            s.ellipse(cx, cy, 112, 30, bg, color)
            s.text(cx, cy + 5, t, 12.5, INK, "normal", "middle")
            row.append((cx, cy))
        centers.append(row)
    actor(110, 110, "Khách vãng lai"); actor(110, 340, "Khách hàng\n(đã đăng nhập)"); actor(110, 560, "Quản trị viên")
    actor(1130, 330, "VNPay"); actor(1130, 540, "Gmail (SMTP)")
    for (cx, cy) in [centers[0][0], centers[0][3]]: s.line(132, 160, cx - 112, cy, MUTE, 1.2, False)
    for (cx, cy) in [centers[1][0], centers[1][3]]: s.line(132, 390, cx - 112, cy, MUTE, 1.2, False)
    for (cx, cy) in [centers[2][0], centers[2][3]]: s.line(132, 610, cx - 112, cy, MUTE, 1.2, False)
    s.line(1108, 380, centers[1][2][0] + 112, centers[1][2][1], MUTE, 1.2, False)
    s.line(1108, 590, centers[0][5][0] + 112, centers[0][5][1], MUTE, 1.2, False)
    s.line(1108, 600, centers[2][2][0] + 112, centers[2][2][1], MUTE, 1.2, False)
    # Tong quat hoa (UML): mui ten tam giac rong tu con (Khach hang) len cha (Khach vang lai)
    s.line(110, 336, 110, 262, LEAF, 1.6, False)
    s.parts.append(f'<path d="M110,250 L102,264 L118,264 z" fill="#fff" stroke="{LEAF}" stroke-width="1.6"/>')
    s.text(118, 300, "kế thừa (là một)", 11, LEAF, "normal", "start", True)
    s.text(620, 728, "Khách hàng làm được mọi việc của khách vãng lai; mỗi nhóm chỉ nối 2 use case tiêu biểu cho gọn hình.", 12, MUTE, "normal", "middle", True)
    s.save("5-use-case")


if __name__ == "__main__":
    kien_truc(); erd(); tuan_tu_dat_hang(); tuan_tu_vnpay(); use_case()
