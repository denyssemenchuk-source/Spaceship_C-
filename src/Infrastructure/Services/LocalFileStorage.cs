using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

/// <summary>Stores files on the local disk below <see cref="FileStorageSettings.RootPath"/>.</summary>
public class LocalFileStorage(IOptions<FileStorageSettings> options) : IFileStorage
{
    public async Task SaveAsync(string path, Stream content, CancellationToken cancellationToken)
    {
        var root = Path.GetFullPath(options.Value.RootPath);
        var fullPath = Path.GetFullPath(Path.Combine(root, path));

        if (!fullPath.StartsWith(root, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Path escapes the file storage root.");
        }

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file, cancellationToken);
    }
}
