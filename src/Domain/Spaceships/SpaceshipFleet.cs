using Domain.Fleets;

namespace Domain.Spaceships;

/// <summary>Link entity: join table between Spaceship and Fleet (composite key, no surrogate id).</summary>
public class SpaceshipFleet
{
    public FleetId FleetId { get; private set; } = FleetId.Empty();
    public SpaceshipId SpaceshipId { get; private set; } = SpaceshipId.Empty();

    public Fleet? Fleet { get; private set; }
    public Spaceship? Spaceship { get; private set; }

    private SpaceshipFleet()
    {
    }

    internal static SpaceshipFleet New(Spaceship spaceship, Fleet fleet) => new()
    {
        SpaceshipId = spaceship.Id,
        FleetId = fleet.Id,
        Spaceship = spaceship,
        Fleet = fleet
    };
}
