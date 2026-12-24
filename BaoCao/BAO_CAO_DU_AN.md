# BÁO CÁO ĐỒ ÁN MÔN LẬP TRÌNH WEB VỚI ASP.NET

## Đề tài: Website bán sách giáo khoa & sách tham khảo “Nhà Sách SGK” (`BookStore2`)

* **Sinh viên thực hiện:** Nguyễn Phước Thanh — Email: `0024419349@student.dthu.edu.vn`
* **Công nghệ cốt lõi:** ASP.NET Web Forms (.NET Framework 4.8), ASP.NET Web API 2, C#, LINQ to SQL, SQL Server, Chart.js, VNPay (HMAC-SHA512)
* **Kho mã nguồn:** https://github.com/PhuocThanh2207/BookStore2
* **Thời gian hoàn thiện:** Tháng 12/2026

---

## MỤC LỤC

1. Giới thiệu đề tài và mục tiêu
2. Kiến trúc hệ thống (Clean Architecture 4 lớp)
3. Phân tích và thiết kế hệ thống (Use Case, Tuần tự, Cơ sở dữ liệu 12 bảng)
4. Thiết kế REST API và cơ chế bảo mật
5. Minh họa toàn bộ chức năng dự án (36 ảnh chụp màn hình)
   - 5.1 Phân hệ Khách vãng lai & Tìm kiếm – Chatbot
   - 5.2 Phân hệ Tài khoản (Đăng ký, Đăng nhập, Quên/Đặt lại mật khẩu, Hồ sơ)
   - 5.3 Phân hệ Mua hàng, Thanh toán COD / VNPay, Đơn hàng, Hóa đơn, Đánh giá & Chat
   - 5.4 Phân hệ Quản trị (7 menu & Phân quyền tài khoản đến từng menu)
   - 5.5 Giao diện tương thích điện thoại (Responsive Mobile)
6. Kết quả kiểm thử hệ thống (96/96 kịch bản đạt)
7. Hướng dẫn cài đặt, chạy dự án và hướng phát triển

---

## 1. Giới thiệu đề tài và mục tiêu

### 1.1 Đặt vấn đề
Vào mỗi đầu năm học, phụ huynh và học sinh cần mua trọn bộ từ 5 đến 14 cuốn sách giáo khoa đúng theo từng lớp (lớp 1 đến lớp 12), kèm theo sách tham khảo, truyện cổ tích, truyện tranh giải trí. Việc mua lẻ tại các trang thương mại điện tử tổng hợp thường gây mất thời gian tìm kiếm và dễ thiếu cuốn.

Website **“Nhà Sách SGK” (`BookStore2`)** được xây dựng nhằm giải quyết trực tiếp bài toán này:
* **Chọn lớp → xem trọn bộ → thêm cả bộ vào giỏ chỉ với 1 lần bấm**, giúp phụ huynh mua đủ sách nhanh chóng.
* Tích hợp **338 đầu sách** gồm sách giáo khoa lớp 1–12 (125 cuốn), sách tham khảo – cổ tích – giải bài tập (24 cuốn) và truyện tranh có ảnh bìa (189 cuốn).
* Hỗ trợ đầy đủ cả **thanh toán khi nhận hàng (COD)** và **thanh toán trực tuyến VNPay** (ký HMAC-SHA512, có cổng giả lập khi chạy trên máy), gửi email thông báo đơn hàng/OTP, **chatbot Cú Bông** tư vấn nhanh, **chat trực tiếp** giữa khách và nhân viên, **thống kê doanh thu bằng biểu đồ Chart.js**, và **phân quyền tài khoản quản trị đến từng menu**.

### 1.2 Phạm vi đối tượng và công nghệ
* **Tác nhân sử dụng:** Khách vãng lai, Khách hàng đã đăng nhập, Quản trị viên (được phân quyền chi tiết đến từng mục trong 7 menu quản trị), Cổng thanh toán VNPay và Máy chủ gửi email SMTP (Gmail).
* **Nền tảng & Công nghệ:**
  * Backend: ASP.NET Web Forms (.NET Framework 4.8), ASP.NET Web API 2 (JSON camelCase), C# 7.3 (thư viện) & C# 5 (`BookStoreWeb`).
  * Truy cập dữ liệu: SQL Server 2022/2025, LINQ to SQL (`BookStoreDataContext`), mô hình Repository & Unit of Work.
  * Frontend: HTML5, CSS3 (Design Tokens riêng tại `tokens.css`), JavaScript thuần (`fetch` API), Chart.js 4.4.1.

