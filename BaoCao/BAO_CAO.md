# BÁO CÁO ĐỒ ÁN MÔN LẬP TRÌNH WEB VỚI ASP.NET

## Đề tài: Website bán sách giáo khoa lớp 1 – 12 “Nhà Sách SGK”

**Sinh viên thực hiện:** «Họ tên» – MSSV «…» – Lớp «…»

**Giảng viên hướng dẫn:** «…»

**Thời gian thực hiện:** 14 ngày (tháng 12/2026)

> Các chỗ đánh dấu «…» là phần bạn tự điền. Mục 2 và mục 6 là phần khảo sát – so sánh **của riêng bạn** (cần tự vào 5 website và nhận xét); báo cáo chỉ dựng sẵn khung và tiêu chí.

---

## MỤC LỤC

1. Giới thiệu đề tài
2. Khảo sát 5 website cùng chủ đề
3. Phân tích thiết kế
4. Cài đặt
5. Kết quả
6. So sánh với website tốt nhất / tệ nhất
7. Kết luận và hướng phát triển

Phụ lục A – Hướng dẫn chạy · Phụ lục B – Bảng đối chiếu yêu cầu

---

## 1. Giới thiệu đề tài

### 1.1 Lý do chọn đề tài

Mỗi năm học, phụ huynh phải mua trọn bộ 5 – 14 cuốn sách giáo khoa cho từng lớp. Mua lẻ ở nhà sách dễ thiếu cuốn, mất thời gian; các trang bán sách lớn lại trộn sách giáo khoa với hàng chục nghìn đầu sách khác nên khó tìm đúng bộ. “Nhà Sách SGK” tập trung vào một việc: **chọn lớp → thấy trọn bộ → đặt một lần**, giao tận nhà ở khu vực Cao Lãnh – Đồng Tháp, thanh toán khi nhận hàng hoặc qua VNPay.

### 1.2 Mục tiêu

| # | Mục tiêu | Kết quả |
|---|---|---|
| G1 | Phủ đủ kiến thức giáo trình Ch.1–7, thể hiện OOP / SOLID / Clean Architecture | Bảng ánh xạ ở mục 4.2 |
| G2 | Tự giải thích được toàn bộ code | Mỗi Use Case đi qua 4 tầng theo cùng một khuôn (mục 4.3) |
| G3 | Luồng mua hàng chạy trọn vẹn, cả COD lẫn thanh toán online | `Tests/e2e_flow.py`: **17/17 bước đạt** (mục 5.4) |
| G4 | Quy tắc phụ thuộc không bị phá | Trong `BookStoreWeb` chỉ `CompositionRoot.cs` dùng `DataAccess` (mục 4.1) |
| G5 | Xong phần bắt buộc (P0) hết ngày 10 | P0 xong ngày 10, P1 xong ngày 12 |

### 1.3 Phạm vi và công nghệ

- **Người dùng:** khách vãng lai, khách hàng (đã đăng nhập), quản trị viên.
- **Công nghệ (đúng giáo trình):** ASP.NET Web Forms (.NET Framework 4.8), C#, SQL Server, LINQ to SQL, IIS Express.
- **Nâng cao:** Clean Architecture 4 project, REST API (ASP.NET Web API 2) + Ajax JSON, Chart.js, cổng thanh toán VNPay (HMAC-SHA512), gửi email (Gmail SMTP), chatbot theo từ khóa.
- **Không làm** (giữ phạm vi 14 ngày / 1 người): ứng dụng di động, nhiều kho hàng, mã giảm giá, chatbot gọi AI trả phí.

---

## 2. Khảo sát 5 website cùng chủ đề

> **Phần này bạn tự khảo sát.** Gợi ý chọn website: trang bán sách giáo khoa của nhà xuất bản, các nhà sách lớn có bán online, sàn thương mại điện tử có gian hàng sách giáo khoa, nhà sách địa phương có website. Với mỗi trang, mở trên máy tính **và** điện thoại, thử tìm “trọn bộ sách lớp 6” rồi đi tới bước thanh toán (không cần đặt thật).

