# Hướng dẫn chạy BookStore2

## 1. Tạo CSDL
```powershell
cd Database
sqlcmd -S . -E -f 65001 -i BOOKSTORE.sql
```
Tạo lại CSDL `BOOKSTORE` từ đầu (10 bảng, 125 sách, 60 đơn mẫu). Tài khoản: `admin` / `123456`, `khach` / `123456`.

## 2. Build
Mở `BookStore2.sln` bằng Visual Studio → Build Solution. Ba thư viện (Domain, Application, DataAccess) build xong sẽ tự chép dll sang `BookStoreWeb\bin`.

Hoặc dòng lệnh:
```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" BookStore2.sln -v:m
```

## 3. Chạy
Trong VS: chuột phải `BookStoreWeb` → View in Browser (cổng 8086). Hoặc:
```powershell
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"$PWD\BookStoreWeb" /port:8086
```

## 4. Kiến trúc (4 project)
| Project | Vòng | Tham chiếu |
|---|---|---|
| `BookStore.Domain` | Entity, Value Object, Enum, luật nghiệp vụ | không gì |
| `BookStore.Application` | Use Case, DTO, Ports, `Result` | Domain |
| `DataAccess` | LINQ to SQL (`BookStore.dbml`), repository, MD5 | Application, Domain |
| `BookStoreWeb` | Trang .aspx, Web API, `CompositionRoot` | Application, Domain (DataAccess **chỉ** ở CompositionRoot) |

Kiểm tra quy tắc phụ thuộc: trong `BookStoreWeb` chỉ `App_Code/CompositionRoot.cs` được nhắc tới `DataAccess`.

## 5. Thêm một chức năng
1. Luật → phương thức của Entity (Domain), vi phạm thì `DomainException.When(...)`.
2. Cần dữ liệu mới → thêm vào Port (`Application/Abstractions/Persistence`) rồi hiện thực trong `DataAccess/Persistence/Repositories`.
3. Use Case trong `Application/Features/<Nhóm>/`, kế thừa `UseCaseBase` (`Query` / `Run` / `RunWithRetry`), trả DTO hoặc `Result`.
4. Khai báo Use Case trong `CompositionRoot.cs`.
5. Trang / API controller gọi `CompositionRoot.<Nhóm>.<Hàm>(...)`.

**Lưu ý:** code trong `BookStoreWeb` (App_Code, .aspx.cs, .master.cs) được ASP.NET biên dịch khi chạy bằng **C# 5**: không dùng `=>` cho thuộc tính/phương thức, `?.`, `$"..."`, `nameof`, `out var`. Ba thư viện còn lại build bằng MSBuild (C# 7.3) nên dùng được.

CSS/JS nhúng bằng `Format.Asset("~/Layout/Style.css")` để có `?v=` theo ngày sửa file, trình duyệt luôn tải bản mới.

## 6. Sinh lại LINQ to SQL khi đổi CSDL
Kéo lại bảng trong designer `BookStore.dbml`, hoặc:
```powershell
$sm = "C:\Program Files (x86)\Microsoft SDKs\Windows\v10.0A\bin\NETFX 4.8 Tools\SqlMetal.exe"
cd DataAccess\Persistence
& $sm /server:. /database:BOOKSTORE /dbml:BookStore.dbml /namespace:DataAccess.Persistence /context:BookStoreDataContext /pluralize
& $sm /code:BookStore.designer.cs /language:csharp BookStore.dbml
```
Sau khi sinh lại: đổi `Type Name="Menus"` thành `Menu`, liên kết của PageItem thành `Member="Menu"`, hai liên kết của ChatMessage thành `Account` / `AdminAccount` (SqlMetal đặt tên chưa đẹp).

## 7. Design system
Xem `DESIGN_SYSTEM.md` và mở `BookStoreWeb/styleguide.html`.

## Sách tham khảo (truyện tranh, cổ tích, giải bài tập)

