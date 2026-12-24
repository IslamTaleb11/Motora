namespace BusinessLayer.DTOs.RepairOrders;

public sealed class RepairOrderServiceEmployeeDetailsDTO
{
    public int Id { get; set; }
    public int RepairOrderServiceId { get; set; }
    public int EmployeeId { get; set; }
    public decimal AllocatedStandardLaborHours { get; set; }
    public byte WorkStatus { get; set; }
    public byte CompensationType { get; set; }
    public decimal CompensationRate { get; set; }
    public decimal TotalWorkingHours { get; set; }
}
