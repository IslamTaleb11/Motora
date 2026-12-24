using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.RepairOrders;

public class RepairOrderServiceCreateDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "ServiceId must be greater than zero.")]
    public int ServiceId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
    public int Quantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "UnitPrice must not be negative.")]
    public decimal UnitPrice { get; set; }
}
