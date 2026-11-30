using System.Collections.Concurrent;
using Application.Common.Interfaces.Services;

namespace Tests.Common.TestDoubles;

/// <summary>In-memory file storage test double: keeps uploaded files in memory instead of writing to disk.</summary>
public class InMemoryFileStorage : IFileStorage
{
    private readonly ConcurrentDictionary<string, byte[]> _files = new();

    public IReadOnlyDictionary<string, byte[]> Files => _files;

    public async Task SaveAsync(string path, Stream content, CancellationToken cancellationToken)
    {
        using var memory = new MemoryStream();
        await content.CopyToAsync(memory, cancellationToken);
        _files[path] = memory.ToArray();
    }

    public void Clear() => _files.Clear();
}
