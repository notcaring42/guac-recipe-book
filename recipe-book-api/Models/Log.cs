namespace recipe_book_api.Models;

public class Log
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public LogType Type { get; set; }
    public List<LogEntry> Entries { get; set; } = [];
}
