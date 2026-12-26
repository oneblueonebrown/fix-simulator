using System.Runtime.CompilerServices;
namespace FixSimulator.Domain;

internal static class IdGuard
{
    public static void ThrowIfEmpty(
        Guid value,
        [CallerArgumentExpression(nameof(value))]
        string? paramName = null)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("ID cannot be empty.", paramName);
    }
    public static void ThrowIfEmpty<TId>(
        TId id,
        [CallerArgumentExpression(nameof(id))] string? paramName = null)
        where TId : struct, IStronglyTypedId
    {
        if (id.Value == Guid.Empty)
            throw new ArgumentException($"{typeof(TId).Name} cannot be empty.", paramName);
    }


}
