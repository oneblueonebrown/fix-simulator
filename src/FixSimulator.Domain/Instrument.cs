namespace FixSimulator.Domain;

public sealed record Instrument
{
    public string Symbol { get; }
    public string Description { get; }
    public string Exchange { get; }
    public string Currency { get; }
    public decimal TickSize { get; }
    public decimal ContractMultiplier { get; }
    public DateOnly? FixingDate { get; }
    public DateOnly? SettlementDate { get; }

    public Instrument(
        string? symbol,
        string? description,
        string? exchange,
        string? currency,
        decimal tickSize,
        decimal contractMultiplier,
        DateOnly? fixingDate,
        DateOnly? settlementDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(symbol);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentException.ThrowIfNullOrWhiteSpace(exchange);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tickSize);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(contractMultiplier);

        Symbol = symbol;
        Description = description;
        Exchange = exchange;
        Currency = currency;
        TickSize = tickSize;
        ContractMultiplier = contractMultiplier;
        FixingDate = fixingDate;
        SettlementDate = settlementDate;
    }

    public bool IsOnTick(Price price) => price.Value % TickSize == 0;

    public override string ToString() => $"{Symbol} ({Exchange})";
}
