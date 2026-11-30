using Domain.Fleets;

namespace Application.Fleets.Exceptions;

public abstract class FleetException(FleetId fleetId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public FleetId FleetId { get; } = fleetId;
}

public class FleetAlreadyExistsException(FleetId fleetId)
    : FleetException(fleetId, $"Fleet with the same name already exists under id {fleetId}");

public class FleetNotFoundException(FleetId fleetId)
    : FleetException(fleetId, $"Fleet not found under id {fleetId}");

public class FleetUnhandledException(FleetId fleetId, Exception? innerException = null)
    : FleetException(fleetId, $"Unhandled exception under fleet id {fleetId}", innerException);
