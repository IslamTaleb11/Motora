namespace DataAccessLayer.Models;

public class VehicleListItemModel
{
    public int Id { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public short Year { get; set; }
    public int Mileage { get; set; }
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public int ModelId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastVisit { get; set; }

    // additional fields used by paged listing
    public string ModelCompany { get; set; } = string.Empty;
    public List<string> Owners { get; set; } = new List<string>();
    public List<string> FuelTypeNames { get; set; } = new List<string>();
    public bool IsActive { get; set; }
    public int OwnerCount { get; set; }
}