- Danh mục: `Sách tham khảo` (ID_MN 16) gồm Truyện tranh (17), Truyện cổ tích (18), Sách giải bài tập (19).
- 24 cuốn nằm trong `Database/SachThamKhao.csv` và được nạp trong `BOOKSTORE.sql` (ID_P 126–149).
- Bìa do script tự vẽ, không dùng ảnh của ai. Sửa CSV rồi chạy lại:
  `python Database/TaoBiaThamKhao.py` → ghi ra `BookStoreWeb/uploads/iconpages/tk_*.jpg`.
- Mục "Sách mới" ở trang chủ chỉ lấy sách thuộc nhóm này (`GetNewReferenceBooks`); "Bộ sách theo lớp" chỉ lấy SGK.

## Tài khoản và phân quyền (ngày 3)

- Trang: `Login.aspx`, `Register.aspx`, `Account.aspx` (hồ sơ + đổi mật khẩu), `admin/Default.aspx` (tạm, ngày 8 thay bằng Admin.master).
- Mỗi trang kế thừa 1 trong 3 lớp ở `App_Code/Pages/BasePage.cs`:
  - `BasePage`: trang công khai; mỗi lần tải trang kiểm tra lại tài khoản trong CSDL (bị khóa thì tự đăng xuất).
  - `CustomerPage`: phải đăng nhập.
  - `AdminPage`: phải là quản trị viên (Permission = 1); khách hàng bị đưa về trang đăng nhập kèm thông báo.
- Người đăng nhập nằm trong `Session["NguoiDung"]` (`App_Code/Security/SessionCurrentUser.cs`). Đăng xuất là nút trong menu tài khoản (postback, không phải link GET).
- Quản trị viên đăng nhập xong vào thẳng `admin/Default.aspx` và không thấy giỏ hàng.

## Giỏ hàng (ngày 4)

- Khách vãng lai: giỏ nằm trong `Session["GioHang"]` (`App_Code/Security/SessionCartStore.cs`). Đăng nhập / đăng ký xong thì giỏ này được **gộp** vào bảng `Carts` (cộng dồn, cắt bớt cho vừa tồn kho, có thông báo).
- Đã đăng nhập: giỏ đọc / ghi bảng `Carts`; đăng xuất rồi đăng nhập lại vẫn còn.
- Luật giỏ nằm ở Entity `BookStore.Domain/Entities/Cart.cs` (1–999 cuốn, không vượt tồn kho, tối đa 50 đầu sách).
- API (JSON, mọi request ghi cần header `X-Requested-With: XMLHttpRequest`):
  `GET api/cart` · `POST api/cart/items {bookId, quantity}` · `PUT api/cart/items/{id} {quantity}` · `DELETE api/cart/items/{id}`. Quản trị viên gọi → 403.
- Nút "+ Giỏ" trên thẻ sách dùng Ajax (`Layout/js/cart.js`, viết bằng `fetch`, không cần jQuery).
- Trang `Cart.aspx`: sửa số lượng, xóa dòng, xóa hết bằng postback. Sách ngừng bán tự bị bỏ; sách hết hàng thì khóa nút "Đặt hàng".

## Đặt hàng COD và đơn của tôi (ngày 5)

- Luồng: `Cart.aspx` → `Checkout.aspx` (người nhận, cách thanh toán) → `OrderDetail.aspx?id=&new=1`.
- Đặt hàng (`OrderUseCases.PlaceOrder`) trong **1 giao dịch**: ghi `Orders` + `OrderDetails`, trừ kho, xóa giỏ. Giá chốt vào `OrderDetails.Price`.
- Hai người cùng mua cuốn cuối: LINQ to SQL báo xung đột khi lưu → `RunWithRetry` đọc lại kho và thử lại, người sau nhận "chỉ còn 0 cuốn".
- `Orders.aspx`: lọc Tất cả / Chờ xác nhận / Đang xử lý / Đã giao / Đã hủy, 10 đơn mỗi trang.
- `OrderDetail.aspx`: thanh 5 bước; nút **Hủy đơn** chỉ khi còn "Chờ xác nhận", hủy thì hoàn kho.
- `Invoice.aspx`: hóa đơn in được (khổ A4). Chỉ chủ đơn hoặc quản trị viên xem được; người khác nhận 404.
- Trang mua hàng kế thừa `ShopperPage` (phải đăng nhập, quản trị viên bị đưa về trang quản trị).
- Gõ `<` `>` vào ô tìm kiếm: `Global.asax` bắt lỗi kiểm tra đầu vào của ASP.NET và hiện thông báo thân thiện. Ô ghi chú / địa chỉ / họ tên cho phép các ký tự này (luôn được mã hóa khi hiển thị).

