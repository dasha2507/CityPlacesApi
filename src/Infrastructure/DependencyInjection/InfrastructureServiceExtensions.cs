using Application.Abstractions;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

        services.AddDbContext<CityPlacesDbContext>(options =>
            options
                .UseNpgsql(connectionString)
                .UseSnakeCaseNamingConvention());

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICategoryQueries, CategoryQueries>();
        services.AddScoped<IPlaceRepository, PlaceRepository>();
        services.AddScoped<IPlaceQueries, PlaceQueries>();

        services.AddScoped<IEmailSendingService, LoggingEmailSendingService>();

        var fileStorageOptions = new FileStorageOptions();
        configuration.GetSection(FileStorageOptions.SectionName).Bind(fileStorageOptions);
        services.AddSingleton(fileStorageOptions);
        services.AddSingleton<IFileStorage>(_ => new LocalFileStorage(fileStorageOptions.RootPath));

        return services;
    }
}