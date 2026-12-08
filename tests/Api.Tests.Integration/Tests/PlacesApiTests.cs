using System.Net;
using System.Net.Http.Json;
using Application.DTOs;
using Domain.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Tests.Common.Factories;
using Xunit;

namespace Api.Tests.Integration.Tests;

public sealed class PlacesApiTests : IAsyncLifetime
{
    private readonly string _testDbPath;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public PlacesApiTests()
    {
        _testDbPath = Path.Combine(Path.GetTempPath(), $"cityplaces_test_{Guid.NewGuid():N}.db");

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                var existingOptions = services.SingleOrDefault(
                    d => d.ServiceType == typeof(Infrastructure.Persistence.SqliteOptions));

                if (existingOptions is not null)
                {
                    services.Remove(existingOptions);
                }

                services.AddSingleton(new Infrastructure.Persistence.SqliteOptions
                {
                    ConnectionString = $"Data Source={_testDbPath}"
                });
            });
        });

        _client = _factory.CreateClient();
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();

        if (File.Exists(_testDbPath))
        {
            try
            {
                File.Delete(_testDbPath);
            }
            catch
            {
                // Ігноруємо, якщо файл ще утримується системою
            }
        }
    }

    [Fact]
    public async Task PostAndGetPlace_ReturnsCreatedAndPersistsInDatabase()
    {
        var request = PlaceTestFactory.CreateValidRequest(
            name: "Тестовий музей",
            category: PlaceCategory.Museum);

        var postResponse = await _client.PostAsJsonAsync("/api/places", request);

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        var created = await postResponse.Content.ReadFromJsonAsync<PlaceDto>();
        Assert.NotNull(created);
        Assert.Equal("Тестовий музей", created.Name);
        Assert.Equal(PlaceCategory.Museum, created.Category);

        var getResponse = await _client.GetAsync("/api/places");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var places = await getResponse.Content.ReadFromJsonAsync<List<PlaceDto>>();
        Assert.NotNull(places);
        Assert.Contains(places, p => p.Id == created.Id);
    }

    [Fact]
    public async Task GetById_WhenNotExists_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/api/places/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PostPlace_WithInvalidCoordinates_ReturnsBadRequest()
    {
        var invalidRequest = PlaceTestFactory.CreateValidRequest(latitude: 150);

        var response = await _client.PostAsJsonAsync("/api/places", invalidRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}