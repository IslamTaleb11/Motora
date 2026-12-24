using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Vehicles;

public class VehiclePagedQueryDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Page must be 1 or greater.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 20;
    // optional filter: All / Active / Inactive
    public Shared.Enums.VehicleFilterEnum.enVehicleFilter Filter { get; set; } = Shared.Enums.VehicleFilterEnum.enVehicleFilter.All;
    // optional textual filters (nullable = not provided)
    public string? Make { get; set; }
    public string? VehicleType { get; set; }
    public string? FuelType { get; set; }
}
