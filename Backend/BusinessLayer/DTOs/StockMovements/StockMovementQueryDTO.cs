using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.StockMovements;

public class StockMovementQueryDTO : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be greater than 0.")]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 20;

    public int? PartId { get; set; }

    [EnumDataType(typeof(MovementType))]
    public MovementType? MovementType { get; set; }

    [EnumDataType(typeof(ReferenceType))]
    public ReferenceType? ReferenceType { get; set; }

    public int? ReferenceId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }

    public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PartId <= 0)
            yield return new ValidationResult("PartId must be greater than 0.", [nameof(PartId)]);

        if (ReferenceId <= 0)
            yield return new ValidationResult("ReferenceId must be greater than 0.", [nameof(ReferenceId)]);

        if (DateFrom.HasValue && DateTo.HasValue && DateFrom.Value.Date > DateTo.Value.Date)
        {
            yield return new ValidationResult(
                "DateFrom cannot be later than DateTo.",
                [nameof(DateFrom), nameof(DateTo)]);
        }
    }
}
