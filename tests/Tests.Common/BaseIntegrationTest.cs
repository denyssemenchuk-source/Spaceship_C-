using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tests.Common.TestDoubles;
using Xunit;

namespace Tests.Common;

/// <summary>
/// Base class for integration tests: a ready-to-use <see cref="HttpClient"/> and
/// <see cref="ApplicationDbContext"/> for arranging data and asserting on it.
/// Derived classes seed in <see cref="InitializeAsync"/> and clean up in <see cref="DisposeAsync"/>.
/// </summary>
public abstract class BaseIntegrationTest : IAsyncLifetime
{
    private readonly IServiceScope _scope;

    protected ApplicationDbContext Context { get; }
    protected HttpClient Client { get; }
    protected InMemoryNotificationService Notifications { get; }
    protected InMemoryFileStorage FileStorage { get; }

    protected BaseIntegrationTest(IntegrationTestWebFactory factory)
    {
        _scope = factory.Services.CreateScope();

        Context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Notifications = factory.Services.GetRequiredService<InMemoryNotificationService>();
        FileStorage = factory.Services.GetRequiredService<InMemoryFileStorage>();
        Client = factory.CreateClient();
    }

    public virtual Task InitializeAsync()
    {
        Notifications.Clear();
        FileStorage.Clear();
        return Task.CompletedTask;
    }

    public virtual async Task DisposeAsync()
    {
        await ClearDatabaseAsync();

        Client.Dispose();
        _scope.Dispose();
    }

    /// <summary>Removes all rows (children first, because Link -> Group is restricted).</summary>
    protected async Task ClearDatabaseAsync()
    {
        Context.ChangeTracker.Clear();

        await Context.Attachments.ExecuteDeleteAsync();
        await Context.SpaceshipFleets.ExecuteDeleteAsync();
        await Context.Spaceships.ExecuteDeleteAsync();
        await Context.Fleets.ExecuteDeleteAsync();
    }
}
