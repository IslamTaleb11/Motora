using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.RepairOrders;

public sealed class CreateRepairOrderEmployeeEarningDTO
{
    [Range(1, int.MaxValue)]
    public int RepairOrderId { get; set; }

    [Range(1, int.MaxValue)]
    public int EmployeeId { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal TotalEarnings { get; set; }

    public DateTime FinalizedAt { get; set; }

    public bool IsActive { get; set; } = true;

    [Required]
    [MinLength(1)]
    public List<CreateRepairOrderEmployeeEarningDetailDTO> Details { get; set; } = new();
}
