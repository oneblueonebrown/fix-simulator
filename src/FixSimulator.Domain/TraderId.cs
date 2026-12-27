namespace FixSimulator.Domain;

public readonly record struct TraderId
{
    public string Value { get; }

    public TraderId(string? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        Value = value;
    }

    public override string ToString() => Value;
}
