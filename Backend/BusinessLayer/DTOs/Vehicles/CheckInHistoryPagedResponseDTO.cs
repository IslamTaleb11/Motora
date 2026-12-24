using System.Collections.Generic;

namespace BusinessLayer.DTOs.Vehicles;

/// <summary>
/// Paginated response for vehicle check-in history.
/// </summary>
public class CheckInHistoryPagedResponseDTO
{
    public List<CheckInHistoryItemDTO> Data { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}