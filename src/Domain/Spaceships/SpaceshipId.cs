namespace Domain.Spaceships;

public record SpaceshipId(Guid Value)
{
    public static SpaceshipId Empty() => new(Guid.Empty);
    public static SpaceshipId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