---

## 2. Kiến trúc hệ thống (Clean Architecture 4 lớp)

Dự án được tổ chức thành **4 project** tách biệt rõ ràng trong `BookStore2.sln` theo quy tắc phụ thuộc một chiều hướng vào lõi nghiệp vụ (`Domain`):

![Hình 2.1 – Sơ đồ kiến trúc 4 lớp Clean Architecture](so_do/1-kien-truc.png)

| Project | Vai trò | Thành phần tiêu biểu | Phụ thuộc |
|---|---|---|---|
| **`BookStore.Domain`** | Vòng 1 – Lõi nghiệp vụ | Entities (`Book`, `Category`, `Account`, `AdminMenu`, `Cart`, `Order`, `Payment`, `Review`, `PasswordReset`, `ChatMessage`), Enums, `DomainException` | Không phụ thuộc project nào; không `using System.Web` hay `System.Data` |
| **`BookStore.Application`** | Vòng 2 – Ca sử dụng | Use Cases (`CatalogUseCases`, `AccountUseCases`, `CartUseCases`, `OrderUseCases`, `PaymentUseCases`, `ReviewUseCases`, `ChatUseCases`, `ChatBotUseCases`, nhóm `Admin/*`), DTOs, Ports (`IUnitOfWork`, `IRepositories`, `IServices`), `Result<T>` | Chỉ phụ thuộc `BookStore.Domain` |
| **`DataAccess`** | Vòng 3 – Hạ tầng dữ liệu & dịch vụ | LINQ to SQL (`BookStore.dbml`, `AdminMenu.Mappings.cs`, `PasswordReset.Attempts.cs`), `LinqUnitOfWork`, 11 Repository, `Md5PasswordHasher`, `SmtpEmailSender`, `PickupDirectoryEmailSender`, `VnPayGateway`, `FileImageStorage` | `BookStore.Application`, `BookStore.Domain` |
| **`BookStoreWeb`** | Vòng 4 – Trình bày & API | Các trang `.aspx`, Master Pages (`Site.master`, `Admin.master`), Web API 2 Controllers (`/api/*`), `BasePage`/`AdminPage`, `SessionCurrentUser`, `CompositionRoot` | `Application`, `Domain` (**duy nhất** `App_Code/CompositionRoot.cs` được tham chiếu `DataAccess`) |

---

## 3. Phân tích và thiết kế hệ thống

### 3.1 Sơ đồ Use Case

![Hình 3.1 – Sơ đồ Use Case tổng quát hệ thống Nhà Sách SGK](so_do/5-use-case.png)

* **Khách vãng lai:** Xem trang chủ, duyệt bộ sách theo lớp (1–12), xem sách mới & truyện tranh, xem chi tiết sách và đánh giá, tìm kiếm kết hợp lọc lớp & khoảng giá, thêm/sửa/xóa giỏ hàng lưu trong `Session`, hỏi chatbot Cú Bông, đăng ký tài khoản, đăng nhập, quên/đặt lại mật khẩu bằng mã OTP 6 số.
* **Khách hàng:** Kế thừa mọi quyền khách vãng lai + giỏ hàng lưu CSDL (tự động gộp giỏ Session khi đăng nhập), đặt hàng COD hoặc VNPay, theo dõi tiến trình 5 bước của đơn hàng, hủy đơn khi còn chờ xác nhận, in hóa đơn khổ A4, gửi đánh giá 1–5 sao cho đơn đã giao thành công, cập nhật hồ sơ & đổi mật khẩu, chat trực tiếp với nhân viên.
* **Quản trị viên (phân quyền đến từng menu):** Tổng quan (`home`), Quản lý danh mục (`categories`), Quản lý sách (`books`), Quản lý đơn hàng (`orders`), Quản lý tài khoản & Phân quyền menu (`accounts`), Chat với khách (`chat`), Thống kê doanh thu (`dashboard`).

### 3.2 Sơ đồ tuần tự các luồng nghiệp vụ trọng tâm

