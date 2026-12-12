using recipe_book_api.Models;

namespace recipe_book_api.Dtos;

public static class QuantityValidation
{
    // Bounds keep calorie calculations well inside decimal's range.
    public const decimal Min = 0.001m;
    public const decimal Max = 1_000_000m;

    public static void ValidateQuantity(this Dictionary<string, string[]> errors, string field, decimal? quantity)
    {
        if (quantity is null)
        {
            errors[field] = [$"{field} is required."];
        }
        else if (quantity is < Min or > Max)
        {
            errors[field] = [$"{field} must be between {Min} and {Max}."];
        }
    }

    public static void ValidateUnit(this Dictionary<string, string[]> errors, string field, Unit? unit)
    {
        if (unit is null)
        {
            errors[field] = [$"{field} is required."];
        }
        // The JSON converter also accepts numbers, including undefined ones.
        else if (!Enum.IsDefined(unit.Value))
        {
            errors[field] = [$"{field} must be one of: {string.Join(", ", Enum.GetNames<Unit>())}."];
        }
    }
}
