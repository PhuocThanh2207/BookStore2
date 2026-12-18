using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

/// <summary>
/// Loc HTML tu trinh soan thao o trang quan tri truoc khi luu (R15).
/// Chi giu cac the trinh bay don gian; the <a> chi giu href http(s) hoac duong dan trong web.
/// Bo han script / style / comment, bo moi thuoc tinh khac (onclick, style...). Chu duoc ma hoa lai.
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
public static class HtmlSanitizer
{
    private static readonly HashSet<string> Allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "p", "br", "b", "strong", "i", "em", "u", "ul", "ol", "li", "h3", "h4", "blockquote", "div", "span", "a"
    };
    private static readonly HashSet<string> Void = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "br" };

    private static readonly Regex Dangerous = new Regex(@"<(script|style|iframe|object|embed|template)\b[\s\S]*?(</\1\s*>|$)|<!--[\s\S]*?-->",
                                                         RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex Tag = new Regex(@"<(/?)([a-zA-Z][a-zA-Z0-9]*)\b([^>]*)>|<", RegexOptions.Compiled);
    private static readonly Regex Href = new Regex(@"\bhref\s*=\s*(?:""([^""]*)""|'([^']*)'|([^\s>]+))", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public const int MaxLength = 20000;

    public static string Clean(string html)
    {
        if (string.IsNullOrWhiteSpace(html)) return null;
        html = Dangerous.Replace(html, "");

        var sb = new StringBuilder();
        int last = 0;
        foreach (Match m in Tag.Matches(html))
        {
            AppendText(sb, html.Substring(last, m.Index - last));
            last = m.Index + m.Length;
            if (!m.Groups[2].Success) { sb.Append("&lt;"); continue; }     // dau "<" le

            string name = m.Groups[2].Value.ToLowerInvariant();
            if (!Allowed.Contains(name)) continue;                           // bo the la, giu chu ben trong
            bool closing = m.Groups[1].Value == "/";
            if (closing) { if (!Void.Contains(name)) sb.Append("</").Append(name).Append('>'); continue; }

            sb.Append('<').Append(name);
            if (name == "a")
            {
                string href = SafeHref(m.Groups[3].Value);
                if (href != null)
                    sb.Append(" href=\"").Append(HttpUtility.HtmlAttributeEncode(href)).Append("\" rel=\"noopener nofollow\" target=\"_blank\"");
            }
            sb.Append(Void.Contains(name) ? " />" : ">");
        }
        AppendText(sb, html.Substring(last));

        string result = sb.ToString().Trim();
        if (result.Length > MaxLength) result = result.Substring(0, MaxLength);
        return result.Length == 0 ? null : result;
    }

    /// <summary>Chu thuong: giai ma roi ma hoa lai de chuan hoa (&amp;lt; giu nguyen la chu "&lt;").</summary>
    private static void AppendText(StringBuilder sb, string text)
    {
        if (text.Length > 0) sb.Append(HttpUtility.HtmlEncode(HttpUtility.HtmlDecode(text)));
    }

    private static string SafeHref(string attrs)
    {
        var m = Href.Match(attrs);
        if (!m.Success) return null;
        string v = HttpUtility.HtmlDecode(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Success ? m.Groups[2].Value : m.Groups[3].Value).Trim();
        if (v.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || v.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) return v;
        if (v.StartsWith("/") && !v.StartsWith("//")) return v;
        return null;   // javascript:, data:, //host ... deu bo
    }
}
