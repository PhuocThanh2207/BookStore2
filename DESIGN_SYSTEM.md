# Design system: Nhà Sách Giáo Khoa (BookStore2)

Xem trực tiếp: mở `BookStoreWeb/styleguide.html` bằng trình duyệt.

| File | Vai trò |
|---|---|
| `BookStoreWeb/Layout/tokens.css` | **Nguồn duy nhất** cho màu, chữ, khoảng cách, bo góc, bóng, chuyển động |
| `BookStoreWeb/Layout/Style.css` | Thành phần dùng chung (tự `@import` tokens.css) |
| `BookStoreWeb/Layout/img/cu-bong.svg` | Linh vật Cú Bông (SVG nổi khối, tự chớp mắt, lật trang) |
| `BookStoreWeb/uploads/iconpages/` | Ảnh bìa SGK thật (giữ từ bản cũ) |

## Quy tắc
1. Không viết mã hex trong trang `.aspx` hay CSS khác: luôn dùng `var(--c-...)`.
2. Trong component dùng **màu ngữ nghĩa** (`--c-primary`, `--c-cta`, `--c-danger`…), không dùng thẳng thang màu (`--c-leaf-600`).
3. Tên lớp kiểu BEM: `.khoi`, `.khoi--bien-the`, `.khoi__phan`, trạng thái `.is-loading`, `.is-disabled`.
4. Mỗi vùng màn hình tối đa **1 nút CTA cam**. Hành động chính khác dùng `btn--primary` (xanh).
5. Mọi chuyển động phải tắt được khi người dùng bật `prefers-reduced-motion`.
6. Không dùng emoji làm biểu tượng, không nhãn chữ IN HOA trên tiêu đề, không tô màu riêng một chữ trong tiêu đề, không thêm "→" vào chữ trên nút. Thẻ không nhấc lên khi rê chuột (chỉ đổi màu viền).
7. `tokens.css` được nạp riêng bằng `Format.Asset` trước `Style.css` (không `@import`) để trình duyệt luôn lấy bản mới.

## Bảng màu
| Vai trò | Token | Hex | Dùng cho |
|---|---|---|---|
| Chính | `--c-primary` | #14794F | Logo, nút chính, liên kết, tiến trình |
| Mua | `--c-cta` | #C2410C | Thêm giỏ, thanh toán, giá tiền |
| Nhấn | `--c-accent` | #FFC23D | Nhãn "Mới", sao đánh giá, viền bong bóng Cú Bông |
| Nền | `--c-paper` | #FFFFFF | Nền trang (trắng) |
| Vở ô ly | `--c-grid-line` / `--c-grid-margin` | #D5DDF0 / #E8838A | Chỉ ở hero trang chủ: dòng kẻ ô ly và đường lề đỏ |
| Chữ | `--c-ink` / `--c-mute` | #1E2A24 / #5E6B64 | Chữ chính / chữ phụ |
| Lỗi | `--c-danger` | #B4232A | Lỗi form, hủy đơn |

Cấp học: Tiểu học = coral, THCS = leaf, THPT = grape (`.chip--th`, `.chip--thcs`, `.chip--thpt`).
Trạng thái đơn 0–5: `.status--0` … `.status--5` (vàng, xanh trời, tím, cam, xanh lá, xám).

Tất cả cặp chữ / nền đã đo tỷ lệ tương phản ≥ 4.5:1 (WCAG AA), con số ghi trong `tokens.css`.

## Chữ
**Be Vietnam Pro** (Google Fonts, đủ dấu tiếng Việt), dự phòng Segoe UI. Thang cỡ 12 / 14 / 16 / 18 / 20 / 24 / 30 / 38 / 48. Thân bài 16px, dòng 1.6.

## Thành phần
| Thành phần | Lớp | Biến thể / trạng thái |
|---|---|---|
| Nút | `.btn` | `--cta`, `--primary`, `--secondary`, `--ghost`, `--danger`; `--sm`, `--lg`, `--block`; `:disabled`, `.is-loading` |
| Ô nhập | `.field`, `.input`, `.select`, `.textarea`, `.check` | `.field--error` + `.field__error`; `.field__hint` |
| Chip | `.chip` | `--th`, `--thcs`, `--thpt`, `--new` |
| Trạng thái đơn | `.status--0..5` | |
| Tiến trình đơn | `ol.steps > li` | `.done`, `.current` |
| Thông báo | `.alert--success/warning/danger/info`, `.toast` (`.show`, `.err`) | |
| Thẻ sách | `.book-card` + `.book3d` (`--sm`, `--lg`) | Bìa nghiêng 3D, rê chuột thì xoay thẳng |
| Giá, sao | `.price`, `.stars` (`style="--v:4.5"`) | |
| Bảng, phân trang | `.table` (GridView `CssClass`), `.pager` (PagerStyle) | |
| Thanh trên | `.topbar`, `.logo`, `.search`, `.nav` | |
| Cú Bông | `.mascot`, `.mascot__btn`, `.mascot__bubble`, `.empty` | |

## Dùng với Web Forms
```aspx
<asp:Button runat="server" CssClass="btn btn--cta" Text="Thêm vào giỏ" />
<asp:TextBox runat="server" CssClass="input" ID="txtPhone" />
<asp:RequiredFieldValidator runat="server" CssClass="validator" ControlToValidate="txtPhone" ErrorMessage="Nhập số điện thoại" />
<asp:GridView runat="server" CssClass="table" PagerStyle-CssClass="pager" GridLines="None" />
```
