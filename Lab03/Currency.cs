using System;
using Math = System.Math;

public abstract class Currency
{
    public double Value { get; set; }
    protected Currency(double value) => Value = value;
}

public class CurrencyUSD : Currency
{
    public static double RateToEUR = 0.95;
    public static double RateToRUB = 90.0;
    public CurrencyUSD(double value) : base(value) { }

    public static explicit operator CurrencyEUR(CurrencyUSD usd) => new CurrencyEUR(usd.Value * RateToEUR);
    public static explicit operator CurrencyRUB(CurrencyUSD usd) => new CurrencyRUB(usd.Value * RateToRUB);
}

public class CurrencyEUR : Currency
{
    public static double RateToUSD = 1.05;
    public static double RateToRUB = 95.0;
    public CurrencyEUR(double value) : base(value) { }

    public static explicit operator CurrencyUSD(CurrencyEUR eur) => new CurrencyUSD(eur.Value * RateToUSD);
    public static explicit operator CurrencyRUB(CurrencyEUR eur) => new CurrencyRUB(eur.Value * RateToRUB);
}

public class CurrencyRUB : Currency
{
    public static double RateToUSD = 0.011;
    public static double RateToEUR = 0.0105;
    public CurrencyRUB(double value) : base(value) { }

    public static explicit operator CurrencyUSD(CurrencyRUB rub) => new CurrencyUSD(rub.Value * RateToUSD);
    public static explicit operator CurrencyEUR(CurrencyRUB rub) => new CurrencyEUR(rub.Value * RateToEUR);
}

public struct Vector
{
    public double x, y, z;

    public Vector(double x, double y, double z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public double Length => Math.Sqrt(x * x + y * y + z * z);

    // Сложение векторов
    public static Vector operator +(Vector a, Vector b) => new Vector(a.x + b.x, a.y + b.y, a.z + b.z);

    // Умножение векторов (поэлементно)
    public static Vector operator *(Vector a, Vector b) => new Vector(a.x * b.x, a.y * b.y, a.z * b.z);

    // Умножение вектора на число
    public static Vector operator *(Vector a, double scalar) => new Vector(a.x * scalar, a.y * scalar, a.z * scalar);
    public static Vector operator *(double scalar, Vector a) => a * scalar;

    // Логические операторы (по длине)
    public static bool operator >(Vector a, Vector b) => a.Length > b.Length;
    public static bool operator <(Vector a, Vector b) => a.Length < b.Length;
    public static bool operator >=(Vector a, Vector b) => a.Length >= b.Length;
    public static bool operator <=(Vector a, Vector b) => a.Length <= b.Length;

    public override string ToString() => $"({x}, {y}, {z})";
}
