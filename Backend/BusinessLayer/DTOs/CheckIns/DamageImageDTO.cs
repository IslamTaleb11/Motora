namespace BusinessLayer.DTOs.CheckIns;

public class DamageImageDTO
{
    public int Id { get; set; }

    /// <summary>Time-limited read URL. Null when the storage provider is not configured.</summary>
    public string? Url { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }
}