### 2.1 Tiêu chí đánh giá (thang 1 – 5)

| Tiêu chí | Cách kiểm tra |
|---|---|
| Tìm đúng bộ sách theo lớp | Có lọc theo lớp / bộ trọn gói không? Mấy lần bấm thì thấy đủ bộ lớp 6? |
| Thông tin sách | Có ảnh bìa, giá, tồn kho, nội dung giới thiệu, đánh giá? |
| Giỏ hàng và đặt hàng | Số bước từ giỏ tới đặt xong; có bắt đăng ký trước không? |
| Thanh toán | COD, chuyển khoản, cổng online (VNPay, ví…)? |
| Theo dõi đơn | Có trang đơn hàng, trạng thái, email thông báo? |
| Giao diện, điện thoại | Có tràn màn hình, chữ quá nhỏ, nút khó bấm trên điện thoại? |
| Tốc độ, hỗ trợ | Trang tải nhanh không? Có chat / hotline? |

### 2.2 Kết quả khảo sát

| # | Website (địa chỉ) | Tìm theo lớp | Thông tin sách | Đặt hàng | Thanh toán | Theo dõi đơn | Điện thoại | Hỗ trợ | Tổng |
|---|---|---|---|---|---|---|---|---|---|
| 1 | «…» | « » | « » | « » | « » | « » | « » | « » | « » |
| 2 | «…» | | | | | | | | |
| 3 | «…» | | | | | | | | |
| 4 | «…» | | | | | | | | |
| 5 | «…» | | | | | | | | |

### 2.3 Website tốt nhất và tệ nhất

- **Tốt nhất:** «tên website» – vì «…» (chụp 1–2 ảnh màn hình minh họa).
- **Tệ nhất:** «tên website» – vì «…».
- **Rút ra cho đồ án:** «những điểm tốt sẽ học theo, điểm dở sẽ tránh» – ví dụ: lọc theo lớp ngay trang chủ, nút “thêm cả bộ vào giỏ”, cho xem giỏ khi chưa đăng nhập…

---

## 3. Phân tích thiết kế

### 3.1 Tác nhân và use case

![Hình 3.5 – Sơ đồ use case](so_do/5-use-case.png)

| Tác nhân | Chức năng chính |
|---|---|
| Khách vãng lai | Xem sách / bộ sách theo lớp, tìm kiếm (tên + lớp + khoảng giá), giỏ hàng trong Session, hỏi chatbot Cú Bông, đăng ký, đăng nhập, quên mật khẩu bằng mã OTP qua email |
| Khách hàng | Mọi chức năng của khách vãng lai + giỏ lưu CSDL (gộp khi đăng nhập), đặt hàng COD / VNPay, xem – hủy đơn, in hóa đơn, đánh giá đơn đã giao, sửa hồ sơ, đổi mật khẩu, chat với nhân viên |
| Quản trị viên | Danh mục, sách (ảnh bìa, mô tả), xử lý đơn 6 trạng thái, khóa / phân quyền tài khoản, thống kê doanh thu, trả lời chat |
| VNPay | Nhận yêu cầu thanh toán, trả kết quả về trang web và gọi IPN |
| Gmail (SMTP) | Gửi email xác nhận đơn, đổi trạng thái đơn, mã OTP |

### 3.2 Sơ đồ tuần tự

**Đặt hàng (COD).** Ghi đơn, trừ kho, xóa giỏ nằm trong **một giao dịch**; email gửi **sau** khi lưu, gửi lỗi không làm hỏng đơn.

![Hình 3.3 – Sơ đồ tuần tự đặt hàng](so_do/3-tuan-tu-dat-hang.png)

**Thanh toán VNPay.** Trang trả về và IPN dùng chung một hàm `HandleCallback`: kiểm chữ ký → kiểm số tiền → `TxnRef` đã có trong bảng `Payments` thì bỏ qua, nên VNPay gọi lại nhiều lần cũng chỉ xử lý một lần. Thất bại thì trả sách lại kho; khách có thể thanh toán lại.