**Luồng đặt hàng COD:** Toàn bộ thao tác tạo đơn (`Orders`), ghi chi tiết (`OrderDetails`), trừ tồn kho (`PageItems.Stock`) và xóa giỏ (`Carts`) được gói trong **1 giao dịch duy nhất (`IUnitOfWork.Commit()`)** kèm cơ chế `RunWithRetry` xử lý xung đột khi 2 người cùng mua cuốn cuối. Email xác nhận gửi sau khi lưu thành công để lỗi mạng không làm hỏng đơn.

![Hình 3.2 – Sơ đồ tuần tự đặt hàng COD](so_do/3-tuan-tu-dat-hang.png)

**Luồng thanh toán trực tuyến VNPay:** Cả trang trả về (`PaymentReturn.aspx`) và IPN (`/api/payments/vnpay/ipn`) dùng chung 1 hàm xử lý: xác thực chữ ký `HMAC-SHA512` → đối chiếu số tiền → kiểm tra chống trùng `TxnRef` trên bảng `Payments` → cập nhật trạng thái thanh toán hoặc hoàn kho nếu thất bại/hủy.

![Hình 3.3 – Sơ đồ tuần tự thanh toán VNPay](so_do/4-tuan-tu-vnpay.png)

### 3.3 Thiết kế Cơ sở dữ liệu (12 bảng)

CSDL `BOOKSTORE` gồm **12 bảng** (10 bảng nghiệp vụ bán hàng gốc + 2 bảng mới `AdminMenus` và `AccountMenuPermissions` phục vụ phân quyền đến từng menu quản trị):

![Hình 3.4 – Lược đồ cơ sở dữ liệu gốc BOOKSTORE](so_do/2-erd.png)

| STT | Tên bảng | Mô tả | Khóa chính & Ràng buộc chính |
|---|---|---|---|
| 1 | `Accounts` | Tài khoản khách hàng & quản trị | PK `Username`; `Email` UNIQUE; `Permission` (`0` khách / `1` quản trị); `Lock` (`0/1`) |
| 2 | `Menus` | Danh mục cấp học (`Parent = 0`) và lớp/thể loại | PK `ID_MN`; `Pos` thứ tự; `Hide` ẩn/hiện |
| 3 | `PageItems` | Đầu sách giáo khoa, tham khảo & truyện tranh (338 cuốn) | PK `ID_P`; FK `ID_MN → Menus`; `Price >= 0`, `Stock >= 0`, `OrderKey` lượt xem |
| 4 | `Carts` | Giỏ hàng của khách hàng đã đăng nhập | PK (`Username`, `ID_P`); FK `Accounts`, `PageItems` |
| 5 | `Orders` | Đơn đặt hàng (72 đơn mẫu) | PK `ID_OD`; FK `Username`; `Status` (0–5), `PaymentMethod` (COD/VNPay), `PaymentStatus` |
| 6 | `OrderDetails` | Chi tiết từng cuốn sách trong đơn (chốt giá tại thời điểm mua) | PK (`ID_OD`, `ID_P`); FK `Orders`, `PageItems` |
| 7 | `Payments` | Lịch sử giao dịch VNPay (chống xử lý trùng) | PK `ID_PM`; `TxnRef` UNIQUE; FK `Orders` |
| 8 | `PasswordResets` | Mã OTP đặt lại mật khẩu (lưu băm SHA-256) | PK `ID_PR`; FK `Username`; hết hạn 10 phút, tối đa 5 lần nhập sai (`Attempts`) |
| 9 | `Reviews` | Đánh giá đơn hàng đã giao (1–5 sao + nhận xét) | PK `ID_RV`; `ID_OD` UNIQUE (mỗi đơn đánh giá 1 lần) |
| 10 | `ChatMessages` | Tin nhắn trao đổi giữa khách hàng và nhân viên | PK `ID_CM`; FK `Username`, `AdminUsername`; `IsRead` |
| 11 | **`AdminMenus`** *(mới)* | Danh mục **7 menu quản trị** (`/admin/*`) | PK `Code` (`home`, `categories`, `books`, `orders`, `accounts`, `chat`, `dashboard`); `Title`, `Url`, `Icon`, `Description`, `SortOrder` |
| 12 | **`AccountMenuPermissions`** *(mới)* | Bảng nối phân quyền giữa tài khoản quản trị và từng menu | PK (`Username`, `MenuCode`); FK `Accounts(Username)` & `AdminMenus(Code)` (`ON DELETE CASCADE`); lưu `GrantedAt`, `GrantedBy` |

