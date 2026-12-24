using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrderAmendments;

public sealed class CreateRepairOrderAmendmentAdditionalHoursDTO
{
    [Range(1, int.MaxValue)]
    public int AmendmentServiceEmployeeId { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999.99")]
    public decimal RequestedHours { get; set; }

    [EnumDataType(typeof(RepairOrderServiceEmployeeAdditionalHourReason))]
    public RepairOrderServiceEmployeeAdditionalHourReason Reason { get; set; }
}

public sealed class ReviewRepairOrderAmendmentAdditionalHoursDTO
{
    [Range(1, int.MaxValue)]
    public int RequestId { get; set; }

    [EnumDataType(typeof(RepairOrderServiceEmployeeAdditionalHourReason))]
    public RepairOrderServiceEmployeeAdditionalHourReason Reason { get; set; }

    [EnumDataType(typeof(RepairOrderServiceEmployeeAdditionalHourStatus))]
    public RepairOrderServiceEmployeeAdditionalHourStatus Status { get; set; }

    [Range(typeof(decimal), "0", "99999.99")]
    public decimal? ApprovedHours { get; set; }

    [StringLength(500)]
    public string? ReviewNotes { get; set; }
}

public sealed class RepairOrderAmendmentAdditionalHoursReadDTO
{
    public int Id { get; set; }
    public int AmendmentServiceEmployeeId { get; set; }
    public decimal RequestedHours { get; set; }
    public decimal? ApprovedHours { get; set; }
    public RepairOrderServiceEmployeeAdditionalHourReason Reason { get; set; }
    public RepairOrderServiceEmployeeAdditionalHourStatus Status { get; set; }
    public int CreatedById { get; set; }
    public int? ReviewedById { get; set; }
    public string? ReviewNotes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
}

public sealed class RepairOrderAmendmentAdditionalHoursListDTO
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
