using Application.Common.Interfaces.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;
using Tests.Common.TestDoubles;
using Xunit;

namespace Tests.Common;

/// <summary>
/// Starts a real PostgreSQL container (Testcontainers), points the application at it
/// and swaps external services for in-memory test doubles.
/// </summary>
public class IntegrationTestWebFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:17-alpine")
        .WithDatabase("test-spaceships-db")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<INotificationService>();
            services.AddSingleton<InMemoryNotificationService>();
            services.AddSingleton<INotificationService>(provider => provider.GetRequiredService<InMemoryNotificationService>());

            services.RemoveAll<IFileStorage>();
            services.AddSingleton<InMemoryFileStorage>();
            services.AddSingleton<IFileStorage>(provider => provider.GetRequiredService<InMemoryFileStorage>());
        });
    }

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        // Environment variables have a higher priority than appsettings.*.json and are
        // read when the host is built (lazily, on first use of the factory).
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", _dbContainer.GetConnectionString());
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _dbContainer.DisposeAsync();
    }
}
