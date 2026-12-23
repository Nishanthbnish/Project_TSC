using Microsoft.AspNetCore.Hosting;

namespace AgriTrade.Api.Storage;

public sealed class LocalDocumentStorage(IHostEnvironment environment) : IDocumentStorage
{
    private readonly string root = Path.Combine(environment.ContentRootPath, ".local-document-storage");

    public async Task<string> SaveAsync(Stream content, string originalFileName, string mimeType, Guid organizationId, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(root);
        var organizationDirectory = Path.Combine(root, organizationId.ToString("D"));
        Directory.CreateDirectory(organizationDirectory);

        var storageKey = $"{Guid.CreateVersion7():D}.bin";
        var target = Path.Combine(organizationDirectory, storageKey);
        await using var output = new FileStream(target, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(output, cancellationToken);
        return $"{organizationId:D}/{storageKey}";
    }

    public Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken)
    {
        var parts = storageKey.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || parts.Any(part => part.Contains("..", StringComparison.Ordinal)))
        {
            return Task.FromResult<Stream?>(null);
        }

        var target = Path.Combine(root, parts[0], parts[1]);
        if (!File.Exists(target)) return Task.FromResult<Stream?>(null);
        return Task.FromResult<Stream?>(new FileStream(target, FileMode.Open, FileAccess.Read, FileShare.Read));
    }

    public Task DeleteAsync(string storageKey, CancellationToken cancellationToken)
    {
        var stream = OpenReadAsync(storageKey, cancellationToken).GetAwaiter().GetResult() as FileStream;
        stream?.Dispose();

        var parts = storageKey.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 2)
        {
            var target = Path.Combine(root, parts[0], parts[1]);
            if (File.Exists(target)) File.Delete(target);
        }
        return Task.CompletedTask;
    }
}
