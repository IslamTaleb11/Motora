namespace BusinessLayer.Storage;

/// <summary>
/// Abstraction over the blob provider so the API/services never talk to Azure directly.
/// </summary>
public interface IBlobStorage
{
    bool IsConfigured { get; }

    /// <summary>Uploads a stream and returns the blob key that should be persisted.</summary>
    Task<string> UploadAsync(Stream content, string contentType, string blobName, CancellationToken cancellationToken = default);

    Task DeleteAsync(string blobName, CancellationToken cancellationToken = default);

    /// <summary>Returns a short-lived read URL for a private blob, or null when it cannot be resolved.</summary>
    Task<string?> GetReadUrlAsync(string blobName);
}
