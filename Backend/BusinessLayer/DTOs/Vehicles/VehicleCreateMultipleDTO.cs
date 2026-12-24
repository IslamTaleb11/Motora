using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace BusinessLayer.DTOs.Vehicles;

public class VehicleCreateMultipleDTO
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

    public string? Specifications { get; set; }

    [Required(ErrorMessage = "Mileage is required.")]
    [Range(0, int.MaxValue, ErrorMessage = "Mileage must be zero or positive.")]
    public int Mileage { get; set; }

    [Required(ErrorMessage = "At least one CustomerId is required.")]
    [MinLength(1, ErrorMessage = "At least one CustomerId must be supplied.")]
    public List<int> CustomerIds { get; set; } = new List<int>();
    
    [Required(ErrorMessage = "At least one FuelTypeId is required.")]
    [MinLength(1, ErrorMessage = "At least one FuelTypeId must be supplied.")]
    public List<int> FuelTypeIds { get; set; } = new List<int>();
}