![Hình 3.4 – Sơ đồ tuần tự thanh toán VNPay](so_do/4-tuan-tu-vnpay.png)

### 3.3 Cơ sở dữ liệu

![Hình 3.2 – Lược đồ CSDL BOOKSTORE](so_do/2-erd.png)

| Bảng | Ý nghĩa | Ràng buộc đáng chú ý |
|---|---|---|
| Accounts | Tài khoản | Email UNIQUE (cần cho quên mật khẩu); Permission 0 khách / 1 quản trị; Lock |
| Menus | Cấp học (Parent = 0) và lớp | Tên bảng/cột giữ theo CSDL NEWS của giáo trình |
| PageItems | Sách | Price ≥ 0, Stock ≥ 0; OrderKey = lượt xem |
| Carts | Giỏ của khách đã đăng nhập | Khóa (Username, ID_P); Quantity 1–999 |
| Orders / OrderDetails | Đơn và dòng đơn | Status 0–5; PaymentMethod; PaymentStatus; giá chốt lúc đặt |
| Payments | Kết quả VNPay trả về | TxnRef UNIQUE – chống xử lý trùng |
| PasswordResets | Mã OTP | Lưu bản băm SHA-256; hết hạn 10 phút; Used; Attempts (sai 5 lần thì hủy) |
| Reviews | Đánh giá đơn | ID_OD UNIQUE – mỗi đơn 1 lần; Stars 1–5 |
| ChatMessages | Tin nhắn khách ↔ cửa hàng | FromAdmin, IsRead (đếm tin chưa đọc) |

Khóa chính sinh bằng **Max + 1** trong code (theo giáo trình). Khi hai người lưu cùng lúc bị trùng khóa, `UseCaseBase.RunWithRetry` đọc lại và thử lại.

### 3.4 Kiến trúc

![Hình 3.1 – Clean Architecture](so_do/1-kien-truc.png)

| Nguyên tắc | Thể hiện trong code |
|---|---|
| **S** – Một trách nhiệm | Mỗi nhóm Use Case một lớp (`CartUseCases`, `OrderUseCases`, `PaymentUseCases`…); `EntityMapper` chỉ chuyển đổi dòng CSDL ↔ Entity |
| **O** – Mở rộng không sửa | Thêm cách gửi email mới = thêm lớp hiện thực `IEmailSender`, không sửa Use Case (đã có `SmtpEmailSender` và `PickupDirectoryEmailSender`) |
| **L** – Thay thế được | `CustomerPage` / `ShopperPage` / `AdminPage` thay được `BasePage`; `RequireAdmin` kế thừa `RequireCustomer` |
| **I** – Interface nhỏ | Mỗi port một việc: `IClock`, `IPasswordHasher`, `IOtpService`, `ISiteLinks`, `ICartStore`… |
| **D** – Phụ thuộc vào trừu tượng | Use Case chỉ biết interface; `CompositionRoot` tiêm hiện thực cụ thể |

### 3.5 Thiết kế giao diện

Hệ thống thiết kế riêng (`DESIGN_SYSTEM.md`, `Layout/tokens.css`): màu xanh lá chủ đạo, cam cho nút hành động, mỗi cấp học một màu; mọi cặp màu chữ / nền đạt tương phản WCAG AA ≥ 4.5:1. Ảnh bìa SGK thật hiển thị dạng sách 3D; linh vật **Cú Bông** (SVG tự vẽ) là lối vào chatbot.

---

## 4. Cài đặt

### 4.1 Cấu trúc 4 project

```
BookStore2/
├─ BookStore.Domain/        Entity, Value Object, Enum, DomainException   (không tham chiếu project nào)
├─ BookStore.Application/   Use Case, DTO, Port (interface), Result<T>    (→ Domain)
├─ DataAccess/              LINQ to SQL (.dbml), Repository, Adapter      (→ Application, Domain)
├─ BookStoreWeb/            Web Forms + Web API 2 + CompositionRoot       (DataAccess CHỈ ở CompositionRoot)
├─ Database/                BOOKSTORE.sql (tạo lại CSDL + dữ liệu mẫu), BOOKSTORE.bak
└─ Tests/                   api_test.py, e2e_flow.py, chup_anh.ps1
```