## Email và quên mật khẩu (ngày 6)

**Bật gửi Gmail thật** (không bắt buộc để chạy thử):
1. Tài khoản Gmail → Bảo mật → bật **Xác minh 2 bước** → tạo **Mật khẩu ứng dụng** (16 ký tự).
2. Chép `BookStoreWeb/Secrets.config.example` thành `BookStoreWeb/Secrets.config`, điền `Smtp:User`, `Smtp:Password`, `Smtp:From`.
3. Chạy lại web. `Secrets.config` **không nộp kèm đồ án** và trình duyệt không tải được (đã chặn trong Web.config).

Chưa có `Secrets.config` → web **không gửi thật** mà lưu mỗi email thành file `.eml` trong `BookStoreWeb/App_Data/Mail` (mở bằng Outlook / Thunderbird, hoặc kéo vào trình duyệt). Trang đặt lại mật khẩu có ghi chú điều này khi chạy trên máy.

- **Quên mật khẩu:** `ForgotPassword.aspx` → mã 6 số (`RandomNumberGenerator`), chỉ lưu bản băm SHA-256 → `ResetPassword.aspx`.
  Mã hết hạn sau 10 phút, dùng 1 lần, sai 5 lần thì bị hủy (cột `PasswordResets.Attempts`, khai báo ở `DataAccess/Persistence/PasswordReset.Attempts.cs`). Tối đa 5 mã / giờ / tài khoản.
  Email không tồn tại vẫn hiện cùng một thông báo, không gửi gì.
- **Email đơn hàng:** gửi sau khi đơn đã lưu (`OrderEmails.OrderPlaced`). Gửi lỗi thì đơn vẫn thành công, lỗi ghi vào `App_Data/Logs/yyyy-MM-dd.log`. `OrderEmails.StatusChanged` để dùng ở trang quản trị (ngày 9).
- Link trong email lấy theo địa chỉ web đang chạy; khi đưa lên mạng có thể đặt `Site:Url` trong `Secrets.config`.

## Thanh toán trực tuyến bằng mã QR

- Điền `Bank:Code`, `Bank:Name`, `Bank:AccountNo`, `Bank:AccountName` trong `Web.config` (hoặc `Secrets.config`). Để trống thì trang đặt hàng khóa lựa chọn này.
- Khách chọn "Thanh toán trực tuyến" → `TransferPay.aspx?id=` hiện mã VietQR có sẵn số tiền và nội dung `DH<mã đơn>`. Ảnh QR lấy từ `img.vietqr.io` nên máy khách cần có mạng; không tải được thì vẫn chuyển khoản theo thông tin chữ.
- **Tự xác nhận bằng SePay:** điền `SePay:Token` trong `Secrets.config` rồi chạy lại web. Trang QR (5 giây/lần) và trang đơn của quản trị sẽ đọc giao dịch mới; đúng nội dung `DH<mã đơn>`, đúng số tiền, chuyển sau lúc đặt đơn thì đơn tự thành "Đã thanh toán". Sai số tiền hoặc thiếu nội dung thì cửa hàng xác nhận tay.
- Chưa có token SePay, chuyển khoản không tự báo về web: cửa hàng kiểm tra tài khoản rồi bấm **Đã nhận tiền chuyển khoản** ở `admin/OrderDetail.aspx`. Đơn thành "Đã thanh toán", ghi 1 dòng `Payments` (`CK-<mã đơn>`), khách nhận email và trang QR tự hiện "Bạn đã thanh toán thành công".
- Đơn chuyển khoản dùng chung `PaymentMethod = 1` với VNPay nên không phải sửa CSDL. Khi có khóa VNPay thật, trang QR hiện thêm nút "Trả bằng thẻ qua VNPay".
- Tiền VNPay về sau khi đơn đã hủy: đơn vẫn hủy, ghi nhận tiền và nhắc cửa hàng hoàn tiền.

