using System.Text.Json.Serialization;

namespace recipe_book_api.Models;

[JsonConverter(typeof(JsonStringEnumConverter<Unit>))]
public enum Unit
{
    // Counts the food itself, e.g. 2 bananas.
    Each,

    // Weight
    Gram,
    Kilogram,
    Ounce,
    Pound,

    // Volume
    Milliliter,
    Liter,
    Teaspoon,
    Tablespoon,
    FluidOunce,
    Cup
}

public enum UnitKind
{
    Count,
    Weight,
    Volume
}

public static class UnitExtensions
{
    // Size of one unit relative to its kind's base unit: grams for weight,
    // milliliters for volume. Volumes are US customary measures.
    private static (UnitKind Kind, decimal Size) Describe(Unit unit) => unit switch
    {
        Unit.Each => (UnitKind.Count, 1m),
        Unit.Gram => (UnitKind.Weight, 1m),
        Unit.Kilogram => (UnitKind.Weight, 1000m),
        Unit.Ounce => (UnitKind.Weight, 28.349523125m),
        Unit.Pound => (UnitKind.Weight, 453.59237m),
        Unit.Milliliter => (UnitKind.Volume, 1m),
        Unit.Liter => (UnitKind.Volume, 1000m),
        Unit.Teaspoon => (UnitKind.Volume, 4.92892159375m),
        Unit.Tablespoon => (UnitKind.Volume, 14.78676478125m),
        Unit.FluidOunce => (UnitKind.Volume, 29.5735295625m),
        Unit.Cup => (UnitKind.Volume, 236.5882365m),
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unknown unit.")
    };

    public static bool CanConvertTo(this Unit from, Unit to) =>
        Describe(from).Kind == Describe(to).Kind;

    public static decimal Convert(decimal quantity, Unit from, Unit to)
    {
        if (!from.CanConvertTo(to))
        {
            throw new InvalidOperationException($"Cannot convert {from} to {to}.");
        }

        return from == to ? quantity : quantity * Describe(from).Size / Describe(to).Size;
    }
}
