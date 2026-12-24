using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Payrolls;

public sealed class PayrollStatisticsQueryDTO : IValidatableObject
{
    [Required(ErrorMessage = "Period start is required.")]
    public DateOnly? PeriodStart { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!PeriodStart.HasValue)
        {
            yield break;
        }

        if (PeriodStart.Value == DateOnly.MinValue || PeriodStart.Value.Day != 1)
        {
            yield return new ValidationResult(
                "Period start must be the first day of a valid month.",
                new[] { nameof(PeriodStart) });
        }
    }
}