Khoảng 8.400 dòng C# (không tính file sinh tự động), 27 trang `.aspx` / MasterPage, 9 Web API controller. Kiểm tra quy tắc phụ thuộc (G4): tìm chữ `DataAccess` trong `BookStoreWeb` chỉ ra `App_Code/CompositionRoot.cs`; Domain và Application không `using System.Web` / `System.Data`.

### 4.2 Ánh xạ giáo trình

| Kiến thức | Thể hiện ở |
|---|---|
| Ch.1 Tổng quan | Web Site ASP.NET .NET 4.8 chạy trên IIS Express; `Global.asax` |
| SQL Server | CSDL BOOKSTORE 10 bảng, khóa ngoại, CHECK, UNIQUE, chỉ mục; script `BOOKSTORE.sql`; sao lưu `BOOKSTORE.bak` |
| Ch.2 HTML / CSS / Layout | `Layout/Site.master`, `Layout/Admin.master`; CSS theo BEM + biến CSS (`tokens.css`) |
| Ch.3.1 C# / OOP | Entity có hành vi (`Book.TakeStock`, `Order.MoveNext`), Value Object (`Money`, `Quantity`, `Rating`), kế thừa `BasePage`, interface Port |
| Ch.3.2 LINQ to SQL | `DataAccess/Persistence/BookStore.dbml`, `Linq*Repository`, `LinqUnitOfWork` (SubmitChanges = 1 giao dịch) |
| Ch.4 Controls | Form đăng ký / đặt hàng / sửa sách; `RequiredFieldValidator`, `RegularExpressionValidator`, `CompareValidator`, `RangeValidator`; `Repeater`, `DropDownList`, `FileUpload` |
| Ch.5 List – Detail – Find | `BookLists.aspx` (phân trang, sắp xếp), `ViewBook.aspx`, `Search.aspx` (tên + lớp + khoảng giá, không phân biệt dấu) |
| Ch.6 Upload – Editor | `admin/BookEdit.aspx`: tải ảnh bìa (kiểm nội dung file, ≤ 2 MB) + trình soạn thảo mô tả (HTML được lọc ở máy chủ) |
| Ch.7 Hoàn chỉnh | Session (đăng nhập, giỏ), MD5, phân quyền `AdminPage`, trang quản trị, biến `Application` đếm truy cập / người online |
| Web API / Ajax JSON | 9 controller Web API 2 (JSON camelCase); nút “+ Giỏ”, chatbot, chat, thống kê gọi API bằng `fetch` |
| Tích hợp bên ngoài | VNPay (HMAC-SHA512, IPN), Gmail SMTP, Chart.js |

### 4.3 Một Use Case đi qua 4 tầng (ví dụ: đặt hàng)

1. **Presentation** – `Checkout.aspx.cs` kiểm tra form bằng Validator rồi gọi `CompositionRoot.Orders.PlaceOrder(...)`.
2. **Application** – `OrderUseCases.PlaceOrder` lấy giỏ, gọi Domain, lưu, gửi email:

```csharp
var placed = RunWithRetry(uow =>
{
    var cart = uow.Carts.Get(_user.Username);
    if (cart.IsEmpty) return Result.Fail<long>("Giỏ hàng đang trống, chưa đặt được đơn.");
    // ... lấy từng cuốn sách trong giỏ ...
    var order = Order.Place(uow.Orders.NextId(), _user.Username, r.RecipientName, r.Phone, r.Address,
                            r.Note, r.PaymentMethod, _clock.Now, items);
    foreach (var item in items) uow.Books.Update(item.Key);   // đã trừ kho
    uow.Orders.Add(order);
    cart.Clear();
    uow.Carts.Save(_user.Username, cart, _clock.Now);
    return Result.Ok(order.Id);                               // Run() Commit 1 giao dịch
});
```

