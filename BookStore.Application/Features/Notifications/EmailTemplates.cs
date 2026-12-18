using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Text;

namespace BookStore.Application.Features.Notifications
{
    /// <summary>
    /// Mau email HTML (inline style vi trinh doc mail bo the style).
    /// Moi du lieu tu nguoi dung deu qua WebUtility.HtmlEncode.
    /// </summary>
    public static class EmailTemplates
    {
        private static readonly CultureInfo Vi = new CultureInfo("vi-VN");

        public static string E(string s) => WebUtility.HtmlEncode(s ?? "");
        public static string Money(decimal v) => v.ToString("#,0", Vi) + "đ";

        /// <summary>Khung chung: dau thu xanh la, than trang, chan thu.</summary>
        public static string Layout(string title, string bodyHtml)
        {
            return "<!DOCTYPE html><html lang=\"vi\"><body style=\"margin:0;background:#FFFBF2;font-family:Arial,Helvetica,sans-serif;color:#1E2A24\">"
                 + "<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\"><tr><td align=\"center\" style=\"padding:24px 12px\">"
                 + "<table role=\"presentation\" width=\"100%\" cellpadding=\"0\" cellspacing=\"0\" style=\"max-width:560px;background:#fff;border:1px solid #E8E1D0;border-radius:14px;overflow:hidden\">"
                 + "<tr><td style=\"background:#14794F;color:#fff;padding:18px 24px;font-size:18px;font-weight:bold\">Nhà Sách SGK</td></tr>"
                 + "<tr><td style=\"padding:24px\"><h1 style=\"margin:0 0 14px;font-size:20px\">" + E(title) + "</h1>" + bodyHtml + "</td></tr>"
                 + "<tr><td style=\"padding:14px 24px;background:#F6F1E4;color:#5E6B64;font-size:12px\">Nhà Sách SGK, Cao Lãnh, Đồng Tháp. Điện thoại 0900 000 001<br/>"
                 + "Email này được gửi tự động, bạn không cần trả lời.</td></tr></table></td></tr></table></body></html>";
        }

        public static string Button(string href, string text) =>
            "<p style=\"margin:20px 0\"><a href=\"" + E(href) + "\" style=\"display:inline-block;background:#C2410C;color:#fff;text-decoration:none;"
            + "padding:12px 22px;border-radius:999px;font-weight:bold\">" + E(text) + "</a></p>";

        public static string OtpEmail(string fullName, string code, int minutes, string resetUrl)
        {
            var body = "<p>Chào " + E(fullName) + ",</p>"
                     + "<p>Bạn (hoặc ai đó) vừa yêu cầu đặt lại mật khẩu. Mã xác nhận của bạn là:</p>"
                     + "<p style=\"font-size:32px;font-weight:bold;letter-spacing:8px;margin:16px 0;color:#14794F\">" + E(code) + "</p>"
                     + "<p>Mã có hiệu lực trong <b>" + minutes + " phút</b> và chỉ dùng được 1 lần.</p>"
                     + Button(resetUrl, "Nhập mã và đặt mật khẩu mới")
                     + "<p style=\"color:#5E6B64;font-size:13px\">Nếu bạn không yêu cầu, hãy bỏ qua email này — mật khẩu của bạn vẫn giữ nguyên.</p>";
            return Layout("Mã đặt lại mật khẩu", body);
        }

        /// <summary>Bang sach trong don (dung cho email dat hang / doi trang thai).</summary>
        public static string OrderTable(IEnumerable<Tuple<string, int, decimal>> lines, decimal total)
        {
            var sb = new StringBuilder("<table role=\"presentation\" width=\"100%\" cellpadding=\"8\" cellspacing=\"0\" style=\"border-collapse:collapse;font-size:14px\">");
            sb.Append("<tr style=\"background:#F6F1E4\"><th align=\"left\">Sách</th><th align=\"right\">SL</th><th align=\"right\">Thành tiền</th></tr>");
            foreach (var l in lines)
                sb.Append("<tr style=\"border-bottom:1px solid #E8E1D0\"><td>").Append(E(l.Item1)).Append("</td><td align=\"right\">")
                  .Append(l.Item2).Append("</td><td align=\"right\">").Append(Money(l.Item3)).Append("</td></tr>");
            sb.Append("<tr><td colspan=\"2\" align=\"right\"><b>Tổng cộng</b></td><td align=\"right\" style=\"color:#C2410C;font-size:16px\"><b>")
              .Append(Money(total)).Append("</b></td></tr></table>");
            return sb.ToString();
        }
    }
}
