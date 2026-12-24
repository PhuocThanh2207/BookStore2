namespace BookStore.Domain.Enums
{
    /// <summary>Cot Accounts.Permission</summary>
    public enum Role : byte
    {
        Customer = 0,
        Admin = 1
    }

    /// <summary>Cot Orders.Status - chi di theo thu tu, xem Order.MoveNext()</summary>
    public enum OrderStatus : byte
    {
        Pending = 0,     // Cho xac nhan
        Confirmed = 1,   // Da xac nhan
        Packing = 2,     // Dang dong goi
        Shipping = 3,    // Dang giao hang
        Delivered = 4,   // Giao thanh cong
        Cancelled = 5    // Da huy
    }

    /// <summary>Cot Orders.PaymentMethod</summary>
    public enum PaymentMethod : byte
    {
        Cod = 0,
        VnPay = 1        // thanh toan truc tuyen: chuyen khoan ma QR (mac dinh) hoac cong VNPay
    }

    /// <summary>Cot Orders.PaymentStatus</summary>
    public enum PaymentStatus : byte
    {
        Unpaid = 0,
        Paid = 1,
        Failed = 2
    }
}