3. **Domain** – luật nằm trong Entity, không phụ thuộc CSDL:

```csharp
public void TakeStock(Quantity quantity)
{
    DomainException.When(IsHidden, "Sách “" + Title + "” đã ngừng bán.");
    DomainException.When(quantity.Value > Stock, "Sách “" + Title + "” chỉ còn " + Stock + " cuốn.");
    Stock -= quantity.Value;
}
```

4. **Infrastructure** – `LinqUnitOfWork.Commit()` gọi `SubmitChanges()`; trùng khóa hoặc dữ liệu vừa bị người khác sửa thì ném lỗi riêng để `RunWithRetry` thử lại:

```csharp
protected Result<T> RunWithRetry<T>(Func<IUnitOfWork, Result<T>> work)
{
    for (int attempt = 1; ; attempt++)
    {
        try { return Run(work); }
        catch (Exception ex) when (IsRetryable(ex) && attempt < MaxRetry) { /* đọc lại, thử lại */ }
        catch (Exception ex) when (IsRetryable(ex)) { return Result.Fail<T>("Hệ thống đang bận, bạn vui lòng thử lại."); }
    }
}
```

### 4.4 Chữ ký VNPay

```csharp
private string Sign(string data)      // data = các tham số vnp_* sắp xếp theo tên, đã UrlEncode
{
    using (var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(_hashSecret)))
    {
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        var sb = new StringBuilder(hash.Length * 2);
        foreach (var b in hash) sb.Append(b.ToString("x2"));
        return sb.ToString();
    }
}
```

### 4.5 Danh sách API (tiền tố `/api`, JSON)

| Nhóm | Endpoint | Quyền |
|---|---|---|
| Sách | `GET books`, `GET books/{id}`, `GET books/search?q=&grade=&min=&max=`, `GET books/{id}/reviews`, `GET books/new`, `GET books/popular`, `GET categories` | Công khai |
| Giỏ | `GET cart`, `POST cart/items`, `PUT cart/items/{id}`, `DELETE cart/items/{id}` | Công khai (Session / CSDL) |
| Đơn | `POST orders`, `GET orders/mine`, `GET orders/{id}`, `POST orders/{id}/cancel`, `POST orders/{id}/review` | Khách đã đăng nhập |
| Thanh toán | `POST payments/vnpay/{orderId}`, `GET payments/vnpay/ipn` | Khách / VNPay |
| Chat | `POST chatbot/ask`, `GET/POST chat/messages`, `GET chat/unread` | Công khai / Khách |
| Quản trị | `GET admin/dashboard?from=&to=`, `POST admin/orders/{id}/next`, `POST admin/orders/{id}/cancel`, `GET admin/chat/threads`, `GET/POST admin/chat/{username}` | Quản trị viên |

Mã lỗi: dữ liệu sai **400**, chưa đăng nhập **401**, không đủ quyền **403**, không có **404**.

### 4.6 Các biện pháp an toàn

| Nguy cơ | Cách chặn |
|---|---|
| Giả mạo yêu cầu (CSRF) qua API | Request ghi phải có header `X-Requested-With` (trang khác không gửi được) |
| Chèn mã (XSS) | Mọi dữ liệu người dùng `HtmlEncode` / `textContent`; mô tả sách lọc bằng `HtmlSanitizer` (bỏ `<script>`, `onclick`, `javascript:`) |
| SQL Injection | Chỉ dùng LINQ to SQL (truy vấn có tham số) |
| Đoán mật khẩu | Sai 5 lần / 10 phút → khóa đăng nhập 5 phút |
| Cố định phiên (session fixation) | Đăng nhập / đăng ký xong thì đổi mã phiên mới |
| Dò tài khoản qua “Quên mật khẩu” | Email có hay không cũng hiện cùng một câu |
| Sửa URL kết quả thanh toán | Kiểm chữ ký HMAC-SHA512 + số tiền; xử lý trùng chặn bằng `TxnRef` UNIQUE |
| Tải file độc lên | Chỉ JPG / PNG / GIF ≤ 2 MB, kiểm byte đầu file, đặt tên ngẫu nhiên |
| Lộ khóa bí mật | Khóa Gmail / VNPay để trong `Secrets.config` (không nộp kèm, chặn tải qua web) |

