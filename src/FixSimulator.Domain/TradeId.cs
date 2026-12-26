namespace FixSimulator.Domain;

public readonly record struct TradeId:  IStronglyTypedId
{
    public Guid Value { get; }

    public TradeId(Guid value)
    {
        IdGuard.ThrowIfEmpty(value);

        Value = value;
    }

    public static TradeId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
