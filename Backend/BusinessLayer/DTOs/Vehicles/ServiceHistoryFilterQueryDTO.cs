using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Vehicles;

/// <summary>
/// Query parameters for filtering service/repair history.
/// </summary>
public class ServiceHistoryFilterQueryDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Page must be 1 or greater.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// Optional status filter (e.g., "Completed", "Pending").
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Optional start date filter (inclusive).
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Optional end date filter (inclusive).
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Optional minimum total amount filter.
    /// </summary>
    public decimal? MinAmount { get; set; }

    /// <summary>
    /// Optional maximum total amount filter.
    /// </summary>
    public decimal? MaxAmount { get; set; }

    /// <summary>
    /// Optional mechanic/employee ID filter.
    /// </summary>
    public int? MechanicId { get; set; }
}
