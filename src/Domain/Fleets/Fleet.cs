namespace Domain.Fleets;

/// <summary>Group entity: a fleet that spaceships can be assigned to.</summary>
public class Fleet
{
    public FleetId Id { get; private set; } = FleetId.Empty();
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private Fleet()
    {
    }

    public static Fleet New(FleetId id, string name) => new()
    {
        Id = id,
        Name = name,
        CreatedAt = DateTime.UtcNow
    };
}
