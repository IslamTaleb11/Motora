namespace DataAccessLayer.Models;

public sealed class CompletedRepairOrderServiceEmployeeModel
{
    public int serviceEmployeeId { get; set; }
    public int RepairOrderServiceId { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = null!;
    public string ServiceName { get; set; } = null!;
    public byte CompensationType { get; set; }
    public decimal CompensationRate { get; set; }
    public decimal AllocatedHours { get; set; }
    public byte WorkingStatus { get; set; }
    public decimal WorkingDuration { get; set; }
    public decimal AdditionalWorkingHours { get; set; }
}
