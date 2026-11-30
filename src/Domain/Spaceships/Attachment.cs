namespace Domain.Spaceships;

/// <summary>Attachment entity: an image uploaded for a spaceship.</summary>
public class Attachment
{
    public AttachmentId Id { get; private set; } = AttachmentId.Empty();
    public string OriginalName { get; private set; } = string.Empty;
    public SpaceshipId SpaceshipId { get; private set; } = SpaceshipId.Empty();
    public DateTime CreatedAt { get; private set; }

    public Spaceship? Spaceship { get; private set; }

    private Attachment()
    {
    }

    public static Attachment New(AttachmentId id, SpaceshipId spaceshipId, string originalName) => new()
    {
        Id = id,
        SpaceshipId = spaceshipId,
        OriginalName = originalName,
        CreatedAt = DateTime.UtcNow
    };

    /// <summary>Storage path in the form {spaceshipId}/{attachmentId}{extension}.</summary>
    public string StoragePath => $"{SpaceshipId.Value}/{Id.Value}{Path.GetExtension(OriginalName)}";
}
