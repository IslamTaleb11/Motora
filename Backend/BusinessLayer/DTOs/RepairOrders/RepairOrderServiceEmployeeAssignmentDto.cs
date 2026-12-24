namespace BusinessLayer.DTOs.RepairOrders;

public class RepairOrderServiceEmployeeAssignmentDto
{
    public int RepairOrderServiceId { get; set; }

    public Dictionary<int, decimal> Employees { get; set; } = new();
}
