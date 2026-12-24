namespace DataAccessLayer.Models;

/// <summary>
/// Pagination options for a vehicle's activity feed.
/// </summary>
public class VehicleActivityFeedFilterDTO
{
    /// <summary>
    /// Page number (1-based).
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Number of items per page.
    /// </summary>
    public int PageSize { get; set; } = 20;
}
