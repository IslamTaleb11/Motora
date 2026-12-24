namespace BusinessLayer.DTOs.Vehicles;

/// <summary>
/// Represents a single item in the vehicle's service history.
/// </summary>
public class ServiceHistoryItemDTO
{
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime InspectedAt { get; set; }
    public decimal TotalCost { get; set; }
    public string Status { get; set; } = string.Empty; // e.g., "Approval Pending", "Accepted"
}
