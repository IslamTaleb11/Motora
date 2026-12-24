using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Vehicles;

public class LinkCustomerDTO
{
    [Required]
    public List<int> CustomerIds { get; set; } = new List<int>();

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "VehicleId must be greater than 0.")]
    public int VehicleId { get; set; }
}
