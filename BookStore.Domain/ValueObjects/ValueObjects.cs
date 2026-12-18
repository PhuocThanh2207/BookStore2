using System;
using BookStore.Domain.Common;

namespace BookStore.Domain.ValueObjects
{
    /// <summary>So tien (VND, khong co phan le). Bat bien, khong am.</summary>
    public struct Money : IEquatable<Money>
    {
        public decimal Amount { get; }

        public Money(decimal amount)
        {
            DomainException.When(amount < 0, "Số tiền không được âm.");
            DomainException.When(decimal.Truncate(amount) != amount, "Số tiền phải là số nguyên (VNĐ).");
            Amount = amount;
        }

        public static readonly Money Zero = new Money(0);

        public Money Add(Money other) => new Money(Amount + other.Amount);
        public Money Times(int quantity) => new Money(Amount * quantity);

        public bool Equals(Money other) => Amount == other.Amount;
        public override bool Equals(object obj) => obj is Money m && Equals(m);
        public override int GetHashCode() => Amount.GetHashCode();
        public override string ToString() => Amount.ToString("#,0") + "đ";
    }

    /// <summary>So luong 1 dau sach trong gio / don: 1..999.</summary>
    public struct Quantity
    {
        public const int Max = 999;
        public int Value { get; }

        public Quantity(int value)
        {
            DomainException.When(value < 1, "Số lượng phải từ 1 trở lên.");
            DomainException.When(value > Max, "Số lượng tối đa là " + Max + " cuốn.");
            Value = value;
        }

        public Quantity Add(Quantity other) => new Quantity(Value + other.Value);
        public override string ToString() => Value.ToString();
    }

    /// <summary>So sao danh gia: 1..5.</summary>
    public struct Rating
    {
        public byte Stars { get; }

        public Rating(int stars)
        {
            DomainException.When(stars < 1 || stars > 5, "Số sao phải từ 1 đến 5.");
            Stars = (byte)stars;
        }
    }
}
