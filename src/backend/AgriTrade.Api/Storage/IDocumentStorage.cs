namespace AgriTrade.Api.Storage;

public interface IDocumentStorage
{
    Task<string> SaveAsync(Stream content, string originalFileName, string mimeType, Guid organizationId, CancellationToken cancellationToken);
    Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken);
    Task DeleteAsync(string storageKey, CancellationToken cancellationToken);
}
