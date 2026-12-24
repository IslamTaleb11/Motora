using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.Parts;

public class PartsPurchaseQueryDTO : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    public int? SupplierId { get; set; }
    public PurchaseStatus? Status { get; set; }
    public PaymentStatus? PaymentStatus { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SupplierId is <= 0)
            yield return new ValidationResult("SupplierId must be greater than zero.", [nameof(SupplierId)]);
        if (DateFrom.HasValue && DateTo.HasValue && DateFrom > DateTo)
            yield return new ValidationResult("DateFrom cannot be later than DateTo.", [nameof(DateFrom), nameof(DateTo)]);
        if (Status.HasValue && !Enum.IsDefined(Status.Value))
            yield return new ValidationResult("Status is invalid.", [nameof(Status)]);
        if (PaymentStatus.HasValue && !Enum.IsDefined(PaymentStatus.Value))
            yield return new ValidationResult("PaymentStatus is invalid.", [nameof(PaymentStatus)]);
    }
}
