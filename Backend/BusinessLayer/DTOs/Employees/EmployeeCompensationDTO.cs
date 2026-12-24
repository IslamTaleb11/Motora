using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.Employees;

public sealed class EmployeeCompensationDTO : IValidatableObject
{
    [EnumDataType(typeof(CompensationType))]
    public CompensationType CompensationType { get; set; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Enum.IsDefined(CompensationType))
        {
            yield return new ValidationResult(
                "Compensation type is not valid.",
                new[] { nameof(CompensationType) });
        }
    }
}
