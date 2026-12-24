namespace DataAccessLayer.Models;

public sealed class RepairOrderServiceEmployeeAdditionalHoursListModel
{
    public int Id { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string RepairOrderNumber { get; set; } = string.Empty;
    public string VehicleCompany { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public decimal AllocatedHours { get; set; }
    public int ActualWorkingSeconds { get; set; }
    public decimal RequestedHours { get; set; }
    public decimal? ApprovedHours { get; set; }
    public byte Reason { get; set; }
    public byte Status { get; set; }
    public DateTime RequestedAt { get; set; }
}
