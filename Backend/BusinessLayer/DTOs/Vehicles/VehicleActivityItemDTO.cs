using System;

namespace BusinessLayer.DTOs.Vehicles;

/// <summary>
/// A single event in a vehicle's activity feed (check-in, inspection or repair order).
/// </summary>
public class VehicleActivityItemDTO
{
    /// <summary>
    /// Identifier of the related check-in, inspection or repair order.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Activity source: "CheckIn", "Inspection" or "RepairOrder".
    /// </summary>
    public string Type { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Human readable status label for the related record.
    /// </summary>
    public string? Status { get; set; }
}
