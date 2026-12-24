using System;
using System.Configuration;
using System.Globalization;

/// <summary>
/// Thong tin chuyen khoan cua cua hang (appSettings Bank:* trong Web.config hoac Secrets.config) va anh ma VietQR.
/// Khach quet ma bang app ngan hang: so tai khoan, so tien, noi dung duoc dien san.
/// LUU Y: App_Code bien dich bang C# 5.
/// </summary>
public static class BankTransfer
{
    private static string Cfg(string key) { return (ConfigurationManager.AppSettings["Bank:" + key] ?? "").Trim(); }

    /// <summary>Ma ngan hang theo VietQR (vd. VCB, MB, TCB) hoac ma BIN 6 so.</summary>
    public static string Code { get { return Cfg("Code"); } }
    public static string BankName { get { string n = Cfg("Name"); return n.Length > 0 ? n : Code; } }
    public static string AccountNo { get { return Cfg("AccountNo"); } }
    public static string AccountName { get { return Cfg("AccountName"); } }

    public static bool IsConfigured { get { return Code.Length > 0 && AccountNo.Length > 0 && AccountName.Length > 0; } }

    /// <summary>Noi dung chuyen khoan: duy nhat cho moi don de cua hang doi chieu, vd. "DH000123".</summary>
    public static string Memo(long orderId) { return "DH" + orderId.ToString("000000"); }

    /// <summary>Anh ma QR cua dich vu img.vietqr.io (theo chuan VietQR cua Napas).</summary>
    public static string QrUrl(long orderId, decimal amount)
    {
        return "https://img.vietqr.io/image/" + Uri.EscapeDataString(Code) + "-" + Uri.EscapeDataString(AccountNo) + "-qr_only.png"
             + "?amount=" + amount.ToString("0", CultureInfo.InvariantCulture)
             + "&addInfo=" + Uri.EscapeDataString(Memo(orderId))
             + "&accountName=" + Uri.EscapeDataString(AccountName);
    }
}
