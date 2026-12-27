using System.Globalization;

namespace FixSimulator.Domain;

public readonly record struct Quantity: IComparable<Quantity>
{
    public static readonly Quantity Zero = new(0);

    public int Value  { get; }

    public Quantity(int value)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(nameof(value), value, "Quantity must be greater than or equal to zero.");

        Value = value;
    }

    public bool IsZero => Value == 0;

    public static Quantity Min(Quantity left, Quantity right) => left <= right ? left : right;

    public int CompareTo(Quantity other) => Value.CompareTo(other.Value);

    public static Quantity operator +(Quantity left, Quantity right) => new(checked(left.Value + right.Value));
    // Using the `checked` operator here since values greater than int.MaxValue would return a negative number
    // Even though it would be caught by the constructor, the error log indicating a negative quantity would be misleading

    public static Quantity operator -(Quantity left, Quantity right) => new(left.Value - right.Value);

    public static bool operator >(Quantity left, Quantity right) => left.Value > right.Value;
    public static bool operator <(Quantity left, Quantity right) => left.Value < right.Value;
    public static bool operator >=(Quantity left, Quantity right) => left.Value >= right.Value;
    public static bool operator <=(Quantity left, Quantity right) => left.Value <= right.Value;

    public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);
}