---

## 4. Thiết kế REST API và cơ chế bảo mật

### 4.1 Hệ thống REST API (ASP.NET Web API 2 — tiền tố `/api`)

| Nhóm | Endpoint | Quyền truy cập |
|---|---|---|
| **Sách & Danh mục** | `GET books`, `GET books/{id}`, `GET books/search`, `GET books/{id}/reviews`, `GET books/new`, `GET books/popular`, `GET categories` | Công khai |
| **Giỏ hàng** | `GET cart`, `POST cart/items`, `PUT cart/items/{id}`, `DELETE cart/items/{id}` | Khách (Quản trị → `403`) |
| **Đơn hàng** | `POST orders`, `GET orders/mine`, `GET orders/{id}`, `POST orders/{id}/cancel`, `POST orders/{id}/review` | `[RequireCustomer]` |
| **Thanh toán** | `POST payments/vnpay/{orderId}`, `GET payments/vnpay/ipn` | Khách / VNPay |
| **Chat & Chatbot** | `POST chatbot/ask` (công khai); `GET/POST chat/messages`, `GET chat/unread` | `[RequireCustomer]` |
| **Quản trị theo menu** | `POST admin/orders/{id}/next`, `POST admin/orders/{id}/cancel` | `[RequireAdmin("orders")]` |
| **Quản trị theo menu** | `GET/POST admin/chat/threads`, `GET/POST admin/chat/{username}` | `[RequireAdmin("chat")]` |
| **Quản trị theo menu** | `GET admin/dashboard?from=&to=` | `[RequireAdmin("dashboard")]` |

### 4.2 Các lớp bảo mật đã triển khai
1. **Phân quyền 3 tầng (UI + Page + Use Case / API):**
   * `Admin.master` đọc bảng `AdminMenus` và chỉ hiển thị những mục tài khoản được cấp.
   * Mỗi trang `/admin/*.aspx.cs` kế thừa `AdminPage` và khai báo `RequiredMenuCode`: nếu người dùng gõ thẳng URL trang không có quyền sẽ bị chặn và chuyển hướng (`302`) về menu đầu tiên được cấp kèm thông báo, hoặc về `admin/NoAccess.aspx` nếu có `0/7` menu.
   * Mọi Use Case quản trị và API `[RequireAdmin("menuCode")]` đều kiểm tra lại quyền trực tiếp từ CSDL mỗi request (`BasePage.OnInit` / `RequireCustomerAttribute.OnAuthorization`) — thay đổi quyền hoặc khóa tài khoản **có hiệu lực ngay lập tức** không cần đăng nhập lại.
   * Chặn tự khóa, chặn tự bỏ quyền quản trị và chặn tự bỏ quyền menu **Tài khoản (`accounts`)** của chính mình.
2. **Chống CSRF:** Mọi API ghi (`POST`, `PUT`, `DELETE`) bắt buộc có header `X-Requested-With: XMLHttpRequest`, thiếu trả `403`.
3. **Chống Session Fixation & Dò mật khẩu:** Sau khi đăng nhập thành công, phiên cũ bị hủy và chuyển sang `ASP.NET_SessionId` mới qua token dùng 1 lần (`SessionCurrentUser.SignInWithNewSession`). Nhập sai mật khẩu 5 lần trong 10 phút sẽ bị tạm khóa 5 phút (`LoginThrottle`).
4. **Chống XSS & Upload độc hại:** Toàn bộ mô tả sách được lọc HTML ở máy chủ (`HtmlSanitizer`), tin nhắn chat luôn mã hóa văn bản, ảnh bìa tải lên được kiểm tra chữ ký nhị phân nội dung file và giới hạn ≤ 2 MB (`FileImageStorage`).

---

## 5. Minh họa toàn bộ chức năng dự án (36 ảnh chụp màn hình)

### 5.1 Phân hệ Khách vãng lai, Tìm kiếm & Chatbot Cú Bông

