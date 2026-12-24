using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Vehicles;

public class VehicleCreateDTO
{
    [Required(ErrorMessage = "CompanyId (Make/Brand) is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "CompanyId must be greater than 0.")]
    public int CompanyId { get; set; }

    [Required(ErrorMessage = "ModelId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "ModelId must be greater than 0.")]
    public int ModelId { get; set; }

    [Required(ErrorMessage = "Plate number is required.")]
    [StringLength(255, ErrorMessage = "Plate number must be at most 255 characters.")]
    public string PlateNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Year is required.")]
    public short Year { get; set; }

    [Required(ErrorMessage = "Mileage is required.")]
    public int Mileage { get; set; }

    [Required(ErrorMessage = "FuelTypeIds is required.")]
    [MinLength(1, ErrorMessage = "At least one FuelTypeId must be supplied.")]
    public List<int> FuelTypeIds { get; set; } = new List<int>();

    [Required(ErrorMessage = "CustomerId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "CustomerId must be greater than 0.")]
    public List<int> CustomerIds { get; set; } = new List<int>();
}
