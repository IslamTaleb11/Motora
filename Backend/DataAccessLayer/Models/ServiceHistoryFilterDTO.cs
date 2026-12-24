namespace DataAccessLayer.Models;

/// <summary>
/// Filter and pagination for service history.
/// </summary>
public class ServiceHistoryFilterDTO
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    public string? SearchTerm { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    // Optional service id to filter results to inspections that included this service
    public int? ServiceId { get; set; }
}
