using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.RepairOrders;

public class RepairOrderCreateDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "VehicleInspectionId must be greater than zero.")]
    public int VehicleInspectionId { get; set; }

    [Required]
    public List<RepairOrderPartCreateDTO> Parts { get; set; } = new();

    [Required]
    public List<RepairOrderServiceCreateDTO> Services { get; set; } = new();
}
