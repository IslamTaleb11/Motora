namespace DataAccessLayer.Models;

public class VehicleDetailsModel
{
    public int Id { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public short Year { get; set; }
    public int Mileage { get; set; }
    public string VehicleType { get; set; } = string.Empty;
    public List<string> FuelTypeNames { get; set; } = new();
    public string Manufacturer { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}