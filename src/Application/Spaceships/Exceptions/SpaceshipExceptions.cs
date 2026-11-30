using Domain.Fleets;
using Domain.Spaceships;

namespace Application.Spaceships.Exceptions;

public abstract class SpaceshipException(SpaceshipId spaceshipId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public SpaceshipId SpaceshipId { get; } = spaceshipId;
}

public class SpaceshipAlreadyExistsException(SpaceshipId spaceshipId)
    : SpaceshipException(spaceshipId, $"Spaceship with the same title already exists under id {spaceshipId}");

public class SpaceshipNotFoundException(SpaceshipId spaceshipId)
    : SpaceshipException(spaceshipId, $"Spaceship not found under id {spaceshipId}");

public class FleetsNotFoundException(SpaceshipId spaceshipId, IReadOnlyList<FleetId> missingFleetIds)
    : SpaceshipException(spaceshipId, $"Fleets not found: {string.Join(", ", missingFleetIds)}")
{
    public IReadOnlyList<FleetId> MissingFleetIds { get; } = missingFleetIds;
}

public class SpaceshipUnhandledException(SpaceshipId spaceshipId, Exception? innerException = null)
    : SpaceshipException(spaceshipId, $"Unhandled exception under spaceship id {spaceshipId}", innerException);
