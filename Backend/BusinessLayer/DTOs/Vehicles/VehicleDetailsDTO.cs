namespace BusinessLayer.DTOs.Vehicles;

/// <summary>
/// Complete vehicle information for the vehicle details page.
/// </summary>
public class VehicleDetailsDTO
{
    public int Id { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public short Year { get; set; }
    public int CurrentMileage { get; set; }
    public string VehicleType { get; set; } = string.Empty;
    public List<string> FuelTypeNames { get; set; } = new();
    public string Manufacturer { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
