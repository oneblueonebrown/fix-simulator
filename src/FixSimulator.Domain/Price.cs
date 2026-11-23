using System.Globalization;

namespace FixSimulator.Domain;

public readonly record struct Price: IComparable<Price>
{
    public decimal Value { get; }

    public Price(decimal value)
    {
        if (value <= 0)
            throw new ArgumentOutOfRangeException(nameof(value), value, "Price must be greater than zero.");

        Value = value;
    }

    public int CompareTo(Price other) => Value.CompareTo(other.Value);

    public static bool operator >(Price left, Price right) => left.Value > right.Value;
    public static bool operator <(Price left, Price right) => left.Value < right.Value;
    public static bool operator >=(Price left, Price right) => left.Value >= right.Value;
    public static bool operator <=(Price left, Price right) => left.Value <= right.Value;

    public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);
}
