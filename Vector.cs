namespace StudentGroupManagement2;

/// <summary>
/// Представляє тривимірний вектор з підтримкою арифметичних операцій.
/// </summary>
public class Vector
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }

    public Vector(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);

    // Arithmetic
    public static Vector operator +(Vector v1, Vector v2) => new Vector(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
    public static Vector operator -(Vector v1, Vector v2) => new Vector(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
    public static Vector operator *(Vector v1, double scalar) => new Vector(v1.X * scalar, v1.Y * scalar, v1.Z * scalar);
    public static Vector operator *(double scalar, Vector v1) => v1 * scalar;

    // Unary
    public static Vector operator ++(Vector v) => new Vector(v.X + 1, v.Y + 1, v.Z + 1);
    public static Vector operator --(Vector v) => new Vector(v.X - 1, v.Y - 1, v.Z - 1);

    // Comparison (based on length)
    public static bool operator >(Vector v1, Vector v2) => v1.Length > v2.Length;
    public static bool operator <(Vector v1, Vector v2) => v1.Length < v2.Length;

    // Equality
    public static bool operator ==(Vector v1, Vector v2) => v1.X == v2.X && v1.Y == v2.Y && v1.Z == v2.Z;
    public static bool operator !=(Vector v1, Vector v2) => !(v1 == v2);

    // Explicit conversion to double (Length)
    public static explicit operator double(Vector v) => v.Length;

    public override string ToString() => $"({X:F1}, {Y:F1}, {Z:F1}) [L: {Length:F2}]";

    public override bool Equals(object? obj) => obj is Vector v && v == this;
    public override int GetHashCode() => HashCode.Combine(X, Y, Z);
}