## Thanh toán VNPay (ngày 7)

**Chưa có khóa sandbox** (mặc định): chọn "Thanh toán online qua VNPay" ở trang đặt hàng sẽ chuyển sang `VnPaySimulator.aspx`, một **cổng giả lập** có ghi rõ "GIẢ LẬP – KHÔNG PHẢI VNPAY", chỉ chạy trên máy. Trang này kiểm chữ ký của link, cho chọn *Thành công / Hủy (24) / Không đủ số dư (51)* rồi trả kết quả về `PaymentReturn.aspx`, ký bằng HMAC-SHA512 giống hệt VNPay (khóa thử tạo ngẫu nhiên mỗi lần chạy web).

**Có khóa sandbox:** điền `VnPay:TmnCode`, `VnPay:HashSecret` trong `Secrets.config` → web tự dùng trang của VNPay, trang giả lập trả 404. Thẻ thử của VNPay: ngân hàng NCB, số thẻ / tên / ngày phát hành / OTP lấy ở trang tài liệu sandbox của VNPay. Khai báo địa chỉ IPN ở trang quản lý merchant là `https://<tên-miền>/api/payments/vnpay/ipn` (VNPay không gọi được `localhost`, nên khi chạy trên máy đơn được cập nhật qua trang trả về).

Luật xử lý (`PaymentUseCases`, `Order`):
- Đặt đơn VNPay → trừ kho, đơn "Chờ xác nhận", thanh toán "Chờ thanh toán" → chuyển sang cổng thanh toán.
- Kết quả về (trang trả về **và** IPN dùng chung 1 hàm): kiểm chữ ký → kiểm số tiền → `TxnRef` đã có trong bảng `Payments` thì bỏ qua (VNPay gọi lại / khách bấm F5 không xử lý lần 2).
- Thành công → "Đã thanh toán", gửi email xác nhận. Hủy / lỗi → "Thanh toán thất bại", **hoàn kho**; trang đơn có nút **Thanh toán VNPay** để thử lại (trừ kho lại, hết hàng thì báo) hoặc **Hủy đơn** (không hoàn kho lần 2).
- Đơn đã thanh toán online: khách không tự hủy được (liên hệ cửa hàng để hoàn tiền).
- IPN trả đúng định dạng VNPay: `{"RspCode":"00","Message":"Confirm Success"}`; 97 sai chữ ký, 01 không có đơn, 04 sai số tiền, 02 đã xử lý.
- API: `POST api/payments/vnpay/{orderId}` → `{ url }` (cần đăng nhập).

## Trang quản trị: danh mục và sách (ngày 8)

Đăng nhập `admin / 123456` → vào thẳng `admin/Default.aspx` (giao diện riêng `Layout/Admin.master`, menu bên trái; màn hình hẹp thì menu thành thanh cuộn ngang). Mọi trang `/admin/*` kế thừa `AdminPage`.

