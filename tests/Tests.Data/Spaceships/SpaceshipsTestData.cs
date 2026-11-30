using Api.Dtos;
using Domain.Fleets;
using Domain.Spaceships;

namespace Tests.Data.Spaceships;

public static class SpaceshipsTestData
{
    public static SpaceshipAttributes DefaultAttributes() => SpaceshipAttributes.New(300_000, 430, "Dilithium", "Utopia Planitia");

    public static Spaceship Enterprise(params Fleet[] fleets) => Spaceship.New(
        SpaceshipId.New(),
        "NCC-1701",
        "Flagship explorer of the fleet",
        DefaultAttributes(),
        fleets);

    public static Spaceship Voyager(params Fleet[] fleets) => Spaceship.New(
        SpaceshipId.New(),
        "NCC-74656",
        "Long range science vessel",
        SpaceshipAttributes.Empty(),
        fleets);

    public static CreateSpaceshipDto CreateSpaceshipRequest(
        IEnumerable<Guid> fleetIds,
        string title = "NCC-1031",
        string description = "Discovery research ship",
        SpaceshipAttributesDto? attributes = null) => new(
        title,
        description,
        fleetIds.ToList(),
        attributes ?? new SpaceshipAttributesDto(120_000, 136, "Spore drive", "Starfleet Yards"));

    public static UpdateSpaceshipDto UpdateSpaceshipRequest(
        Guid id,
        IEnumerable<Guid> fleetIds,
        string title = "NCC-1701-A",
        string description = "Refit flagship explorer",
        SpaceshipAttributesDto? attributes = null) => new(
        id,
        title,
        description,
        fleetIds.ToList(),
        attributes ?? new SpaceshipAttributesDto(400_000, 500, "Dilithium", null));
}
