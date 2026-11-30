using Application.Common.Interfaces.Repositories;
using Application.Spaceships.Exceptions;
using Domain.Fleets;
using Domain.Spaceships;
using LanguageExt;

namespace Application.Spaceships;

internal static class FleetResolver
{
    /// <summary>
    /// Loads the requested fleets. Returns Left(FleetsNotFound) naming every missing id.
    /// </summary>
    public static async Task<Either<SpaceshipException, IReadOnlyList<Fleet>>> ResolveFleets(
        this IFleetRepository repository,
        SpaceshipId spaceshipId,
        IEnumerable<Guid> requestedIds,
        CancellationToken cancellationToken)
    {
        var fleetIds = requestedIds.Distinct().Select(x => new FleetId(x)).ToList();
        var found = await repository.GetByIds(fleetIds, cancellationToken);
        var missing = fleetIds.Except(found.Select(x => x.Id)).ToList();

        if (missing.Count > 0)
        {
            return new FleetsNotFoundException(spaceshipId, missing);
        }

        return Either<SpaceshipException, IReadOnlyList<Fleet>>.Right(found);
    }
}
