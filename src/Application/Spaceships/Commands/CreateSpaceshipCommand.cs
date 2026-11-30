using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Application.Spaceships.Exceptions;
using Domain.Fleets;
using Domain.Spaceships;
using LanguageExt;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Application.Spaceships.Commands;

public record CreateSpaceshipCommand : IRequest<Either<SpaceshipException, Spaceship>>
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> FleetIds { get; init; }
    public SpaceshipAttributes? Attributes { get; init; }
}

public class CreateSpaceshipCommandHandler(
    ISpaceshipRepository spaceships,
    IFleetRepository fleets,
    INotificationService notifications,
    ILogger<CreateSpaceshipCommandHandler> logger)
    : IRequestHandler<CreateSpaceshipCommand, Either<SpaceshipException, Spaceship>>
{
    public async Task<Either<SpaceshipException, Spaceship>> Handle(CreateSpaceshipCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var existing = await spaceships.GetByTitle(request.Title, cancellationToken);

            var result = await existing.Match(
                spaceship => Task.FromResult<Either<SpaceshipException, Spaceship>>(new SpaceshipAlreadyExistsException(spaceship.Id)),
                () => fleets.ResolveFleets(SpaceshipId.Empty(), request.FleetIds, cancellationToken)
                    .BindAsync(resolved => CreateEntity(request, resolved, cancellationToken)));

            await result.Match(
                spaceship => NotifyCreated(spaceship, cancellationToken),
                _ => Task.CompletedTask);

            return result;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new SpaceshipUnhandledException(SpaceshipId.Empty(), exception);
        }
    }

    private async Task<Either<SpaceshipException, Spaceship>> CreateEntity(
        CreateSpaceshipCommand request,
        IReadOnlyList<Fleet> resolvedFleets,
        CancellationToken cancellationToken)
    {
        var spaceship = Spaceship.New(SpaceshipId.New(), request.Title, request.Description, request.Attributes, resolvedFleets);
        return await spaceships.Add(spaceship, cancellationToken);
    }

    // The spaceship is already persisted at this point, so a failing notification must not fail the request.
    private async Task NotifyCreated(Spaceship spaceship, CancellationToken cancellationToken)
    {
        try
        {
            await notifications.NotifySpaceshipCreatedAsync(spaceship, cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            logger.LogError(exception, "Failed to send notification for spaceship {SpaceshipId}", spaceship.Id);
        }
    }
}
