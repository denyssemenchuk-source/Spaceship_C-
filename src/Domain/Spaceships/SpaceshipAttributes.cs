namespace Domain.Spaceships;

/// <summary>Attributes value object: technical specification owned by a spaceship (stored as jsonb).</summary>
public class SpaceshipAttributes
{
    public int? MaxSpeedKmh { get; private set; }
    public int? CrewCapacity { get; private set; }
    public string? FuelType { get; private set; }
    public string? Manufacturer { get; private set; }

    private SpaceshipAttributes()
    {
    }

    public static SpaceshipAttributes Empty() => new();

    public static SpaceshipAttributes New(int? maxSpeedKmh, int? crewCapacity, string? fuelType, string? manufacturer) => new()
    {
        MaxSpeedKmh = maxSpeedKmh,
        CrewCapacity = crewCapacity,
        FuelType = fuelType,
        Manufacturer = manufacturer
    };
}
