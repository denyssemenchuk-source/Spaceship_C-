namespace Application.Common.Interfaces.Services;

/// <summary>External file storage used for attachment uploads.</summary>
public interface IFileStorage
{
    /// <param name="path">Relative path in the form {spaceshipId}/{attachmentId}{extension}.</param>
    Task SaveAsync(string path, Stream content, CancellationToken cancellationToken);
}
