using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace recipe_book_api.Migrations;

/// <inheritdoc />
public partial class _20261212203153_AddLogs : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Existing foods have no recorded serving size, so treat their calories as being for one item.
        migrationBuilder.AddColumn<decimal>(
            name: "ServingQuantity",
            table: "Foods",
            type: "TEXT",
            nullable: false,
            defaultValue: 1m);

        migrationBuilder.AddColumn<string>(
            name: "ServingUnit",
            table: "Foods",
            type: "TEXT",
            nullable: false,
            defaultValue: "Each");

        migrationBuilder.CreateTable(
            name: "Logs",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                Type = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Logs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "LogEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                LogId = table.Column<int>(type: "INTEGER", nullable: false),
                FoodId = table.Column<int>(type: "INTEGER", nullable: false),
                Quantity = table.Column<decimal>(type: "TEXT", nullable: false),
                Unit = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LogEntries", x => x.Id);
                table.ForeignKey(
                    name: "FK_LogEntries_Foods_FoodId",
                    column: x => x.FoodId,
                    principalTable: "Foods",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_LogEntries_Logs_LogId",
                    column: x => x.LogId,
                    principalTable: "Logs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_LogEntries_FoodId",
            table: "LogEntries",
            column: "FoodId");

        migrationBuilder.CreateIndex(
            name: "IX_LogEntries_LogId",
            table: "LogEntries",
            column: "LogId");

        migrationBuilder.CreateIndex(
            name: "IX_Logs_Date_Type",
            table: "Logs",
            columns: new[] { "Date", "Type" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "LogEntries");

        migrationBuilder.DropTable(
            name: "Logs");

        migrationBuilder.DropColumn(
            name: "ServingQuantity",
            table: "Foods");

        migrationBuilder.DropColumn(
            name: "ServingUnit",
            table: "Foods");
    }
}
