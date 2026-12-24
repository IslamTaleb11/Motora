using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrders;

public class RepairOrderQueryDTO : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be greater than zero.")]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 20;

    public byte? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? MechanicId { get; set; }
    public int? CustomerId { get; set; }

    public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Status.HasValue && !Enum.IsDefined(typeof(RepairOrderStatus), Status.Value))
        {
            yield return new ValidationResult(
                "Status is not valid.",
                new[] { nameof(Status) });
        }

        if (StartDate.HasValue && EndDate.HasValue && StartDate.Value.Date > EndDate.Value.Date)
        {
            yield return new ValidationResult(
                "StartDate must be on or before EndDate.",
                new[] { nameof(StartDate), nameof(EndDate) });
        }
    }
}
