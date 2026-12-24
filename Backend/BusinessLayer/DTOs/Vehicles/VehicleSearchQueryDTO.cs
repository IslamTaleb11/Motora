using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Vehicles;

public class VehicleSearchQueryDTO
{
    [StringLength(255, ErrorMessage = "Search term must be 255 characters or fewer.")]
    public string? SearchTerm { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Page must be 1 or greater.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 10;

    [Range(0, 2, ErrorMessage = "Filter must be a valid value.")]
    public Shared.Enums.VehicleFilterEnum.enVehicleFilter Filter { get; set; } = Shared.Enums.VehicleFilterEnum.enVehicleFilter.All;

    [StringLength(255, ErrorMessage = "Make must be a valid value.")]
    public string? Make { get; set; }

    [StringLength(255, ErrorMessage = "Vehicle type must be a valid value.")]
    public string? VehicleType { get; set; }

    [StringLength(255, ErrorMessage = "Fuel type must be a valid value.")]
    public string? FuelType { get; set; }
}
