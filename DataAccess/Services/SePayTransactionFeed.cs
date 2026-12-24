using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using BookStore.Application.Abstractions.Services;

namespace DataAccess.Services
{
    /// <summary>
    /// ADAPTER cua IBankTransactionFeed: hoi API v2 cua SePay (GET https://userapi.sepay.vn/v2/transactions).
    /// Web tu di hoi nen chay duoc ca tren localhost, khong can webhook.
    /// </summary>
    public class SePayTransactionFeed : IBankTransactionFeed
    {
        public const string DefaultUrl = "https://userapi.sepay.vn/v2/transactions";
        private readonly string _url, _token, _accountNo;

        public SePayTransactionFeed(string url, string token, string accountNo)
        {
            _url = string.IsNullOrWhiteSpace(url) ? DefaultUrl : url.Trim();
            _token = token.Trim();
            _accountNo = (accountNo ?? "").Trim();
        }

        public IReadOnlyList<BankTransaction> RecentIncoming()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var req = (HttpWebRequest)WebRequest.Create(_url + "?transfer_type=in&per_page=100");
            req.Headers[HttpRequestHeader.Authorization] = "Bearer " + _token;
            req.Accept = "application/json";
            req.Timeout = req.ReadWriteTimeout = 8000;
            using (var res = req.GetResponse())
            using (var body = res.GetResponseStream())
            {
                var page = (Page)new DataContractJsonSerializer(typeof(Page)).ReadObject(body);
                if (page == null || page.Status != "success" || page.Data == null)
                    throw new InvalidOperationException("SePay trả về dữ liệu không đúng định dạng.");
                return page.Data
                    .Where(t => t.AmountIn > 0 && (_accountNo.Length == 0 || t.AccountNumber == _accountNo))
                    .Select(t => new BankTransaction
                    {
                        Id = t.Id, Amount = t.AmountIn, Content = t.Content, BankCode = t.Bank, Time = ParseTime(t.Date)
                    }).ToList();
            }
        }

        /// <summary>SePay ghi gio Viet Nam "yyyy-MM-dd HH:mm:ss". Khong doc duoc -> MinValue (se khong khop don nao).</summary>
        private static DateTime ParseTime(string s)
        {
            DateTime t;
            return DateTime.TryParseExact(s, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out t)
                ? t : DateTime.MinValue;
        }

        [DataContract]
        private class Page
        {
            [DataMember(Name = "status")] public string Status { get; set; }
            [DataMember(Name = "data")] public List<Item> Data { get; set; }
        }

        [DataContract]
        private class Item
        {
            [DataMember(Name = "id")] public string Id { get; set; }
            [DataMember(Name = "transaction_date")] public string Date { get; set; }
            [DataMember(Name = "account_number")] public string AccountNumber { get; set; }
            [DataMember(Name = "amount_in")] public decimal AmountIn { get; set; }
            [DataMember(Name = "transaction_content")] public string Content { get; set; }
            [DataMember(Name = "bank_brand_name")] public string Bank { get; set; }
        }
    }
}
