using System.ComponentModel.DataAnnotations;
using BusinessLayer.DTOs.Common;
using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrderServiceEmployeeAdditionalHours;

public sealed class RepairOrderServiceEmployeeAdditionalHoursQueryDTO : PagedRequestDTO, IValidatableObject
{
    [StringLength(100, ErrorMessage = "SearchTerm cannot exceed 100 characters.")]
    public string? SearchTerm { get; set; }

    [EnumDataType(typeof(RepairOrderServiceEmployeeAdditionalHourStatus))]
    public RepairOrderServiceEmployeeAdditionalHourStatus? Status { get; set; }

    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateFrom.HasValue && DateTo.HasValue && DateFrom.Value.Date > DateTo.Value.Date)
        {
            yield return new ValidationResult(
                "DateFrom cannot be later than DateTo.",
                [nameof(DateFrom), nameof(DateTo)]);
        }
    }
}
