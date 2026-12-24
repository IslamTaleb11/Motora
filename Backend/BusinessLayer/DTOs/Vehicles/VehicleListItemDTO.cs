using System;
using System.Collections.Generic;

namespace BusinessLayer.DTOs.Vehicles;

public class VehicleListItemDTO
{
    public int Id { get; set; }
    public string PlateNumber { get; set; } = string.Empty;
    public short Year { get; set; }
    public int Mileage { get; set; }
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public int ModelId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public List<string> FuelTypeNames { get; set; } = new List<string>();
    public string VehicleType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    // listing-related fields
    public string ModelCompany { get; set; } = string.Empty;
    public List<string> Owners { get; set; } = new List<string>();
    public bool IsActive { get; set; }
}
