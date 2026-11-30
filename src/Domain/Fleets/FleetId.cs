namespace Domain.Fleets;

public record FleetId(Guid Value)
{
    public static FleetId Empty() => new(Guid.Empty);
    public static FleetId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
