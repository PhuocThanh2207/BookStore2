using System;

namespace BookStore.Domain.Entities
{
    /// <summary>
    /// 1 lan VNPay tra ket qua (bang Payments). TxnRef duy nhat: VNPay goi lai nhieu lan
    /// (trang tra ve + IPN) thi chi lan dau duoc xu ly.
    /// </summary>
    public class Payment
    {
        public Payment(long id, long orderId, decimal amount, string txnRef, string bankCode,
                       string responseCode, DateTime? payDate, string rawData, DateTime createdAt)
        {
            Id = id; OrderId = orderId; Amount = amount; TxnRef = txnRef; BankCode = bankCode;
            ResponseCode = responseCode; PayDate = payDate; RawData = rawData; CreatedAt = createdAt;
        }

        public long Id { get; }
        public long OrderId { get; }
        public decimal Amount { get; }
        public string TxnRef { get; }
        public string BankCode { get; }
        public string ResponseCode { get; }
        public DateTime? PayDate { get; }
        public string RawData { get; }
        public DateTime CreatedAt { get; }

        public bool IsSuccess => ResponseCode == "00";
    }
}
