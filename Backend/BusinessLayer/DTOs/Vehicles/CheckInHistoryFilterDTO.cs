using BusinessLayer.DTOs.Common;

namespace BusinessLayer.DTOs.Vehicles;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Filter and pagination for check-in history.
/// </summary>
public class CheckInHistoryFilterDTO : PagedRequestDTO
{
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
