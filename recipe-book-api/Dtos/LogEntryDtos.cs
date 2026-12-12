using recipe_book_api.Models;

namespace recipe_book_api.Dtos;

// Properties are nullable so a missing value is reported as required.
public record CreateLogEntryRequest(int? FoodId, decimal? Quantity, Unit? Unit)
{
    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();

        if (FoodId is null)
        {
            errors[nameof(FoodId)] = ["FoodId is required."];
        }

        errors.ValidateQuantity(nameof(Quantity), Quantity);
        errors.ValidateUnit(nameof(Unit), Unit);

        return errors;
    }
}

public record LogEntryResponse(int Id, FoodResponse Food, decimal Quantity, Unit Unit, decimal Calories)
{
    // Requires entry.Food to be loaded.
    public static LogEntryResponse From(LogEntry entry) => new(
        entry.Id,
        FoodResponse.From(entry.Food),
        entry.Quantity,
        entry.Unit,
        Math.Round(entry.CalculateCalories(), 1));
}
