namespace BusinessLayer.DTOs.Vehicles;

/// <summary>
/// Dashboard statistics for a specific vehicle.
/// </summary>
public class VehicleStatisticsDTO
{
    public int TotalRepairs { get; set; }
    public int TotalVisits { get; set; }
    public decimal TotalSpent { get; set; }
    public DateTime? LastService { get; set; }
    public int CurrentMileage { get; set; }
}
