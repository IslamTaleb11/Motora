using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrderServiceEmployeeAdditionalHours;

public sealed class ReviewAdditionalHoursRequestDTO
{
    [EnumDataType(typeof(RepairOrderServiceEmployeeAdditionalHourReason))]
    public RepairOrderServiceEmployeeAdditionalHourReason Reason { get; set; }

    [EnumDataType(typeof(RepairOrderServiceEmployeeAdditionalHourStatus))]
    public RepairOrderServiceEmployeeAdditionalHourStatus Status { get; set; }

    [StringLength(500)]
    public string? ReviewNotes { get; set; }

    [Required, Range(1, int.MaxValue, ErrorMessage = "AdditionalHoursRequestId must be a positive integer.")]
    public int AdditionalHoursRequestId { get; set; }

    public decimal? ApprovedHours { get; set; }
}
