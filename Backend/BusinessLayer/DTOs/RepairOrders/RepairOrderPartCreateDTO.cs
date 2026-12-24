using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.RepairOrders;

public class RepairOrderPartCreateDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "PartId must be greater than zero.")]
    public int PartId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
    public int Quantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "UnitPrice must not be negative.")]
    public decimal UnitPrice { get; set; }
}