- **Danh mục** (`admin/Categories.aspx`, R14 – bài mẫu Chương 7): chọn cấp học → danh sách lớp; thêm / sửa (tên, thứ tự, ẩn) / xóa từng dòng hoặc chọn nhiều rồi xóa (có hỏi lại). Danh mục **còn sách hoặc còn lớp** thì được giữ lại kèm lý do. Mã mới = Max + 1.
- **Sách** (`admin/Books.aspx`, R15): lọc theo lớp / cấp học, trạng thái (đang bán / đang ẩn / **sắp hết hàng < 10**), từ khóa (tên, `#mã`, tác giả, không cần dấu); ẩn / hiện / xóa từng dòng hoặc hàng loạt. Sách **đã có trong đơn hàng** không xóa được (giữ lịch sử đơn) → hãy ẩn.
- **Thêm / sửa sách** (`admin/BookEdit.aspx?id=`):
  - Ảnh bìa: `FileUpload`, chỉ nhận JPG / PNG / GIF ≤ 2 MB. Máy chủ kiểm cả **nội dung** file (file đổi đuôi bị từ chối) và đặt tên mới `bia_<thời gian>_<ngẫu nhiên>.jpg` trong `uploads/iconpages` (`DataAccess/Services/FileImageStorage.cs`).
  - Mô tả: trình soạn thảo nhỏ tự viết (đậm, nghiêng, tiêu đề, danh sách, liên kết). HTML được lọc ở máy chủ bằng `App_Code/Helpers/HtmlSanitizer.cs`: chỉ giữ thẻ trình bày, bỏ `<script>`, `onclick`, `javascript:`… nên an toàn khi hiện ở trang khách.
  - Muốn dùng CKEditor / CuteEditor đúng giáo trình: chép thư viện vào `BookStoreWeb/` rồi thay khối `.rte` trong `BookEdit.aspx`; phần lọc HTML ở máy chủ giữ nguyên.

## Quản trị đơn hàng, tài khoản và đánh giá (ngày 9)

- **Đơn hàng** (`admin/Orders.aspx`, R16): tab lọc 6 trạng thái kèm số lượng, tìm theo mã đơn / SĐT / tên / tài khoản. Trang xử lý `admin/OrderDetail.aspx?id=` chỉ có **1 nút bước kế tiếp** + **Hủy đơn**:
  `Chờ xác nhận → Đã xác nhận → Đang đóng gói → Đang giao hàng → Giao thành công`; hủy được khi chưa giao xong (trả sách lại kho).
  - Mỗi lần đổi trạng thái gửi email cho khách (R10). Đơn COD giao thành công tự thành "Đã thanh toán".
  - Đơn VNPay chưa thanh toán thì nút bước kế tiếp bị khóa. Hủy đơn VNPay đã thanh toán → nhắc hoàn tiền cho khách.
- **Tài khoản** (`admin/Accounts.aspx`, R17): khóa / mở khóa, cấp / bỏ quyền quản trị (có hỏi lại). Không có nút cho chính mình, và Use Case cũng chặn tự khóa / tự bỏ quyền. Tài khoản bị khóa bị đăng xuất ở lần tải trang kế tiếp.
- **Đánh giá** (R12): ở trang đơn của khách, đơn **Giao thành công** có form 1–5 sao + nhận xét; mỗi đơn 1 lần (`Reviews.ID_OD` UNIQUE). Trang sách hiện **điểm trung bình** (từ các đơn có cuốn đó) và 4 nhận xét mới nhất, tên người đánh giá được che bớt (`kh***ch`).

## Rà soát ngày 10: API, bảo mật, sao lưu

### REST API (Web API 2, JSON camelCase, tiền tố `/api`)

| Nhóm | Endpoint | Quyền |
|---|---|---|
| Sách | `GET books?sort=&page=` · `GET books/{id}` · `GET books/search?q=&grade=&min=&max=` · `GET books/{id}/reviews` · `GET books/new` · `GET books/popular` · `GET categories` | Công khai |
| Giỏ | `GET cart` · `POST cart/items` · `PUT cart/items/{id}` · `DELETE cart/items/{id}` | Công khai (quản trị → 403) |
| Đơn | `POST orders` · `GET orders/mine` · `GET orders/{id}` · `POST orders/{id}/cancel` · `POST orders/{id}/review` | `[RequireCustomer]` |
| Thanh toán | `POST payments/vnpay/{orderId}` · `GET payments/vnpay/ipn` | Khách / VNPay |
| Quản trị | `POST admin/orders/{id}/next` · `POST admin/orders/{id}/cancel` | `[RequireAdmin]` |

Mã lỗi: dữ liệu sai / vi phạm luật → **400**, chưa đăng nhập → **401**, không đủ quyền → **403**, không có (hoặc không phải của bạn) → **404**. Request ghi phải có header `X-Requested-With: XMLHttpRequest` (thiếu → 403, chống CSRF). Bộ lọc quyền kiểm lại tài khoản trong CSDL mỗi lần gọi (bị khóa → 401 ngay).
Chat, chatbot và `admin/dashboard` thuộc P1 (ngày 11–12).

