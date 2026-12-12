using System.Text.Json.Serialization;

namespace recipe_book_api.Models;

[JsonConverter(typeof(JsonStringEnumConverter<LogType>))]
public enum LogType
{
    Breakfast,
    Lunch,
    Dinner,
    Snacks
}
