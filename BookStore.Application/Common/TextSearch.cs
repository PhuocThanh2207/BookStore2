using System;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BookStore.Application.Common
{
    /// <summary>
    /// So khop tu khoa tieng Viet khong phan biet dau va hoa / thuong:
    /// "toan lop 6" khop "Toán 6 – Tập một" (thuoc "Lớp 6").
    /// </summary>
    public static class TextSearch
    {
        public const int MaxKeywordLength = 100;

        /// <summary>Bo dau, chuyen thuong, gom khoang trang: "Tiếng  Việt" -> "tieng viet".</summary>
        public static string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            var decomposed = text.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(decomposed.Length);
            foreach (char c in decomposed)
            {
                var cat = CharUnicodeInfo.GetUnicodeCategory(c);
                if (cat == UnicodeCategory.NonSpacingMark) continue;
                sb.Append(char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : ' ');
            }
            return string.Join(" ", sb.ToString().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }

        /// <summary>Moi tu trong tu khoa deu xuat hien trong van ban (thu tu bat ky).</summary>
        public static bool Matches(string text, string keyword)
        {
            var words = Normalize(keyword).Split(' ').Where(w => w.Length > 0).ToList();
            if (words.Count == 0) return false;
            var hay = " " + Normalize(text) + " ";
            // so: phai la ca tu ("6" khong khop "16"); chu: khop dau tu ("toa" khop "toan")
            return words.All(w => w.All(char.IsDigit) ? hay.Contains(" " + w + " ") : hay.Contains(" " + w));
        }

        /// <summary>Cat khoang trang va gioi han do dai tu khoa nguoi dung nhap.</summary>
        public static string Clean(string keyword)
        {
            var k = (keyword ?? "").Trim();
            return k.Length > MaxKeywordLength ? k.Substring(0, MaxKeywordLength) : k;
        }
    }
}
