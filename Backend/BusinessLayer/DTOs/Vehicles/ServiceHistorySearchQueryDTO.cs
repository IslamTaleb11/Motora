using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Vehicles;

/// <summary>
/// Query parameters for searching service/repair history within a vehicle.
/// </summary>
public class ServiceHistorySearchQueryDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Page must be 1 or greater.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// Search term to match against order number, description, or invoice number.
    /// </summary>
    public string? SearchTerm { get; set; }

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
}
