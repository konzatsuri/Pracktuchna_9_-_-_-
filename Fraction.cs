namespace StudentGroupManagement2;

/// <summary>
/// Представляє звичайний дріб з автоматичним скороченням.
/// </summary>
public class Fraction
{
    public long Numerator { get; private set; }
    public long Denominator { get; private set; }

    public Fraction(long numerator, long denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменник не може бути нулем!");

        Numerator = numerator;
        Denominator = denominator;
        Simplify();
    }

    private void Simplify()
    {
        long common = GCD(Math.Abs(Numerator), Math.Abs(Denominator));
        Numerator /= common;
        Denominator /= common;

        if (Denominator < 0)
        {
            Numerator = -Numerator;
            Denominator = -Denominator;
        }
    }

    private static long GCD(long a, long b)
    {
        while (b != 0)
        {
            a %= b;
            (a, b) = (b, a);
        }
        return a;
    }

    // Arithmetic
    public static Fraction operator +(Fraction f1, Fraction f2) => 
        new Fraction(f1.Numerator * f2.Denominator + f2.Numerator * f1.Denominator, f1.Denominator * f2.Denominator);

    public static Fraction operator -(Fraction f1, Fraction f2) => 
        new Fraction(f1.Numerator * f2.Denominator - f2.Numerator * f1.Denominator, f1.Denominator * f2.Denominator);

    public static Fraction operator *(Fraction f1, Fraction f2) => 
        new Fraction(f1.Numerator * f2.Numerator, f1.Denominator * f2.Denominator);

    public static Fraction operator /(Fraction f1, Fraction f2) => 
        new Fraction(f1.Numerator * f2.Denominator, f1.Denominator * f2.Numerator);

    // Comparison
    public static bool operator >(Fraction f1, Fraction f2) => 
        (double)f1.Numerator / f1.Denominator > (double)f2.Numerator / f2.Denominator;

    public static bool operator <(Fraction f1, Fraction f2) => 
        (double)f1.Numerator / f1.Denominator < (double)f2.Numerator / f2.Denominator;

    public static bool operator ==(Fraction f1, Fraction f2) => 
        f1.Numerator == f2.Numerator && f1.Denominator == f2.Denominator;

    public static bool operator !=(Fraction f1, Fraction f2) => !(f1 == f2);

    public override string ToString() => Denominator == 1 ? Numerator.ToString() : $"{Numerator}/{Denominator}";

    public override bool Equals(object? obj) => obj is Fraction f && f == this;
    public override int GetHashCode() => HashCode.Combine(Numerator, Denominator);
}
