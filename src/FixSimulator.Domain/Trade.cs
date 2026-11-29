namespace FixSimulator.Domain;

public sealed record Trade
{
    public TradeId Id { get; }
    public string Symbol { get; }
    public Price Price { get; }
    public Quantity Quantity { get; }
    public OrderId BuyOrderId { get; }
    public OrderId SellOrderId { get; }
    public Side AggressorSide { get; }
    public DateTimeOffset ExecutedAt { get; }

    public Trade(
        string? symbol,
        Price price,
        Quantity quantity,
        OrderId buyOrderId,
        OrderId sellOrderId,
        Side aggressorSide,
        DateTimeOffset executedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(symbol);

        if (quantity.IsZero)
            throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "Trade quantity must be positive.");

        if (buyOrderId == sellOrderId)
            throw new ArgumentException("An order cannot trade with itself.", nameof(sellOrderId));

        if (!Enum.IsDefined(aggressorSide))
            throw new ArgumentOutOfRangeException(nameof(aggressorSide), aggressorSide, "Unknown side.");

        Id = TradeId.New();
        Symbol = symbol;
        Price = price;
        Quantity = quantity;
        BuyOrderId = buyOrderId;
        SellOrderId = sellOrderId;
        AggressorSide = aggressorSide;
        ExecutedAt = executedAt;
    }

}