---

## 5. Kết quả

### 5.1 Giao diện khách hàng

![Trang chủ: bìa SGK 3D, nút chọn bộ sách theo lớp](anh/01-trang-chu.png)

![Bộ sách theo lớp: số cuốn và giá trọn bộ](anh/02-bo-sach-theo-lop.png)

![Danh sách Lớp 6: nút thêm cả bộ vào giỏ, sắp xếp, phân trang](anh/04-danh-sach-lop-6.png)

![Chi tiết sách: tồn kho, điểm đánh giá trung bình, nhận xét](anh/05-chi-tiet-sach.png)

![Tìm kiếm theo tên + lớp + khoảng giá (gõ không dấu)](anh/06-tim-kiem-loc-gia.png)

![Chatbot Cú Bông trả lời giá trọn bộ và tìm sách](anh/07-chatbot-cu-bong.png)

![Giỏ hàng](anh/09-gio-hang.png)

![Đặt hàng: chọn COD hoặc VNPay](anh/10-dat-hang.png)

![Đơn của tôi: lọc theo trạng thái](anh/13-don-cua-toi.png)

![Chi tiết đơn: thanh tiến trình, đánh giá đã gửi](anh/14-chi-tiet-don-da-danh-gia.png)

![Hóa đơn in được](anh/15-hoa-don.png)

![Chat với nhân viên trong khung Cú Bông](anh/17-chat-nhan-vien.png)

![Giao diện điện thoại](anh/30-dien-thoai-trang-chu.png)

### 5.2 Thanh toán VNPay và email

![Cổng thanh toán (bản giả lập trên máy, ký giống VNPay)](anh/11-cong-thanh-toan-gia-lap.png)

![Kết quả thanh toán thành công](anh/12-thanh-toan-thanh-cong.png)

![Email xác nhận đơn hàng](anh/18-email-don-hang.png)

> «Khi đã có tài khoản VNPay sandbox và Gmail: chụp thêm trang thanh toán thật của VNPay và email trong hộp thư Gmail để thay hai ảnh trên.»

### 5.3 Giao diện quản trị

![Tổng quan](anh/20-qt-tong-quan.png)

![Thống kê doanh thu (Chart.js)](anh/21-qt-thong-ke.png)

![Danh sách đơn hàng theo trạng thái](anh/22-qt-don-hang.png)

![Xử lý đơn: chỉ một nút bước kế tiếp + Hủy](anh/23-qt-xu-ly-don.png)

![Quản lý sách: lọc, cảnh báo sắp hết hàng](anh/24-qt-sach.png)

![Sửa sách: tải ảnh bìa, soạn mô tả](anh/25-qt-sua-sach.png)

![Danh mục](anh/26-qt-danh-muc.png)

![Tài khoản: khóa, phân quyền](anh/27-qt-tai-khoan.png)

![Chat với khách](anh/28-qt-chat.png)

### 5.4 Kiểm thử

| Bộ kiểm thử | Nội dung | Kết quả |
|---|---|---|
| `Tests/e2e_flow.py` (G3) | Tìm sách → giỏ → đặt VNPay → thanh toán → email → quản trị xử lý 4 bước (4 email) → đánh giá → điểm trung bình; luồng COD | **17/17 bước đạt** |
| `Tests/api_test.py` (R18) | Mã lỗi của mọi API theo 3 vai, chống CSRF, đặt / hủy đơn qua API, đổi mã phiên khi đăng nhập, chặn đoán mật khẩu, thống kê, chat | **44/44 đạt** |
| Kiểm tra tay trên trình duyệt | Mỗi chức năng R1–R22 (Phụ lục B), cả màn hình máy tính và điện thoại | Đạt |
| Đối chiếu số liệu | Thống kê 30 ngày so với câu SQL viết tay (720.000đ / 12 đơn giao / 29 đơn đặt / 4 đơn chờ) | Khớp |

