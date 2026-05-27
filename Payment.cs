using System;

namespace StudentGroupManagement2;

public abstract class Payment
{
    public decimal Amount { get; set; }
    public DateTime Timestamp { get; set; }

    protected Payment(decimal amount)
    {
        Amount = amount;
        Timestamp = DateTime.Now;
    }

    public abstract void ProcessPayment();
    
    public virtual string GetPaymentDetails()
    {
        return $"Payment of {Amount:C} at {Timestamp:g}";
    }
}

public class CardPayment : Payment
{
    public string CardNumber { get; set; }

    public CardPayment(decimal amount, string cardNumber) : base(amount)
    {
        CardNumber = cardNumber;
    }

    public override void ProcessPayment()
    {
        Console.WriteLine($"[Card] Processing {Amount:C} from card ****{CardNumber.Substring(Math.Max(0, CardNumber.Length - 4))}");
    }

    public override string GetPaymentDetails()
    {
        return base.GetPaymentDetails() + $" via Card (****{CardNumber.Substring(Math.Max(0, CardNumber.Length - 4))})";
    }
}

public class CashPayment : Payment
{
    public string Currency { get; set; }

    public CashPayment(decimal amount, string currency = "UAH") : base(amount)
    {
        Currency = currency;
    }

    public override void ProcessPayment()
    {
        Console.WriteLine($"[Cash] Processing {Amount} {Currency} cash payment.");
    }

    public override string GetPaymentDetails()
    {
        return base.GetPaymentDetails() + $" in Cash ({Currency})";
    }
}

public class CryptoPayment : Payment
{
    public string WalletAddress { get; set; }
    public string CurrencyCode { get; set; }

    public CryptoPayment(decimal amount, string wallet, string code = "BTC") : base(amount)
    {
        WalletAddress = wallet;
        CurrencyCode = code;
    }

    public override void ProcessPayment()
    {
        Console.WriteLine($"[Crypto] Sending {Amount} {CurrencyCode} to wallet {WalletAddress.Substring(0, 8)}...");
    }

    public override string GetPaymentDetails()
    {
        return base.GetPaymentDetails() + $" via Crypto ({CurrencyCode} to {WalletAddress.Substring(0, 8)}...)";
    }
}
