using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrderServiceEmployeeAdditionalHours;

public sealed class CreateRepairOrderServiceEmployeeAdditionalHoursDTO 
{
    [Range(1, int.MaxValue)]
    public int RepairOrderServiceEmployeeId { get; set; }

    // The database column is decimal(5,2), whose largest representable value is 999.99.
    [Range(typeof(decimal), "0.01", "999.99")]
    public decimal RequestedHours { get; set; }


    [EnumDataType(typeof(RepairOrderServiceEmployeeAdditionalHourReason))]
    public RepairOrderServiceEmployeeAdditionalHourReason Reason { get; set; }

    [EnumDataType(typeof(RepairOrderServiceEmployeeAdditionalHourStatus))]
    public RepairOrderServiceEmployeeAdditionalHourStatus Status { get; set; }

}
