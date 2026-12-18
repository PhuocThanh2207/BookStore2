using System.Collections.Generic;
using System.Web;

/// <summary>Ho tro trang / API thanh toan. LUU Y: App_Code bien dich bang C# 5.</summary>
public static class PaymentHelper
{
    /// <summary>Query string -> Dictionary (VNPay gui ket qua qua query string).</summary>
    public static IDictionary<string, string> QueryOf(HttpRequest request)
    {
        var d = new Dictionary<string, string>();
        foreach (string key in request.QueryString.AllKeys)
            if (key != null) d[key] = request.QueryString[key];
        return d;
    }

    /// <summary>IP cua khach; may thu ra "::1" thi doi sang IPv4 cho VNPay.</summary>
    public static string ClientIp(HttpRequest request)
    {
        string ip = request.UserHostAddress;
        return string.IsNullOrEmpty(ip) || ip == "::1" ? "127.0.0.1" : ip;
    }
}