---

## 6. So sánh với website tốt nhất / tệ nhất

> **Phần này bạn tự điền** sau khi làm mục 2. Gợi ý: so theo đúng các tiêu chí ở mục 2.1 và nói rõ đồ án hơn / kém ở đâu, vì sao.

| Tiêu chí | Website tốt nhất «…» | Website tệ nhất «…» | Nhà Sách SGK |
|---|---|---|---|
| Tìm đúng bộ sách theo lớp | « » | « » | Chọn lớp ngay trang chủ; thấy số cuốn + giá trọn bộ; thêm cả bộ bằng 1 nút |
| Thông tin sách | « » | « » | Ảnh bìa thật, tồn kho, giới thiệu, điểm đánh giá từ đơn đã giao |
| Đặt hàng | « » | « » | Giỏ dùng được khi chưa đăng nhập, gộp khi đăng nhập; đặt trong 1 trang |
| Thanh toán | « » | « » | COD + VNPay (thử lại được khi thất bại) |
| Theo dõi đơn | « » | « » | 6 trạng thái, email mỗi lần đổi, hóa đơn in được |
| Điện thoại | « » | « » | Bố cục tự co giãn, không tràn ngang |
| Hỗ trợ | « » | « » | Chatbot trả lời ngay + chat với nhân viên |
| Quy mô, độ tin cậy | « » | « » | Đồ án sinh viên: ít đầu sách, chưa vận hành thật |

---

## 7. Kết luận và hướng phát triển

### 7.1 Đã làm được

- Đủ 18 yêu cầu bắt buộc (R1–R18) và 4 yêu cầu nâng cao (R19–R22) của đặc tả; luồng mua hàng trọn vẹn cả COD lẫn VNPay.
- Clean Architecture 4 project với quy tắc phụ thuộc được kiểm tra; nghiệp vụ nằm trong Domain, không lẫn vào trang.
- Có bộ kiểm thử tự động (61 phép thử) và bản sao lưu CSDL.

### 7.2 Hạn chế (nói thẳng)

- **VNPay và Gmail chưa chạy với tài khoản thật:** đang dùng cổng giả lập trên máy (ký đúng chuẩn VNPay) và ghi email ra file. Khi có khóa chỉ cần điền `Secrets.config`.
- **Khác đặc tả:** dùng `fetch` thay vì jQuery `$.ajax`; menu thả xuống bằng CSS thay vì jQuery; trình soạn thảo tự viết thay CuteEditor / CKEditor (chưa có thư viện trong máy).
- **MD5** băm mật khẩu theo giáo trình – yếu với tấn công dò bảng băm; hệ thống thật nên dùng PBKDF2 / bcrypt có salt.
- Bộ đếm truy cập nằm trong bộ nhớ, về 0 khi khởi động lại web; thống kê tính theo ngày đặt đơn (CSDL không lưu ngày giao).
- Chatbot hiểu theo từ khóa, không hiểu câu phức tạp.

### 7.3 Hướng phát triển (P2)

- Mã giảm giá, phí giao hàng theo khu vực, nhiều địa chỉ giao hàng.
- Đăng nhập bằng Google; xác minh email khi đăng ký.
- Lưu ngày giao / ngày thanh toán để thống kê chính xác; xuất báo cáo Excel.
- Chat thời gian thực bằng SignalR thay cho hỏi lại 3 giây.
- Chatbot dùng mô hình ngôn ngữ (có giới hạn chi phí), gợi ý sách theo lịch sử mua.

---

## Phụ lục A – Hướng dẫn chạy

Chi tiết trong `HUONG_DAN.md`. Tóm tắt:

