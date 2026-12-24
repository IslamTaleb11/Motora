using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrderServiceEmployeeAdditionalHours;

public sealed class RepairOrderServiceEmployeeAdditionalHoursListDTO
{
    public int Id { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string RepairOrderNumber { get; set; } = string.Empty;
    public string VehicleCompany { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public decimal AllocatedHours { get; set; }
    public TimeSpan ActualWorkingHours { get; set; }
    public decimal RequestedHours { get; set; }
    public decimal? ApprovedHours { get; set; }
    public RepairOrderServiceEmployeeAdditionalHourReason Reason { get; set; }
    public RepairOrderServiceEmployeeAdditionalHourStatus Status { get; set; }
    public DateTime RequestedAt { get; set; }
}
