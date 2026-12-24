using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrders;

public sealed class RepairOrderStatusUpdateDTO : IValidatableObject
{
    public byte Status { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Enum.IsDefined(typeof(RepairOrderStatus), Status))
        {
            yield return new ValidationResult(
                "Status is not valid.",
                new[] { nameof(Status) });
        }
    }
}
