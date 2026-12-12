namespace recipe_book_api.Models;

public class Food
{
    public int Id { get; set; }
    public required string Name { get; set; }

    // Calories in one serving, e.g. 120 calories per 30 grams.
    public int Calories { get; set; }
    public decimal ServingQuantity { get; set; }
    public Unit ServingUnit { get; set; }
}