### Kiểm tra tự động

Khi web đang chạy (localhost:8086) và CSDL có dữ liệu mẫu:

```
python Tests/api_test.py
```

33 phép thử: mã lỗi từng API theo 3 vai (khách vãng lai / khách / quản trị), đặt – hủy đơn qua API, đổi mã phiên khi đăng nhập, chặn đoán mật khẩu. Script tạo 1 đơn thử rồi hủy (kho được hoàn); có thể xóa đơn đó sau.

### Bảo mật đăng nhập

- **Chặn đoán mật khẩu** (`App_Code/Security/LoginThrottle.cs`): sai 5 lần / 10 phút cho cùng (IP + tên đăng nhập) → tạm khóa 5 phút; một IP sai 30 lần → khóa cả IP.
- **Đổi mã phiên khi đăng nhập / đăng ký** (chống *session fixation*): phiên cũ bị hủy, người dùng được chuyển sang phiên mới qua mã dùng 1 lần, sống 1 phút (`SessionCurrentUser.SignInWithNewSession`). Mã phiên cũ không dùng được nữa.
- Tìm kiếm (R4) có thêm lọc **lớp** và **khoảng giá** (`Search.aspx?q=&lop=&tu=&den=`).

### Sao lưu / phục hồi CSDL

`Database/BOOKSTORE.bak` (dữ liệu mẫu, đã kiểm `RESTORE VERIFYONLY`). Phục hồi trên máy khác:

```sql
RESTORE DATABASE BOOKSTORE FROM DISK = N'D:\...\BOOKSTORE.bak'
WITH REPLACE,
     MOVE 'BOOKSTORE'     TO N'C:\Program Files\Microsoft SQL Server\...\DATA\BOOKSTORE.mdf',
     MOVE 'BOOKSTORE_log' TO N'C:\Program Files\Microsoft SQL Server\...\DATA\BOOKSTORE_log.ldf';
```

Hoặc chạy lại script: `sqlcmd -S . -E -f 65001 -i Database\BOOKSTORE.sql`.

### Quy tắc phụ thuộc (đã kiểm)

Domain không tham chiếu project nào; Application → Domain; DataAccess → Application + Domain; trong BookStoreWeb chỉ `App_Code/CompositionRoot.cs` dùng `DataAccess`. Domain / Application không `using System.Web` hay `System.Data`.

## Thống kê doanh thu (ngày 11, R19)

`admin/Dashboard.aspx` (menu **Thống kê**). Trang lấy số liệu JSON từ `GET api/admin/dashboard?from=yyyy-MM-dd&to=yyyy-MM-dd` (chỉ quản trị viên; bỏ trống = 30 ngày gần nhất; tối đa 366 ngày) rồi vẽ bằng **Chart.js 4.4.1 nạp từ CDN jsDelivr** – không có file thư viện trong dự án.

- **Thẻ KPI:** doanh thu trong khoảng, hôm nay, tháng này; số đơn đặt trong khoảng; giá trị trung bình đơn; đơn chờ xác nhận (bấm để xử lý); khách hàng mới.
- **Biểu đồ:** doanh thu theo ngày (ngày không có đơn vẫn hiện cột 0), 12 tháng gần nhất, doanh thu theo cấp học (thanh ngang); rê chuột để xem số tiền và số đơn. Mỗi biểu đồ có **"Xem bảng số liệu"**.
- **Top 10 sách** bán chạy theo số cuốn trong khoảng.
- **Quy ước:** doanh thu **chỉ tính đơn Giao thành công**, theo **ngày đặt đơn** (bảng Orders không lưu ngày giao).
- Máy không có mạng (không nạp được Chart.js): trang báo và tự mở các bảng số liệu, số liệu vẫn đầy đủ.
- Cách vẽ theo hướng dẫn trực quan hóa dữ liệu: mỗi biểu đồ 1 trục, 1 màu (màu chính `--c-primary`), cột mảnh bo góc 4px, lưới nhạt, không chú thích thừa khi chỉ có 1 dãy số.
- Kiểm tra: số liệu đã đối chiếu với truy vấn SQL trực tiếp (30 ngày: 720.000đ / 12 đơn giao / 29 đơn đặt / 4 đơn chờ); `Tests/api_test.py` có thêm 3 phép thử cho API này (36/36 đúng).

