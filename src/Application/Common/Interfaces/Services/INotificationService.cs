using Domain.Spaceships;

namespace Application.Common.Interfaces.Services;

/// <summary>External notification service, called after a spaceship is created.</summary>
public interface INotificationService
{
    Task NotifySpaceshipCreatedAsync(Spaceship spaceship, CancellationToken cancellationToken);
}
