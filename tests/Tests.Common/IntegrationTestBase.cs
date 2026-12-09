using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Tests.Common.TestDoubles;
using Tests.Common.Infrastructure;

namespace Tests.Common;

public abstract class IntegrationTestBase : IDisposable
{
    private readonly IServiceScope _scope;

    protected IntegrationTestBase(CityPlacesWebApplicationFactory factory)
    {
        Client = factory.CreateClient();
        _scope = factory.Services.CreateScope();
        DbContext = _scope.ServiceProvider.GetRequiredService<CityPlacesDbContext>();
        EmailSendingService = factory.EmailSendingService;
    }

    protected HttpClient Client { get; }
    protected CityPlacesDbContext DbContext { get; }
    protected InMemoryEmailSendingService EmailSendingService { get; }

    public void Dispose()
    {
        _scope.Dispose();
        Client.Dispose();
        GC.SuppressFinalize(this);
    }
}
