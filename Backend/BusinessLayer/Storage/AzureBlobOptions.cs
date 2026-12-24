namespace BusinessLayer.Storage;

public class AzureBlobOptions
{
    public const string SectionName = "Storage:Azure";

    /// <summary>Azure Storage connection string (account key based, so SAS URLs can be generated).</summary>
    public string? ConnectionString { get; set; }

    /// <summary>Private container that holds the damage photos.</summary>
    public string? ContainerName { get; set; }

    /// <summary>Lifetime of the read-only SAS URL handed to the frontend, in minutes.</summary>
    public int SasExpiryMinutes { get; set; } = 120;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ConnectionString) && !string.IsNullOrWhiteSpace(ContainerName);
}
