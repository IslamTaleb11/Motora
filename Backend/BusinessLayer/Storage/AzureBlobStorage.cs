using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BusinessLayer.Storage;

/// <summary>
/// Azure Blob Storage implementation. The container stays private; callers only ever
/// receive time-limited read-only SAS URLs.
/// </summary>
public class AzureBlobStorage : IBlobStorage
{
    private readonly AzureBlobOptions _options;
    private readonly ILogger<AzureBlobStorage> _logger;
    private readonly BlobContainerClient? _container;
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private bool _containerReady;

    public AzureBlobStorage(IOptions<AzureBlobOptions> options, ILogger<AzureBlobStorage> logger)
    {
        _options = options.Value;
        _logger = logger;

        if (!_options.IsConfigured) return;

        try
        {
            _container = new BlobContainerClient(_options.ConnectionString, _options.ContainerName);
        }
        catch (Exception ex)
        {
            // A bad connection string must not take the whole API down: uploads
            // report "not configured" and the rest of the app keeps working.
            _logger.LogError(ex, "Invalid Azure Blob storage configuration");
        }
    }

    public bool IsConfigured => _options.IsConfigured && _container != null;

    public async Task<string> UploadAsync(Stream content, string contentType, string blobName,
        CancellationToken cancellationToken = default)
    {
        var container = await GetContainerAsync(cancellationToken);
        var blob = container.GetBlobClient(blobName);

        var uploadOptions = new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
        };

        await blob.UploadAsync(content, uploadOptions, cancellationToken);
        return blobName;
    }

    public async Task DeleteAsync(string blobName, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(blobName)) return;

        try
        {
            var container = await GetContainerAsync(cancellationToken);
            await container.GetBlobClient(blobName)
                .DeleteIfExistsAsync(DeleteSnapshotsOption.IncludeSnapshots, cancellationToken: cancellationToken);
        }
        catch (Exception ex)
        {
            // Deleting the database row matters more than the blob; log and move on.
            _logger.LogWarning(ex, "Failed to delete blob {BlobName}", blobName);
        }
    }

    public async Task<string?> GetReadUrlAsync(string blobName)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(blobName)) return null;

        if (!blobName.StartsWith("http", StringComparison.OrdinalIgnoreCase))
        {
            var container = await GetContainerAsync(CancellationToken.None);
            var blob = container.GetBlobClient(blobName);

            var sas = new BlobSasBuilder
            {
                BlobContainerName = _options.ContainerName,
                BlobName = blobName,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(Math.Clamp(_options.SasExpiryMinutes, 5, 1440))
            };
            sas.SetPermissions(BlobSasPermissions.Read);

            return blob.GenerateSasUri(sas).ToString();
        }

        // Already a URL (e.g. a row written before the container was private).
        return blobName;
    }

    private async Task<BlobContainerClient> GetContainerAsync(CancellationToken cancellationToken)
    {
        if (!IsConfigured || _container is null)
        {
            throw new InvalidOperationException(
                "Azure Blob storage is not configured. Set Storage:Azure:ConnectionString and Storage:Azure:ContainerName.");
        }

        if (_containerReady) return _container;

        await _initLock.WaitAsync(cancellationToken);
        try
        {
            if (!_containerReady)
            {
                await _container.CreateIfNotExistsAsync(PublicAccessType.None, cancellationToken: cancellationToken);
                _containerReady = true;
            }
        }
        finally
        {
            _initLock.Release();
        }

        return _container;
    }
}
