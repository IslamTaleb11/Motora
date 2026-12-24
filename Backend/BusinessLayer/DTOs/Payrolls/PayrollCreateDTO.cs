using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Payrolls;

public sealed class PayrollCreateDTO : IValidatableObject
{
    public DateOnly PeriodStart { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PeriodStart == DateOnly.MinValue ||
            PeriodStart < new DateOnly(1753, 1, 1) ||
            PeriodStart.Day != 1)
        {
            yield return new ValidationResult(
                "Period start must be the first day of a valid month.",
                new[] { nameof(PeriodStart) });
            yield break;
        }

        if (PeriodStart.Year == 9999 && PeriodStart.Month == 12)
        {
            yield return new ValidationResult(
                "December 9999 cannot be used because its month range exceeds the supported date range.",
                new[] { nameof(PeriodStart) });
        }
    }
}
