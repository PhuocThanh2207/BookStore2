using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using BookStore.Application.Abstractions.Services;

namespace DataAccess.Services
{
    /// <summary>
    /// VNPay phien ban 2.1.0 (theo tai lieu tich hop cua VNPay):
    ///  - Tao link: sap xep tham so vnp_* theo ten (Ordinal), UrlEncode, ky HMAC-SHA512 bang HashSecret.
    ///  - Nhan ket qua: bo vnp_SecureHash / vnp_SecureHashType, ky lai va so sanh; sai -> tu choi.
    /// So tien gui VNPay = VND x 100. Gio theo mui gio Viet Nam (GMT+7).
    /// </summary>
    public class VnPayGateway : IPaymentGateway
    {
        private readonly string _tmnCode, _hashSecret, _payUrl;

        public VnPayGateway(string tmnCode, string hashSecret, string payUrl)
        {
            _tmnCode = tmnCode; _hashSecret = hashSecret; _payUrl = payUrl;
        }

        public string CreatePaymentUrl(PaymentRequest r)
        {
            var now = ToVietnamTime(r.CreatedAt);
            var data = new SortedDictionary<string, string>(StringComparer.Ordinal)
            {
                { "vnp_Version", "2.1.0" },
                { "vnp_Command", "pay" },
                { "vnp_TmnCode", _tmnCode },
                { "vnp_Amount", ((long)(r.Amount * 100)).ToString(CultureInfo.InvariantCulture) },
                { "vnp_CreateDate", now.ToString("yyyyMMddHHmmss") },
                { "vnp_ExpireDate", now.AddMinutes(15).ToString("yyyyMMddHHmmss") },
                { "vnp_CurrCode", "VND" },
                { "vnp_IpAddr", string.IsNullOrEmpty(r.ClientIp) ? "127.0.0.1" : r.ClientIp },
                { "vnp_Locale", "vn" },
                { "vnp_OrderInfo", r.OrderInfo },
                { "vnp_OrderType", "other" },
                { "vnp_ReturnUrl", r.ReturnUrl },
                { "vnp_TxnRef", r.TxnRef }
            };
            string query = BuildQuery(data);
            return _payUrl + "?" + query + "&vnp_SecureHash=" + Sign(query);
        }

        public PaymentCallback ParseCallback(IDictionary<string, string> query)
        {
            var vnp = query.Where(kv => kv.Key != null && kv.Key.StartsWith("vnp_", StringComparison.Ordinal))
                           .ToDictionary(kv => kv.Key, kv => kv.Value ?? "");
            string theirHash;
            vnp.TryGetValue("vnp_SecureHash", out theirHash);
            var signed = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var kv in vnp)
                if (kv.Key != "vnp_SecureHash" && kv.Key != "vnp_SecureHashType") signed[kv.Key] = kv.Value;

            string ourHash = Sign(BuildQuery(signed));
            Func<string, string> get = k => { string v; return vnp.TryGetValue(k, out v) ? v : null; };
            long amount100;
            long.TryParse(get("vnp_Amount"), out amount100);
            DateTime payDate;
            bool hasDate = DateTime.TryParseExact(get("vnp_PayDate") ?? "", "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out payDate);

            return new PaymentCallback
            {
                SignatureValid = !string.IsNullOrEmpty(theirHash) && FixedTimeEquals(ourHash, theirHash.ToLowerInvariant())
                                 && get("vnp_TmnCode") == _tmnCode,
                TxnRef = get("vnp_TxnRef"),
                Amount = amount100 / 100m,
                ResponseCode = get("vnp_ResponseCode"),
                TransactionStatus = get("vnp_TransactionStatus"),
                BankCode = get("vnp_BankCode"),
                TransactionNo = get("vnp_TransactionNo"),
                PayDate = hasDate ? payDate : (DateTime?)null,
                RawData = string.Join("&", signed.Select(kv => kv.Key + "=" + kv.Value))
            };
        }

        /// <summary>
        /// Chi dung cho trang gia lap VNPay khi chay thu tren may (chua co khoa sandbox that):
        /// ky bo tham so ket qua giong het cach VNPay ky.
        /// </summary>
        public string SignCallbackForSimulator(IDictionary<string, string> result)
        {
            var data = new SortedDictionary<string, string>(StringComparer.Ordinal);
            foreach (var kv in result) data[kv.Key] = kv.Value;
            data["vnp_TmnCode"] = _tmnCode;
            string query = BuildQuery(data);
            return query + "&vnp_SecureHash=" + Sign(query);
        }

        // ---------- ho tro ----------

        private static string BuildQuery(IEnumerable<KeyValuePair<string, string>> data) =>
            string.Join("&", data.Where(kv => !string.IsNullOrEmpty(kv.Value))
                                 .Select(kv => WebUtility.UrlEncode(kv.Key) + "=" + WebUtility.UrlEncode(kv.Value)));

        private string Sign(string data)
        {
            using (var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(_hashSecret)))
            {
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                var sb = new StringBuilder(hash.Length * 2);
                foreach (var b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        /// <summary>So sanh khong lo thoi gian (chong do chu ky tung ky tu).</summary>
        private static bool FixedTimeEquals(string a, string b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }

        private static DateTime ToVietnamTime(DateTime local)
        {
            try
            {
                var vn = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
                return TimeZoneInfo.ConvertTime(local, TimeZoneInfo.Local, vn);
            }
            catch (TimeZoneNotFoundException)
            {
                return DateTime.UtcNow.AddHours(7);
            }
        }
    }
}
