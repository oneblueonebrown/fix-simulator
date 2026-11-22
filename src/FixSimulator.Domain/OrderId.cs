namespace FixSimulator.Domain;

public readonly record struct OrderId
{
    public Guid Value { get; }

    public OrderId(Guid value)
    /*
     * The public constructor rebuilds an ID from a Guid that already exists.
     * In Chapter 5, an order ID will arrive inside a RabbitMQ message as a plain Guid,
     * and the consumer needs to turn it back into an OrderId.
     * This is called rehydration.
     */
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("OrderId cannot be empty", nameof(value));
        }

        Value = value;
    }

    public static OrderId New() => new(Guid.CreateVersion7());  // CreateVersion7 instead of NewGuid since the former adds a timestamp to new IDs

    public override string ToString() => Value.ToString();
}
