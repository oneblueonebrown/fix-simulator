namespace FixSimulator.Domain;

public enum ExecType
{
    New = 1,
    PartiallyFill = 2,
    Fill = 3,
    Cancellation = 4,
    Rejection = 5
}
