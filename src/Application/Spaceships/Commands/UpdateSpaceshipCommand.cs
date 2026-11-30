using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Spaceships.Exceptions;
using Domain.Fleets;
using Domain.Spaceships;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Spaceships.Commands;

public record UpdateSpaceshipCommand : IRequest<Either<SpaceshipException, Spaceship>>
{
    public required Guid SpaceshipId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<Guid> FleetIds { get; init; }
    public SpaceshipAttributes? Attributes { get; init; }
}

public class UpdateSpaceshipCommandHandler(
    ISpaceshipRepository spaceships,
    IFleetRepository fleets,
    ITransactionManager transactions)
    : IRequestHandler<UpdateSpaceshipCommand, Either<SpaceshipException, Spaceship>>
{
    public async Task<Either<SpaceshipException, Spaceship>> Handle(UpdateSpaceshipCommand request, CancellationToken cancellationToken)
    {
        var spaceshipId = new SpaceshipId(request.SpaceshipId);

        try
        {
            // Commits on Right, rolls back on Left or on an exception.
            return await transactions.ExecuteAsync(() => Run(request, spaceshipId, cancellationToken), cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new SpaceshipUnhandledException(spaceshipId, exception);
        }
    }

    private async Task<Either<SpaceshipException, Spaceship>> Run(
        UpdateSpaceshipCommand request,
        SpaceshipId spaceshipId,
        CancellationToken cancellationToken)
    {
        var existing = await spaceships.GetById(spaceshipId, cancellationToken);

        return await existing.Match(
            spaceship => CheckDuplicates(spaceship.Id, request.Title, cancellationToken)
                .BindAsync(_ => fleets.ResolveFleets(spaceship.Id, request.FleetIds, cancellationToken))
                .BindAsync(resolved => UpdateEntity(spaceship, request, resolved, cancellationToken)),
            () => Task.FromResult<Either<SpaceshipException, Spaceship>>(new SpaceshipNotFoundException(spaceshipId)));
    }

    private async Task<Either<SpaceshipException, Unit>> CheckDuplicates(
        SpaceshipId currentId,
        string title,
        CancellationToken cancellationToken)
    {
        var other = await spaceships.GetByTitle(title, cancellationToken);

        return other.Match<Either<SpaceshipException, Unit>>(
            spaceship => spaceship.Id == currentId ? Unit.Default : new SpaceshipAlreadyExistsException(spaceship.Id),
            () => Unit.Default);
    }

    private async Task<Either<SpaceshipException, Spaceship>> UpdateEntity(
        Spaceship spaceship,
        UpdateSpaceshipCommand request,
        IReadOnlyList<Fleet> resolvedFleets,
        CancellationToken cancellationToken)
    {
        spaceship.UpdateDetails(request.Title, request.Description, request.Attributes);
        spaceship.SyncFleets(resolvedFleets);
        return await spaceships.Update(spaceship, cancellationToken);
    }
}
