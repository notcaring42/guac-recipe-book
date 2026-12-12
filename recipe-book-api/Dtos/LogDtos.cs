using recipe_book_api.Models;

namespace recipe_book_api.Dtos;

// Properties are nullable so a missing value is reported as an error
// instead of silently defaulting to 0001-01-01 or Breakfast.
public record CreateLogRequest(DateOnly? Date, LogType? Type)
{
    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();

        if (Date is null)
        {
            errors[nameof(Date)] = ["Date is required."];
        }

        if (Type is null)
        {
            errors[nameof(Type)] = ["Type is required."];
        }
        // The JSON converter also accepts numbers, including undefined ones.
        else if (!Enum.IsDefined(Type.Value))
        {
            errors[nameof(Type)] = [$"Type must be one of: {string.Join(", ", Enum.GetNames<LogType>())}."];
        }

        return errors;
    }
}

public record LogResponse(
    int Id,
    DateOnly Date,
    LogType Type,
    decimal TotalCalories,
    IReadOnlyList<LogEntryResponse> Entries)
{
    // Requires log.Entries and each entry's Food to be loaded.
    public static LogResponse From(Log log) => new(
        log.Id,
        log.Date,
        log.Type,
        // Sum before rounding so per-entry rounding doesn't accumulate.
        Math.Round(log.Entries.Sum(entry => entry.CalculateCalories()), 1),
        log.Entries.OrderBy(entry => entry.Id).Select(LogEntryResponse.From).ToList());
}