## Chat với nhân viên, chatbot Cú Bông, đếm truy cập (ngày 12)

**Chatbot Cú Bông (R21)** – bấm vào chú cú ở góc phải bất kỳ trang khách nào → khung chat, tab **Cú Bông**. Trả lời theo từ khóa (không gọi AI, không cần khóa API, không tốn phí), code ở `Features/Chat/ChatBotUseCases.cs`:
- “sách lớp 6 bao nhiêu tiền” → số cuốn + giá trọn bộ + link bộ sách; “sách tiếng anh lớp 12” → tìm môn trong lớp đó trước.
- giao hàng / thanh toán / đổi trả / địa chỉ / đơn hàng → câu trả lời có sẵn.
- còn lại → tìm sách theo các từ trong câu (không dấu cũng được) và trả 3 link; không hiểu → gợi ý nút **Gặp nhân viên**.
- API công khai: `POST api/chatbot/ask { question }`.

**Chat với nhân viên (R20)** – tab **Nhân viên** trong cùng khung (cần đăng nhập; chưa đăng nhập thì hiện nút Đăng nhập).
- Khách: tin mới được hỏi lại mỗi **3 giây** khi đang mở tab; khung đóng thì 20 giây hỏi 1 lần, có tin mới hiện **chấm đỏ** trên chú cú. Tối đa 10 tin / phút / khách.
- Quản trị: menu **Chat với khách** (`admin/Chat.aspx`) – danh sách cuộc trò chuyện + số tin chưa đọc (làm mới 5 giây), khung trả lời (3 giây). Mở cuộc trò chuyện là đánh dấu đã đọc.
- API: `GET/POST api/chat/messages`, `GET api/chat/unread` (khách) · `GET api/admin/chat/threads`, `GET/POST api/admin/chat/{username}` (quản trị). Nội dung tin luôn hiển thị dạng chữ (không chạy HTML).

**Đếm truy cập (R22)** – đã có từ ngày 1: `Global.asax` tăng `Application["SoLuotTruyCap"]` / `["SoNguoiOnline"]` ở `Session_Start` / `Session_End`, hiện ở chân trang. Bộ đếm nằm trong bộ nhớ nên về 0 khi khởi động lại web.

`Tests/api_test.py` có thêm 8 phép thử chat / chatbot → **44/44 đúng**.

## Báo cáo đồ án (ngày 13–14)

Thư mục `BaoCao/`:

| File | Nội dung |
|---|---|
| `BAO_CAO.md` | **Bản gốc để sửa** – 7 mục theo spec + 2 phụ lục. Chỗ «…» là phần bạn tự điền (tên, MSSV, mục 2 khảo sát 5 website, mục 6 so sánh) |
| `BAO_CAO.pdf` / `.html` | Bản xuất (A4). Sửa `.md` xong chạy `python BaoCao/xuat_bao_cao.py` để xuất lại |
| `so_do/*.png, *.svg` | 5 sơ đồ: kiến trúc, ERD, tuần tự đặt hàng, tuần tự VNPay, use case – vẽ bằng `python BaoCao/so_do/ve_so_do.py` |
| `anh/*.png` | 29 ảnh chụp giao diện (khách, quản trị, điện thoại, email) – chụp lại bằng `powershell -ExecutionPolicy Bypass -File Tests\chup_anh.ps1` (tạo 1 đơn VNPay thử, nhớ xóa sau) |

Kiểm thử trọn luồng mua hàng (G3): `python Tests/e2e_flow.py` → 17/17 bước (tạo 2 đơn thử, in mã đơn để xóa sau).
