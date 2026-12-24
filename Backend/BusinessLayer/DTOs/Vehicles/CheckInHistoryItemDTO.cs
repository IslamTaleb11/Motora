using System;

namespace BusinessLayer.DTOs.Vehicles;

/// <summary>
/// Represents a single check-in event for a vehicle.
/// </summary>
public class CheckInHistoryItemDTO
{
    public int CheckInId { get; set; }
    public DateTime CheckInDate { get; set; }
    public string? MechanicName { get; set; }
    public string? Notes { get; set; }
}