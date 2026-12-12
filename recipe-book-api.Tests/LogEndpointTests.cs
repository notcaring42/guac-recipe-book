using System.Net;
using System.Net.Http.Json;
using recipe_book_api.Dtos;
using recipe_book_api.Models;

namespace recipe_book_api.Tests;

public sealed class LogEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // Only one log may exist per date and type, so each test takes its own date.
    private static int _nextDay;
    private readonly DateOnly _date = new DateOnly(2026, 1, 1).AddDays(Interlocked.Increment(ref _nextDay));

    [Theory]
    [InlineData("GET", "/logs/1")]
    [InlineData("DELETE", "/logs/1")]
    [InlineData("GET", "/logs/1/entries/1")]
    [InlineData("DELETE", "/logs/1/entries/1")]
    public async Task Endpoints_RequireLogin(string method, string path)
    {
        var response = await factory.CreateClient().SendAsync(new HttpRequestMessage(new HttpMethod(method), path));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task DuplicateDateAndType_Returns409()
    {
        var client = await LoginAsync();
        await CreateLogAsync(client, LogType.Lunch);

        var duplicate = await client.PostAsJsonAsync("/logs", new CreateLogRequest(_date, LogType.Lunch));
        var otherType = await client.PostAsJsonAsync("/logs", new CreateLogRequest(_date, LogType.Dinner));

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, otherType.StatusCode);
    }

    [Fact]
    public async Task CreateLog_WithMissingFields_Returns400()
    {
        var client = await LoginAsync();

        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/logs", new { })).StatusCode);
    }

    [Fact]
    public async Task GetLog_TotalsCaloriesAcrossUnits()
    {
        var client = await LoginAsync();
        var banana = await CreateFoodAsync(client, "Banana", 105, 1, Unit.Each);
        var powder = await CreateFoodAsync(client, "Protein Powder", 120, 30, Unit.Gram);
        var milk = await CreateFoodAsync(client, "Milk", 150, 1, Unit.Cup);
        var log = await CreateLogAsync(client, LogType.Snacks);

        await AddEntryAsync(client, log.Id, banana.Id, 2, Unit.Each, HttpStatusCode.Created);
        await AddEntryAsync(client, log.Id, powder.Id, 0.1m, Unit.Kilogram, HttpStatusCode.Created);
        await AddEntryAsync(client, log.Id, milk.Id, 8, Unit.FluidOunce, HttpStatusCode.Created);

        var fetched = await client.GetFromJsonAsync<LogResponse>($"/logs/{log.Id}");

        Assert.Equal([210m, 400m, 150m], fetched!.Entries.Select(e => e.Calories));
        Assert.Equal(760m, fetched.TotalCalories);
    }

    [Fact]
    public async Task AddEntry_ToMissingLog_Returns404()
    {
        var client = await LoginAsync();
        var food = await CreateFoodAsync(client, "Banana", 105, 1, Unit.Each);

        await AddEntryAsync(client, 999999, food.Id, 1, Unit.Each, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task AddEntry_WithInvalidInput_Returns400()
    {
        var client = await LoginAsync();
        var food = await CreateFoodAsync(client, "Banana", 105, 1, Unit.Each);
        var log = await CreateLogAsync(client, LogType.Snacks);

        await AddEntryAsync(client, log.Id, 999999, 1, Unit.Each, HttpStatusCode.BadRequest);
        await AddEntryAsync(client, log.Id, food.Id, 0, Unit.Each, HttpStatusCode.BadRequest);
        await AddEntryAsync(client, log.Id, food.Id, 100, Unit.Gram, HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteFood_InUse_Returns409UntilLogIsDeleted()
    {
        var client = await LoginAsync();
        var food = await CreateFoodAsync(client, "Banana", 105, 1, Unit.Each);
        var log = await CreateLogAsync(client, LogType.Snacks);
        await AddEntryAsync(client, log.Id, food.Id, 1, Unit.Each, HttpStatusCode.Created);

        Assert.Equal(HttpStatusCode.Conflict, (await client.DeleteAsync($"/foods/{food.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/logs/{log.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/foods/{food.Id}")).StatusCode);
    }

    private async Task<HttpClient> LoginAsync()
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/auth/login", new LoginRequest("admin", ApiFactory.AdminPassword));
        response.EnsureSuccessStatusCode();
        return client;
    }

    private async Task<LogResponse> CreateLogAsync(HttpClient client, LogType type)
    {
        var response = await client.PostAsJsonAsync("/logs", new CreateLogRequest(_date, type));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<LogResponse>())!;
    }

    private static async Task<FoodResponse> CreateFoodAsync(
        HttpClient client, string name, int calories, decimal servingQuantity, Unit servingUnit)
    {
        var response = await client.PostAsJsonAsync(
            "/foods", new CreateFoodRequest(name, calories, servingQuantity, servingUnit));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<FoodResponse>())!;
    }

    private static async Task AddEntryAsync(
        HttpClient client, int logId, int foodId, decimal quantity, Unit unit, HttpStatusCode expected)
    {
        var response = await client.PostAsJsonAsync(
            $"/logs/{logId}/entries", new CreateLogEntryRequest(foodId, quantity, unit));
        Assert.Equal(expected, response.StatusCode);
    }
}
