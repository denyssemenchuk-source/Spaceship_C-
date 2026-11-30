using Domain.Fleets;

namespace Domain.Spaceships;

/// <summary>Main entity: a spaceship assigned to any number of fleets.</summary>
public class Spaceship
{
    private readonly List<SpaceshipFleet> _fleets = [];
    private readonly List<Attachment> _attachments = [];

    public SpaceshipId Id { get; private set; } = SpaceshipId.Empty();
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public SpaceshipAttributes Attributes { get; private set; } = SpaceshipAttributes.Empty();

    public IReadOnlyCollection<SpaceshipFleet> Fleets => _fleets.AsReadOnly();
    public IReadOnlyCollection<Attachment> Attachments => _attachments.AsReadOnly();

    private Spaceship()
    {
    }

    public static Spaceship New(
        SpaceshipId id,
        string title,
        string description,
        SpaceshipAttributes? attributes,
        IEnumerable<Fleet> fleets)
    {
        var spaceship = new Spaceship
        {
            Id = id,
            Title = title,
            Description = description,
            Attributes = attributes ?? SpaceshipAttributes.Empty(),
            CreatedAt = DateTime.UtcNow
        };

        foreach (var fleet in fleets)
        {
            spaceship._fleets.Add(SpaceshipFleet.New(spaceship, fleet));
        }

        return spaceship;
    }

    public void UpdateDetails(string title, string description, SpaceshipAttributes? attributes)
    {
        Title = title;
        Description = description;
        Attributes = attributes ?? SpaceshipAttributes.Empty();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>Re-syncs fleet links: adds the new ones and removes the ones that are no longer assigned.</summary>
    public void SyncFleets(IReadOnlyCollection<Fleet> fleets)
    {
        var desired = fleets.ToDictionary(x => x.Id);

        _fleets.RemoveAll(link => !desired.ContainsKey(link.FleetId));

        var existing = _fleets.Select(link => link.FleetId).ToHashSet();
        foreach (var fleet in desired.Values.Where(fleet => !existing.Contains(fleet.Id)))
        {
            _fleets.Add(SpaceshipFleet.New(this, fleet));
        }

        UpdatedAt = DateTime.UtcNow;
    }
}