**Trang chủ (`Default.aspx`):** Hiển thị khu vực giới thiệu, lối tắt chọn nhanh theo lớp 1–12, mục sách tham khảo/truyện tranh mới về, mục sách được xem nhiều và bộ đếm lượt truy cập / người đang online ở chân trang.

![Trang chủ Nhà Sách SGK](anh/01-trang-chu.png)

![Khu vực chọn trọn bộ sách giáo khoa theo lớp 1–12](anh/02-bo-sach-theo-lop.png)

![Khu vực Sách tham khảo & Truyện tranh mới về](anh/03-sach-moi.png)

**Danh mục theo lớp & Truyện tranh (`BookLists.aspx`):** Xem toàn bộ sách của một lớp kèm nút **Thêm trọn bộ vào giỏ** (tính sẵn tổng giá và số cuốn), hoặc duyệt danh mục Truyện tranh gồm 189 cuốn có ảnh bìa thật.

![Danh sách trọn bộ sách giáo khoa Lớp 6](anh/04-danh-sach-lop-6.png)

![Danh mục Truyện tranh có ảnh bìa thật (189 cuốn)](anh/04b-truyen-tranh.png)

**Chi tiết sách (`ViewBook.aspx`):** Hiển thị ảnh bìa, tác giả, nhà xuất bản, giá bán, tồn kho, mô tả chi tiết, điểm đánh giá trung bình, nhận xét của người mua (che tên bảo mật) và nút thêm vào giỏ hàng bằng Ajax.

![Trang chi tiết sách kèm thông tin tồn kho và đánh giá](anh/05-chi-tiet-sach.png)

**Tìm kiếm & Lọc đa tiêu chí (`Search.aspx`):** Hỗ trợ tìm không dấu theo tên/tác giả, lọc kết hợp theo lớp và khoảng giá (từ – đến), xử lý an toàn khi nhập ký tự đặc biệt như `<script>`.

![Tìm kiếm sách kết hợp lọc theo lớp và khoảng giá](anh/06-tim-kiem-loc-gia.png)

**Chatbot Cú Bông:** Gắn cố định ở góc phải mọi trang khách, trả lời tự động theo từ khóa (báo giá trọn bộ theo lớp, tìm sách theo môn/tên truyện, chính sách giao hàng – thanh toán – đổi trả) mà không cần gọi API trả phí.

![Khung trợ lý Chatbot Cú Bông giải đáp giá bộ sách và tìm truyện](anh/07-chatbot-cu-bong.png)

---

### 5.2 Phân hệ Tài khoản (Đăng ký, Đăng nhập, Quên mật khẩu, Hồ sơ)

**Đăng ký & Đăng nhập (`Register.aspx`, `Login.aspx`):** Kiểm tra hợp lệ họ tên, email duy nhất, số điện thoại, độ dài mật khẩu; đăng nhập xong tự động gộp giỏ hàng từ Session vào CSDL và đổi mã phiên bảo mật.

![Trang đăng ký tài khoản khách hàng mới](anh/08-dang-ky.png)

![Trang đăng nhập có chống dò mật khẩu và đổi mã phiên](anh/08b-dang-nhap.png)

**Quên mật khẩu & Đặt lại mật khẩu (`ForgotPassword.aspx`, `ResetPassword.aspx`):** Sinh mã OTP 6 chữ số an toàn (lưu bản băm SHA-256, hiệu lực 10 phút, tối đa 5 lần nhập sai) và gửi qua Gmail SMTP hoặc lưu file `.eml` khi chạy thử trên máy.

![Trang yêu cầu gửi mã OTP quên mật khẩu](anh/08c-quen-mat-khau.png)

![Trang nhập mã OTP 6 số để đặt lại mật khẩu mới](anh/08d-dat-lai-mat-khau.png)

**Quản lý hồ sơ cá nhân (`Account.aspx`):** Cho phép khách hàng cập nhật họ tên, email, số điện thoại, địa chỉ giao hàng mặc định và đổi mật khẩu.

![Trang quản lý thông tin tài khoản và đổi mật khẩu](anh/16-tai-khoan.png)

---

### 5.3 Phân hệ Mua hàng, Thanh toán COD / VNPay, Đơn hàng, Hóa đơn & Chat

