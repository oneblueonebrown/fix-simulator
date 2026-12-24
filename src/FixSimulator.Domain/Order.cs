namespace FixSimulator.Domain;

public sealed class Order
{
    public OrderId Id { get; }
    public TraderId TraderId { get; }
    public string ClOrdId { get; }
    public string Symbol { get; }
    public Side Side { get; }
    public OrderType OrderType { get; }
    public TimeInForce TimeInForce { get; }
    public Price? LimitPrice { get; }
    public Quantity Quantity { get; }
    public DateTimeOffset CreatedAt { get; }

    public Quantity FilledQuantity { get; private set; } = Quantity.Zero;
    public OrderStatus Status { get; private set; } = OrderStatus.New;
    public string? RejectionReason { get; private set; }
    public Quantity RemainingQuantity => Quantity - FilledQuantity;

    public bool IsTerminal => Status is OrderStatus.Filled
                                     or OrderStatus.Cancelled
                                     or OrderStatus.Rejected;

    public bool IsActive => !IsTerminal;

    public Order(
        OrderId id,
        TraderId traderId,
        string? clOrdId,
        string? symbol,
        Side side,
        OrderType orderType,
        TimeInForce timeInForce,
        Quantity quantity,
        Price? limitPrice,
        DateTimeOffset createdAt)
    {
        if (id.Value == Guid.Empty)
            throw new ArgumentException("Order ID cannot be empty.", nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(clOrdId);
        ArgumentNullException.ThrowIfNull(symbol);

        if (!Enum.IsDefined(side))
            throw new ArgumentOutOfRangeException(nameof(side), side, "Unknown side.");
        if (!Enum.IsDefined(orderType))
            throw new ArgumentOutOfRangeException(nameof(orderType), orderType, "Unknown order type.");
        if (!Enum.IsDefined(timeInForce))
            throw new ArgumentOutOfRangeException(nameof(timeInForce), timeInForce, "Unknown time in force.");

        if (quantity.IsZero)
            throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "Order quantity must be positive.");

        if (orderType == OrderType.Limit && limitPrice is null)
            throw new ArgumentException("Limit orders require a price.", nameof(limitPrice));

        if (orderType == OrderType.Market && limitPrice is not null)
            throw new ArgumentException("Market orders cannot have a price.", nameof(limitPrice));
            // TODO: Market orders could ignore the price limit, we can avoid this exception

            Id = id;
            TraderId = traderId;
            ClOrdId = clOrdId;
            Symbol = symbol;
            Side = side;
            OrderType = orderType;
            TimeInForce = timeInForce;
            Quantity = quantity;
            LimitPrice = limitPrice;
            CreatedAt = createdAt;
    }

    public void Fill(Quantity fillQuantity)
    {
        EnsureActive(nameof(Fill));

        if (fillQuantity.IsZero)
            throw new ArgumentOutOfRangeException(nameof(fillQuantity), fillQuantity, "Fill quantity must be positive.");

        if (fillQuantity > RemainingQuantity)
            throw new ArgumentOutOfRangeException(nameof(fillQuantity), fillQuantity, "Fill quantity must be less than remaining quantity.");

        FilledQuantity += fillQuantity;
        Status = RemainingQuantity.IsZero ? OrderStatus.Filled : OrderStatus.PartiallyFilled;
    }

    public void Cancel()
    {
        EnsureActive(nameof(Cancel));
        Status = OrderStatus.Cancelled;
    }

    public void Reject(string? reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        if (Status != OrderStatus.New)
            throw new InvalidOperationException($"Cannot reject order {Id} in status {Status}.");

        RejectionReason = reason;
        Status = OrderStatus.Rejected;
    }

    public void EnsureActive(string operation)
    {
        if (IsTerminal)
            throw new InvalidOperationException($"Cannot {operation} order {Id} in terminal status {Status}.");
    }
}
