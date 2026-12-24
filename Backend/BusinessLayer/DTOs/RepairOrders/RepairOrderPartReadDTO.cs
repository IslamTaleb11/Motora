namespace BusinessLayer.DTOs.RepairOrders;

public class RepairOrderPartReadDTO
{
    public int Id { get; set; }
    public int PartId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }

    public string PartName { get; set; } = null!;
}