**Giỏ hàng (`Cart.aspx`) và Đặt hàng (`Checkout.aspx`):** Tăng/giảm số lượng, xóa dòng, tự động kiểm tra tồn kho và sách ngừng bán; chọn phương thức thanh toán **COD** hoặc **VNPay**.

![Trang giỏ hàng kiểm tra tồn kho và tổng tiền](anh/09-gio-hang.png)

![Trang xác nhận thông tin giao hàng và chọn phương thức thanh toán](anh/10-dat-hang.png)

**Thanh toán trực tuyến VNPay (`VnPaySimulator.aspx`, `PaymentReturn.aspx`):** Khi chưa cấu hình khóa sandbox thật, hệ thống chuyển sang cổng giả lập ký `HMAC-SHA512` giống hệt VNPay cho phép thử đủ 3 kịch bản *Thành công / Hủy / Không đủ số dư* rồi cập nhật đơn và gửi email xác nhận.

![Cổng thanh toán VNPay giả lập ký HMAC-SHA512](anh/11-cong-thanh-toan-gia-lap.png)

![Trang kết quả thanh toán VNPay thành công](anh/12-thanh-toan-thanh-cong.png)

**Đơn hàng của tôi, Chi tiết đơn, Đánh giá & Hóa đơn A4 (`Orders.aspx`, `OrderDetail.aspx`, `Invoice.aspx`):** Lọc đơn theo trạng thái, xem thanh tiến trình 5 bước, hủy đơn khi còn *Chờ xác nhận* (tự hoàn kho), đánh giá 1–5 sao khi đã giao thành công và in hóa đơn chuẩn khổ A4.

![Danh sách đơn hàng của khách lọc theo trạng thái](anh/13-don-cua-toi.png)

![Chi tiết đơn hàng 5 bước kèm phần đánh giá đã gửi](anh/14-chi-tiet-don-da-danh-gia.png)

![Mẫu hóa đơn bán hàng chuẩn khổ A4 có thể in trực tiếp](anh/15-hoa-don.png)

**Chat trực tiếp với nhân viên & Email thông báo đơn hàng:** Khách hàng nhắn tin theo thời gian thực (tự làm mới mỗi 3 giây, hiện chấm đỏ khi có tin chưa đọc); hệ thống tự động gửi email xác nhận khi đặt đơn hoặc khi quản trị đổi trạng thái.

![Tab chat trực tiếp với nhân viên hỗ trợ trong khung Cú Bông](anh/17-chat-nhan-vien.png)

![Mẫu email thông báo xác nhận đơn hàng tự động](anh/18-email-don-hang.png)

---

### 5.4 Phân hệ Quản trị (7 menu & Phân quyền tài khoản đến từng menu)

**1. Tổng quan (`admin/Default.aspx`):** Thống kê nhanh số sách đang bán, sách sắp hết hàng (< 10 cuốn), sách đang ẩn, tổng cấp học/lớp và các lối tắt xử lý việc cần làm (tự động ẩn các mục không có quyền).

![Trang Tổng quan khu vực quản trị](anh/20-qt-tong-quan.png)

**2. Thống kê doanh thu (`admin/Dashboard.aspx`):** Nạp dữ liệu JSON từ `GET /api/admin/dashboard` và vẽ biểu đồ bằng Chart.js (doanh thu theo ngày, 12 tháng gần nhất, theo cấp học, top 10 sách bán chạy), có nút mở bảng số liệu chi tiết.

![Trang Thống kê doanh thu và KPI bằng Chart.js](anh/21-qt-thong-ke.png)

**3. Quản lý đơn hàng (`admin/Orders.aspx`, `admin/OrderDetail.aspx`):** Lọc 6 trạng thái kèm số lượng, tìm theo mã đơn/SĐT/tên; xử lý đơn theo trình tự 1 chiều (`Chờ xác nhận → Đã xác nhận → Đang đóng gói → Đang giao hàng → Giao thành công`) hoặc hủy đơn hoàn kho, tự động gửi email báo khách.

![Trang quản lý danh sách đơn hàng với 6 tab trạng thái](anh/22-qt-don-hang.png)

![Trang chi tiết xử lý đơn hàng và chuyển bước trạng thái](anh/23-qt-xu-ly-don.png)

