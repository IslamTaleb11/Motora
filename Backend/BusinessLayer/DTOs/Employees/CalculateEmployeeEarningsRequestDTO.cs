using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Employees;

public sealed class CalculateEmployeeEarningsRequestDTO : IValidatableObject
{
    [DataType(DataType.Date)]
    public DateTime? SelectedMonth { get; set; }

    public DateOnly? PeriodStart { get; set; }

    public DateOnly? GetPeriodStart()
    {
        if (PeriodStart.HasValue)
        {
            return PeriodStart.Value;
        }

        if (SelectedMonth.HasValue)
        {
            var selected = SelectedMonth.Value;
            return new DateOnly(selected.Year, selected.Month, 1);
        }

        return null;
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!PeriodStart.HasValue && !SelectedMonth.HasValue)
        {
            yield return new ValidationResult(
                "A period start or selected month is required.",
                new[] { nameof(PeriodStart) });
            yield break;
        }

        if (PeriodStart.HasValue)
        {
            if (PeriodStart.Value == DateOnly.MinValue ||
                PeriodStart.Value < new DateOnly(1753, 1, 1) ||
                PeriodStart.Value.Day != 1)
            {
                yield return new ValidationResult(
                    "Period start must be the first day of a valid month.",
                    new[] { nameof(PeriodStart) });
                yield break;
            }

            if (PeriodStart.Value.Year == 9999 && PeriodStart.Value.Month == 12)
            {
                yield return new ValidationResult(
                    "December 9999 cannot be used because its month range exceeds the supported date range.",
                    new[] { nameof(PeriodStart) });
            }

            yield break;
        }

        if (SelectedMonth!.Value == default ||
            SelectedMonth.Value < new DateTime(1753, 1, 1))
        {
            yield return new ValidationResult(
                "The selected month must be a valid SQL Server date.",
                new[] { nameof(SelectedMonth) });
            yield break;
        }

        if (SelectedMonth.Value.Year == 9999 && SelectedMonth.Value.Month == 12)
        {
            yield return new ValidationResult(
                "December 9999 cannot be used because its month range exceeds the supported date range.",
                new[] { nameof(SelectedMonth) });
        }
    }
}
