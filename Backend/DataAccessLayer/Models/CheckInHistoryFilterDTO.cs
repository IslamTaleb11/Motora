namespace DataAccessLayer.Models;

/// <summary>
/// Filter and pagination for check-in history.
/// </summary>
public class CheckInHistoryFilterDTO
{
    /// <summary>
    /// Page number (1-based).
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Number of items per page.
    /// </summary>
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// Optional status filter.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Optional start date for check-ins (inclusive).
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Optional end date for check-ins (inclusive).
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Optional mechanic name filter.
    /// </summary>
    public string? MechanicName { get; set; }
}
