using System.Collections.Concurrent;
using Application.Common.Interfaces.Services;
using Domain.Spaceships;

namespace Tests.Common.TestDoubles;

/// <summary>In-memory test double that records every notification instead of sending it.</summary>
public class InMemoryNotificationService : INotificationService
{
    private readonly ConcurrentQueue<SpaceshipId> _sent = new();

    public IReadOnlyCollection<SpaceshipId> SentForSpaceships => _sent.ToArray();

    public Task NotifySpaceshipCreatedAsync(Spaceship spaceship, CancellationToken cancellationToken)
    {
        _sent.Enqueue(spaceship.Id);
        return Task.CompletedTask;
    }

    public void Clear() => _sent.Clear();
}