**4. Quản lý sách (`admin/Books.aspx`, `admin/BookEdit.aspx`):** Lọc theo cấp/lớp, trạng thái (*đang bán / đang ẩn / sắp hết hàng*), thao tác ẩn/hiện/xóa hàng loạt (chặn xóa sách đã nằm trong đơn hàng); form thêm/sửa có tải ảnh bìa kiểm tra nội dung file và trình soạn thảo mô tả có lọc HTML chống XSS.

![Trang quản lý danh sách sách, tồn kho và thao tác hàng loạt](anh/24-qt-sach.png)

![Trang thêm và sửa thông tin sách kèm tải ảnh bìa và soạn thảo mô tả](anh/25-qt-sua-sach.png)

**5. Quản lý danh mục (`admin/Categories.aspx`):** Quản lý 2 cấp (Cấp học / Nhóm lớn → Lớp / Thể loại), hỗ trợ thêm/sửa/ẩn/xóa hàng loạt và chặn xóa danh mục vẫn còn lớp con hoặc còn sách.

![Trang quản lý danh mục cấp học và lớp](anh/26-qt-danh-muc.png)

**6. Chat với khách hàng (`admin/Chat.aspx`):** Hiển thị danh sách các cuộc trò chuyện kèm số tin chưa đọc, tự làm mới định kỳ và cho phép nhân viên trả lời trực tiếp.

![Trang quản trị trả lời tin nhắn chat của khách hàng](anh/28-qt-chat.png)

**7. Quản lý tài khoản & Phân quyền đến từng menu (`admin/Accounts.aspx`, `admin/Permissions.aspx`, `admin/NoAccess.aspx`):**
* Trang **Tài khoản** hỗ trợ tìm kiếm, khóa/mở khóa, cấp/bỏ quyền quản trị, hiển thị trực quan số menu đang được cấp (`7/7 menu`, `2/7 menu`…) và nút **Phân quyền**.
* Trang **Phân quyền menu** cho phép tích chọn từng mục trong 7 menu quản trị (có nút *Chọn tất cả / Bỏ chọn tất cả*, khóa mục *Tài khoản* khi đang chỉnh sửa chính mình để tránh tự khóa quyền).
* Khi một tài khoản quản trị chỉ được cấp 2 menu (*Đơn hàng* và *Chat với khách*), thanh menu bên trái tự động ẩn 5 mục còn lại và chặn cả truy cập URL trực tiếp lẫn API. Nếu bị thu hồi hết `0/7` menu, hệ thống chuyển sang trang thông báo `NoAccess.aspx` mà không gây vòng lặp.

![Trang quản lý tài khoản hiển thị số menu được cấp và nút Phân quyền](anh/27-qt-tai-khoan.png)

![Trang phân quyền chi tiết đến từng menu quản trị](anh/27b-qt-phan-quyen-menu.png)

![Giao diện tài khoản nhân viên chỉ được cấp 2 menu (Đơn hàng và Chat với khách)](anh/27c-qt-nhan-vien-gioi-han.png)

![Trang thông báo khi tài khoản quản trị chưa được cấp menu nào](anh/27d-qt-chua-cap-quyen.png)

---

### 5.5 Giao diện tương thích điện thoại (Responsive Mobile)

Toàn bộ giao diện khách hàng và quản trị được thiết kế responsive, tự động co giãn lưới sách, thu gọn menu thành thanh cuộn ngang trên màn hình điện thoại (390×844) không bị tràn ngang.

![Giao diện trang chủ trên màn hình điện thoại](anh/30-dien-thoai-trang-chu.png)

![Giao diện trang chi tiết sách trên màn hình điện thoại](anh/31-dien-thoai-chi-tiet.png)

---

## 6. Kết quả kiểm thử hệ thống (96/96 kịch bản đạt)

Sau khi hoàn thiện tính năng phân quyền theo từng menu, toàn bộ dự án đã được **Rebuild** sạch (0 lỗi biên dịch) và kiểm thử tự động trên **96 kịch bản** bao phủ mọi tầng (Database, API, trang `.aspx`, E2E mua hàng, bảo mật và phân quyền menu):

