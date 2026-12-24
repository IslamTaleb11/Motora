using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Vehicles;

/// <summary>
/// Query parameters for check-in history.
/// </summary>
public class CheckInHistoryFilterQueryDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Page must be 1 or greater.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// Optional status filter.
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
    /// Optional mechanic/employee ID filter.
    /// </summary>
    public int? MechanicId { get; set; }
}
