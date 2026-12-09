using System.Net;
using System.Net.Http.Json;
using Application.Abstractions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;
using Xunit;

namespace Api.Tests.Integration.Tests;

public sealed class PlacesApiTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgresContainer = new PostgreSqlBuilder("postgres:17")
        .WithDatabase("cityplaces_test")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    private WebApplicationFactory<Program> _factory = default!;
    private HttpClient _client = default!;

    public async Task InitializeAsync()
    {
        await _postgresContainer.StartAsync();

        var connectionString = _postgresContainer.GetConnectionString();

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureAppConfiguration((_, configBuilder) =>
            {
                var overrides = new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = connectionString
                };
                configBuilder.AddInMemoryCollection(overrides);
            });

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<CityPlacesDbContext>>();
                services.RemoveAll<CityPlacesDbContext>();

                services.AddDbContext<CityPlacesDbContext>(options =>
                    options
                        .UseNpgsql(connectionString)
                        .UseSnakeCaseNamingConvention());
            });
        });

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CityPlacesDbContext>();
        await dbContext.Database.MigrateAsync();

        _client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        await _postgresContainer.DisposeAsync();
    }

    [Fact]
    public async Task PostAndGetPlace_ReturnsCreatedAndPersistsInPostgreSql()
    {
        var categoryResponse = await _client.PostAsJsonAsync(
            "/api/categories",
            new { name = "Музеї та історія" });

        Assert.Equal(HttpStatusCode.Created, categoryResponse.StatusCode);
        var createdCategory = await categoryResponse.Content.ReadFromJsonAsync<CategoryReadModel>();
        Assert.NotNull(createdCategory);

        var createPayload = new
        {
            title = "Тестовий музей",
            description = "Сучасна експозиція в історичному центрі",
            categoryIds = new[] { createdCategory.Id },
            attributes = new
            {
                district = "Центр",
                openingHours = "10:00 - 18:00",
                websiteUrl = "https://example.org",
                address = "вул. Музейна, 1"
            }
        };

        var postResponse = await _client.PostAsJsonAsync("/api/places", createPayload);

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var createdPlace = await postResponse.Content.ReadFromJsonAsync<PlaceDetailReadModel>();
        Assert.NotNull(createdPlace);
        Assert.Equal("Тестовий музей", createdPlace.Title);
        Assert.Single(createdPlace.Categories);

        var getResponse = await _client.GetAsync("/api/places");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var places = await getResponse.Content.ReadFromJsonAsync<List<PlaceListItemReadModel>>();
        Assert.NotNull(places);
        Assert.Contains(places, p => p.Id == createdPlace.Id);
    }

    [Fact]
    public async Task GetById_WhenNotExists_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/api/places/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostPlace_WithInvalidTitle_ReturnsBadRequest()
    {
        var invalidPayload = new
        {
            title = "A",
            description = "Короткий валідний опис локації",
            categoryIds = new[] { Guid.NewGuid() },
            attributes = new
            {
                district = "Центр",
                openingHours = "09:00 - 17:00",
                websiteUrl = (string?)null,
                address = "вул. Тестова, 2"
            }
        };

        var response = await _client.PostAsJsonAsync("/api/places", invalidPayload);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}