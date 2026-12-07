using Application.Interfaces;
using Application.Services;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton(new SqliteOptions { ConnectionString = connectionString });
        services.AddScoped<IPlaceRepository, SqlitePlaceRepository>();
        services.AddScoped<IPlaceService, PlaceService>();

        return services;
    }
}