| Nhóm kiểm thử | Số kịch bản | Kết quả | Chi tiết xác minh |
|---|---|---|---|
| Kiến trúc & Biên dịch | Kiểm tra tĩnh + Rebuild | **Đạt** | 0 tham chiếu `DataAccess` ngoài `CompositionRoot`; 0 `System.Web`/`System.Data` trong Domain/Application; 0 lỗi build |
| CSDL & Ảnh bìa | 3/3 | **Đạt** | 338/338 ảnh bìa tồn tại trên đĩa; 0 lỗi khóa ngoại danh mục; đủ 7 menu `AdminMenus` |
| Public API & Bảo mật | 25/25 | **Đạt** | Sách, danh mục, tìm kiếm, giỏ Session, chống CSRF (`403`), chưa đăng nhập (`401`), IPN VNPay sai chữ ký (`97`), chatbot |
| Khách hàng & Session | 16/16 | **Đạt** | Đổi `ASP.NET_SessionId` sau đăng nhập, vô hiệu hóa session cũ, chặn xem/hủy đơn người khác (`404`), chặn gọi API admin (`403`), đặt/hủy COD |
| E2E Mua hàng & VNPay | 20/20 | **Đạt** | Trọn luồng COD → duyệt 4 bước → Giao thành công → Đánh giá 5 sao → chặn đánh giá lần 2 → xem Hóa đơn; luồng VNPay → `VnPaySimulator.aspx` |
| Ma trận toàn bộ trang `.aspx` | 24/24 | **Đạt** | 23 trang × 3 vai (khách vãng lai / khách / admin) + `Invoice.aspx` + chống crash `<script>` — **0 lỗi 500 / YSOD** |
| Phân quyền theo từng menu | 7/7 | **Đạt** | Kiểm tra giới hạn sidebar, chặn URL trực tiếp (`302`), chặn API (`403`), chặn xem hóa đơn khi thiếu quyền `orders`, chặn tự bỏ quyền `accounts`, `0/7` menu → `NoAccess.aspx`, khóa tài khoản đá ra ngay |
| Chống dò mật khẩu | 1/1 | **Đạt** | Nhập sai 5 lần liên tiếp → lần 6 bị tạm khóa |
| **Tổng cộng** | **96/96** | **100% Đạt** | **0 lỗi bug, 0 file exception trong `App_Data/Logs`** |

---

## 7. Hướng dẫn cài đặt, chạy dự án và hướng phát triển

### 7.1 Hướng dẫn chạy nhanh trên máy cục bộ
1. **Khởi tạo CSDL SQL Server (`BOOKSTORE`):**
   ```powershell
   cd Database
   sqlcmd -S .\SQLEXPRESS -E -C -f 65001 -i BOOKSTORE.sql
   ```
   *(Hoặc restore từ `Database\BOOKSTORE.bak` nếu dùng SQL Server 2025. Nếu máy dùng instance mặc định `.`, đổi `-S .\SQLEXPRESS` thành `-S .` và cập nhật `Data Source=.` trong `BookStoreWeb\Web.config`.)*
2. **Build & Chạy:**
   * Mở `BookStore2.sln` bằng Visual Studio → **Build Solution** → đặt `BookStoreWeb` làm **Startup Project** → bấm **F5** (chạy tại `http://localhost:8086/`).
3. **Tài khoản mẫu:** Quản trị viên `admin` / `123456` (đủ 7/7 menu), Khách hàng `khach` / `123456`.

### 7.2 Kết luận và hướng phát triển
Dự án **Nhà Sách SGK (`BookStore2`)** đã hoàn thành đầy đủ các chức năng thương mại điện tử, quản trị và đặc biệt là cơ chế **phân quyền chi tiết đến từng menu** áp dụng đồng bộ từ cơ sở dữ liệu, tầng nghiệp vụ, API cho tới giao diện người dùng.

Trong giai đoạn tiếp theo, hệ thống có thể mở rộng thêm:
* Phân quyền sâu hơn theo từng **hành động CRUD** (*Xem / Thêm / Sửa / Xóa*) trong mỗi menu quản trị và hỗ trợ **nhóm quyền (Role Template)** để gán nhanh cho nhân viên mới.
* Tích hợp mã giảm giá (voucher), quản lý nhiều kho sách và nâng cấp kết nối chat thời gian thực bằng SignalR/WebSocket.
