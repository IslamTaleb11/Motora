using System;

namespace BusinessLayer.DTOs.Vehicles;

/// <summary>
/// Represents a single activity event for a vehicle's chronological feed.
/// </summary>
public class ActivityItemDTO
{
    public DateTime Timestamp { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // e.g., "Check-in", "Repair Started", "Repair Completed", "Payment"
    public decimal? Amount { get; set; } // For payment activities
    public int? RelatedId { get; set; } // ID of related entity (e.g., CheckInId, RepairOrderId)
}