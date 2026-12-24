using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.Inspections;

public class InspectionStatusRequest
{
    [Required]
    [EnumDataType(typeof(InspectionStatusEnum.enStatus))]
    public InspectionStatusEnum.enStatus Status { get; set; }
}
