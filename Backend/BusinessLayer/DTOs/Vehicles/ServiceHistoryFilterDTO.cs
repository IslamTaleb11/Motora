using BusinessLayer.DTOs.Common;

namespace BusinessLayer.DTOs.Vehicles;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Filter and pagination for service history.
/// </summary>
public class ServiceHistoryFilterDTO : PagedRequestDTO
{
    /// <summary>
    /// Optional search term for service description.
    /// </summary>
    public string? SearchTerm { get; set; }

    /// <summary>
    /// Optional start date for service (inclusive).
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Optional end date for service (inclusive).
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Optional service id to filter service history by a specific service performed during inspection.
    /// </summary>
    public int? ServiceId { get; set; }
}
