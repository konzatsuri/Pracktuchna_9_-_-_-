using System;

namespace StudentGroupManagement2
{
    public readonly struct Money : IEquatable<Money>
    {
        public decimal Amount { get; }
        public string Currency { get; }

        public Money(decimal amount, string currency)
        {
            if (string.IsNullOrWhiteSpace(currency))
                throw new ArgumentException("Currency cannot be null or whitespace.", nameof(currency));

            Amount = amount;
            Currency = currency.ToUpperInvariant();
        }

        public override bool Equals(object? obj)
        {
            return obj is Money other && Equals(other);
        }

        public bool Equals(Money other)
        {
            return Amount == other.Amount && Currency == other.Currency;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Amount, Currency);
        }

        public static bool operator ==(Money left, Money right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Money left, Money right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return $"{Amount:F2} {Currency}";
        }

        public void Deconstruct(out decimal amount, out string currency)
        {
            amount = Amount;
            currency = Currency;
        }
    }
}
