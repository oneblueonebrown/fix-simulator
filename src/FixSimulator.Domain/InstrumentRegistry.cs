using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
namespace FixSimulator.Domain;

public sealed class InstrumentRegistry
{
    private readonly FrozenDictionary<string, Instrument> _instruments;

    public InstrumentRegistry(IEnumerable<Instrument> instruments)
    {
        ArgumentNullException.ThrowIfNull(instruments);

        var bySymbol = new Dictionary<string, Instrument>(StringComparer.Ordinal);

        foreach (var instrument in instruments)
        {
            ArgumentNullException.ThrowIfNull(instrument);

            if (!bySymbol.TryAdd(instrument.Symbol, instrument))
                throw new ArgumentException($"Duplicate instrument symbol: {instrument.Symbol}", nameof(instruments));
        }

        _instruments = bySymbol.ToFrozenDictionary(StringComparer.Ordinal);
    }

    public IReadOnlyCollection<Instrument> All => _instruments.Values;

    public Instrument GetBySymbol(string? symbol)
        => TryGetBySymbol(symbol, out var instrument)
        ? instrument
        : throw new KeyNotFoundException($"Unknown instrument: '{symbol}'.");

    public bool TryGetBySymbol(string? symbol, [NotNullWhen(true)] out Instrument? instrument)
    {
        if (symbol is null)
        {
            instrument = null;
            return false;
        }

        return _instruments.TryGetValue(symbol, out instrument);
    }
}
