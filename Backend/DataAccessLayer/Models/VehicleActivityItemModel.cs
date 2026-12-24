using System;

namespace DataAccessLayer.Models;

/// <summary>
/// A single event in a vehicle's activity feed. The event can come from a
/// vehicle check-in, a vehicle inspection or a repair order.
/// </summary>
public class VehicleActivityItemModel
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public int StatusCode { get; set; }
}
