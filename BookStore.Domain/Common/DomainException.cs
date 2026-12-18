using System;

namespace BookStore.Domain.Common
{
    /// <summary>
    /// Loi vi pham luat nghiep vu (vd. het hang, so luong sai).
    /// Thong bao viet tieng Viet co dau vi se hien thang cho nguoi dung.
    /// </summary>
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message) { }

        /// <summary>Nem loi neu dieu kien sai: DomainException.When(stock &lt; 0, "...").</summary>
        public static void When(bool condition, string message)
        {
            if (condition) throw new DomainException(message);
        }
    }
}
