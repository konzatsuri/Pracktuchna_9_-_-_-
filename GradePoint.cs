namespace StudentGroupManagement2;

/// <summary>
/// Представляє оцінку (0-10) з підтримкою логічних операторів.
/// </summary>
public class GradePoint
{
    private double _value;

    public double Value
    {
        get => _value;
        set
        {
            if (value < 0 || value > 10)
                throw new ArgumentException("Оцінка має бути від 0 до 10!");
            _value = Math.Round(value, 2);
        }
    }

    public GradePoint(double value)
    {
        Value = value;
    }

    // Binary +
    public static GradePoint operator +(GradePoint a, GradePoint b) => new GradePoint(Math.Min(10, a.Value + b.Value));
    public static GradePoint operator +(GradePoint a, double b) => new GradePoint(Math.Min(10, a.Value + b));

    // Unary ++, --
    public static GradePoint operator ++(GradePoint a) => new GradePoint(Math.Min(10, a.Value + 1));
    public static GradePoint operator --(GradePoint a) => new GradePoint(Math.Max(0, a.Value - 1));

    // Comparison
    public static bool operator >(GradePoint a, GradePoint b) => a.Value > b.Value;
    public static bool operator <(GradePoint a, GradePoint b) => a.Value < b.Value;
    public static bool operator >=(GradePoint a, GradePoint b) => a.Value >= b.Value;
    public static bool operator <=(GradePoint a, GradePoint b) => a.Value <= b.Value;

    // true/false and logical NOT operators
    public static bool operator true(GradePoint a) => a.Value >= 8;
    public static bool operator false(GradePoint a) => a.Value < 8;
    public static bool operator !(GradePoint a) => a.Value < 8;

    // Implicit conversions
    public static implicit operator double(GradePoint gp) => gp.Value;
    public static implicit operator GradePoint(double d) => new GradePoint(d);

    public override string ToString() => Value.ToString("F1");

    public override bool Equals(object? obj) => obj is GradePoint gp && gp.Value == Value;
    public override int GetHashCode() => Value.GetHashCode();
}
