namespace BusinessLayer.DTOs.RepairOrders;

public class CreateRepairOrderServiceEmployeesDto
{
    public int RepairOrderId { get; set; }

    public List<RepairOrderServiceEmployeeAssignmentDto> Services { get; set; } = new();
}
