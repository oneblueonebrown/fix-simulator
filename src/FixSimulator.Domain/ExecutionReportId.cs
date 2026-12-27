namespace FixSimulator.Domain;

public readonly record struct ExecutionReportId:  IStronglyTypedId
{
    public Guid Value { get; }

    public ExecutionReportId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("Value cannot be empty", nameof(value));

        Value = value;
    }

    public static ExecutionReportId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
