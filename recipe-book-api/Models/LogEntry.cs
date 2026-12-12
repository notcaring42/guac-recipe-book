namespace recipe_book_api.Models;

public class LogEntry
{
    public int Id { get; set; }

    public int LogId { get; set; }
    public Log Log { get; set; } = null!;

    public int FoodId { get; set; }
    public Food Food { get; set; } = null!;

    public decimal Quantity { get; set; }
    public Unit Unit { get; set; }

    // Requires Food to be loaded.
    public decimal CalculateCalories() =>
        Food.Calories * UnitExtensions.Convert(Quantity, Unit, Food.ServingUnit) / Food.ServingQuantity;
}
