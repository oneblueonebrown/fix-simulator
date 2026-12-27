namespace FixSimulator.Domain;

public sealed record ExecutionReport
{
    public ExecutionReportId Id { get; }
    public OrderId OrderId { get; }
    public TraderId TraderId { get; }
    public string ClOrdId { get; }
    public string Symbol { get; }
    public Side Side { get; }
    public ExecType ExecType { get; }
    public OrderStatus OrderStatus { get; }
    public Quantity OrderQuantity { get; }
    public Quantity CumulativeQuantity { get; }
    public Quantity LeavesQuantity { get; }
    public TradeId? TradeId { get; }  // allow null for orders canceled with no fill
    public Price? LastPrice { get; }  // allow null for orders canceled with no fill
    public Quantity? LastQuantity { get; }  // allow null for orders canceled with no fill
    public string? RejectionReason { get; }
    public DateTimeOffset TransactTime { get; }

    private ExecutionReport(ExecutionReportId id, Order order, ExecType execType, Trade? trade, DateTimeOffset transactTime)
    {

        IdGuard.ThrowIfEmpty(id);

        Id = id;
        OrderId = order.Id;
        TraderId = order.TraderId;
        ClOrdId = order.ClOrdId;
        Symbol = order.Symbol;
        Side = order.Side;
        ExecType = execType;
        OrderStatus = order.Status;
        OrderQuantity = order.Quantity;
        CumulativeQuantity = order.FilledQuantity;
        LeavesQuantity = order.IsActive ? order.RemainingQuantity : Quantity.Zero; // TODO: Move this to `Order` domain
        TradeId = trade?.Id;
        LastPrice = trade?.Price;
        LastQuantity = trade?.Quantity;
        RejectionReason = order.RejectionReason;
        TransactTime = transactTime;
    }

    public static ExecutionReport ForNew(ExecutionReportId id, Order order, DateTimeOffset transactTime)
    {
        ArgumentNullException.ThrowIfNull(order);
        EnsureStatus(order, OrderStatus.New);
        return new ExecutionReport(id, order, ExecType.New, trade: null, transactTime);
    }

    public static ExecutionReport ForFill(ExecutionReportId id, Order order, Trade trade, DateTimeOffset transactTime)
    {
        IdGuard.ThrowIfEmpty(id);

        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(trade);

        if (trade.BuyOrderId != order.Id && trade.SellOrderId != order.Id)
            throw new ArgumentException($"Trade {trade.Id} does not match order {order.Id}");

        var execType = order.Status switch
        {
            OrderStatus.PartiallyFilled => ExecType.PartiallyFill,
            OrderStatus.Filled => ExecType.Fill,
            _ => throw new InvalidOperationException(
                $"Cannot report a fill for order {order.Id}, status {order.Status}")
        };

        return new ExecutionReport(id, order, execType, trade, transactTime);
    }

    public static ExecutionReport ForCancellation(ExecutionReportId id, Order order, DateTimeOffset transactTime)
    {
        IdGuard.ThrowIfEmpty(id);
        ArgumentNullException.ThrowIfNull(order);
        EnsureStatus(order, OrderStatus.Cancelled);

        return new ExecutionReport(id, order, ExecType.Cancellation, trade: null, transactTime);
    }

    public static ExecutionReport ForRejection(ExecutionReportId id, Order order, DateTimeOffset transactTime)
    {
        IdGuard.ThrowIfEmpty(id);

        ArgumentNullException.ThrowIfNull(order);
        EnsureStatus(order, OrderStatus.Rejected);
        return new ExecutionReport(id, order, ExecType.Rejection, trade: null, transactTime);
    }

    private static void EnsureStatus(Order order, OrderStatus expected)
    {
        if (order.Status != expected)
            throw new InvalidOperationException(
                $"Expected order {order.Id} to be {expected}, got {order.Status} instead.");
    }
}