1. Tạo CSDL: `sqlcmd -S . -E -f 65001 -i Database\BOOKSTORE.sql` (hoặc phục hồi `Database\BOOKSTORE.bak`).
2. Mở `BookStore2.sln` bằng Visual Studio, Build; chạy `BookStoreWeb` trên IIS Express (cổng 8086).
3. Tài khoản mẫu: `admin / 123456` (quản trị), `khach / 123456` (khách hàng).
4. (Tùy chọn) Chép `Secrets.config.example` thành `Secrets.config`, điền Gmail và VNPay sandbox.
5. Kiểm thử: `python Tests/api_test.py`, `python Tests/e2e_flow.py` (khi web đang chạy).

## Phụ lục B – Bảng đối chiếu yêu cầu

| Mã | Yêu cầu | Trạng thái | Bằng chứng |
|---|---|---|---|
| R1 | Khung 4 project + CompositionRoot | Đạt | Mục 4.1; kiểm tra G4 |
| R2 | CSDL 10 bảng, script chạy lại được, `.bak` | Đạt | `Database/BOOKSTORE.sql`, `BOOKSTORE.bak` (đã `RESTORE VERIFYONLY`) |
| R3 | Giao diện khách, menu 2 cấp từ CSDL, trang chủ | Đạt | Mục 5.1 |
| R4 | Danh sách / chi tiết / tìm kiếm (tên + lớp + khoảng giá), điểm đánh giá | Đạt | Mục 5.1; `api_test.py` |
| R5 | Giỏ Session + CSDL, gộp khi đăng nhập, không vượt tồn kho | Đạt | `api_test.py`; kiểm tra tay |
| R6 | Đăng ký, đăng nhập MD5, hồ sơ, đổi mật khẩu, tài khoản khóa | Đạt | Kiểm tra tay; `api_test.py` |
| R7 | Quên mật khẩu OTP qua email (10 phút, 1 lần) | Đạt (email ghi ra file) | Kiểm tra tay: sai mã, hết hạn, dùng lại, sai 5 lần |
| R8 | Đặt hàng COD (1 giao dịch, trừ kho, xóa giỏ) | Đạt | `e2e_flow.py` |
| R9 | Thanh toán VNPay, IPN không xử lý trùng | Đạt (cổng giả lập) | `e2e_flow.py`; IPN trả 02 / 97 |
| R10 | Email đặt đơn / đổi trạng thái, lỗi gửi không hỏng đơn | Đạt (ghi ra file) | `e2e_flow.py`; thử chặn ghi thư mục mail |
| R11 | Đơn của tôi, thanh tiến trình, hủy, hóa đơn | Đạt | Mục 5.1 |
| R12 | Đánh giá đơn đã giao, mỗi đơn 1 lần | Đạt | `e2e_flow.py` |
| R13 | Phân quyền trang khách / quản trị | Đạt | `api_test.py` (401 / 403) |
| R14 | Quản trị danh mục, xóa hàng loạt, không xóa danh mục còn sách | Đạt | Kiểm tra tay |
| R15 | Quản trị sách: lọc, ẩn/hiện, xóa, upload ảnh, mô tả, cảnh báo tồn kho | Đạt | Kiểm tra tay (file giả ảnh, ảnh 3 MB, HTML độc) |
| R16 | Quản trị đơn 6 trạng thái, chỉ nút bước kế tiếp + Hủy | Đạt | `e2e_flow.py` |
| R17 | Khóa / phân quyền, không tự khóa mình | Đạt | Kiểm tra tay |
| R18 | REST API, JSON camelCase, mã lỗi đúng | Đạt | `api_test.py` 44/44 |
| R19 | Dashboard Chart.js, chỉ tính đơn giao thành công | Đạt | Mục 5.3; đối chiếu SQL |
| R20 | Chat với nhân viên, tin chưa đọc, hỏi lại 3 giây | Đạt | Kiểm tra tay; `api_test.py` |
| R21 | Chatbot Cú Bông theo từ khóa, tìm sách, gặp nhân viên | Đạt | Mục 5.1 |
| R22 | Đếm lượt truy cập / người online | Đạt | Chân trang |
