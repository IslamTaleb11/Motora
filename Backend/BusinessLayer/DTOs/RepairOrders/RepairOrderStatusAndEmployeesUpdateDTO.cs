using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrders;

public sealed class RepairOrderStatusAndEmployeesUpdateDTO : IValidatableObject
{
    public byte Status { get; set; }

    public List<RepairOrderServiceEmployeeAssignmentDto> Services { get; set; } = new();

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
