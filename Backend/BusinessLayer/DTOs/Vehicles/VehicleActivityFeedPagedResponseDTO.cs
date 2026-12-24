using System.Collections.Generic;

namespace BusinessLayer.DTOs.Vehicles;

/// <summary>
/// Paginated response for a vehicle's activity feed.
/// </summary>
public class VehicleActivityFeedPagedResponseDTO
{
    public List<VehicleActivityItemDTO> Data { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
