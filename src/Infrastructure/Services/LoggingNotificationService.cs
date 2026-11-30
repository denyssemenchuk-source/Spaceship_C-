using Application.Common.Interfaces.Services;
using Domain.Spaceships;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

/// <summary>Stub notification service: only logs the notification.</summary>
public class LoggingNotificationService(ILogger<LoggingNotificationService> logger) : INotificationService
{
    public Task NotifySpaceshipCreatedAsync(Spaceship spaceship, CancellationToken cancellationToken)
    {
        logger.LogInformation("Notification: spaceship '{Title}' ({SpaceshipId}) was created", spaceship.Title, spaceship.Id);
        return Task.CompletedTask;
    }
}
