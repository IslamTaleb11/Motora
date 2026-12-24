namespace BusinessLayer.DTOs.RepairOrders;

public class RepairOrderServiceReadDTO
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }

    public string ServiceName { get; set; } = null!;
}
