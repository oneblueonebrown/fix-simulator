namespace FixSimulator.Domain;

public readonly record struct TradeId
{
    public Guid Value { get; }

    public TradeId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("TradeId cannot be empty", nameof(value));
        }

        Value = value;
    }

    public static TradeId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
