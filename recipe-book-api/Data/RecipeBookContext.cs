using Microsoft.EntityFrameworkCore;
using recipe_book_api.Models;

namespace recipe_book_api.Data;

public class RecipeBookContext : DbContext
{
    public RecipeBookContext(DbContextOptions<RecipeBookContext> options)
        : base(options)
    {
    }

    public DbSet<Food> Foods => Set<Food>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Log> Logs => Set<Log>();
    public DbSet<LogEntry> LogEntries => Set<LogEntry>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Store enum names rather than numbers so reordering an enum can't change existing rows.
        configurationBuilder.Properties<LogType>().HaveConversion<string>();
        configurationBuilder.Properties<Unit>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Username)
                .HasMaxLength(Dtos.CreateUserRequest.UsernameMaxLength);
            // Lookups and uniqueness go through the normalized column, which is
            // case-insensitive for all scripts (SQLite's NOCASE only folds A-Z).
            user.HasIndex(u => u.NormalizedUsername).IsUnique();
        });

        modelBuilder.Entity<Log>()
            .HasIndex(log => new { log.Date, log.Type })
            .IsUnique();

        // Deleting a food must not silently remove it from past logs.
        modelBuilder.Entity<LogEntry>()
            .HasOne(entry => entry.Food)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }

    /// <summary>True when the save failed because a UNIQUE constraint was violated.</summary>
    public static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is Microsoft.Data.Sqlite.SqliteException { SqliteExtendedErrorCode: 2067 }; // SQLITE_CONSTRAINT_UNIQUE
}
