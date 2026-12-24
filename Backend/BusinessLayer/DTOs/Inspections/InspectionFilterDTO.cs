using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.Inspections;

/// <summary>
/// Filters shared by the inspection listing, count and search endpoints.
/// </summary>
public class InspectionFilterDTO : IValidatableObject
{
    private static readonly DateTime SqlDateTimeMin = new(1753, 1, 1);
    private static readonly DateTime SqlDateTimeMax = new(9999, 12, 31, 23, 59, 59);

    // Query-string status values are numeric (for example, Status=4). Keep the
    // transport type numeric so ASP.NET Core does not reject a valid numeric
    // enum value during model binding before validation can run.
    public int? Status { get; set; }

    public int? MechanicId { get; set; }
    public int? VehicleCheckInId { get; set; }

    /// <summary>
    /// Matches a single calendar day. Cannot be combined with StartDate/EndDate.
    /// </summary>
    public DateTime? Date { get; set; }

    /// <summary>
    /// Inclusive start of a date range.
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Inclusive end of a date range.
    /// </summary>
    public DateTime? EndDate { get; set; }

    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }

    public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Date.HasValue && !IsValidDate(Date.Value))
            yield return InvalidDate(nameof(Date));

        if (StartDate.HasValue && !IsValidDate(StartDate.Value))
            yield return InvalidDate(nameof(StartDate));

        if (EndDate.HasValue && !IsValidDate(EndDate.Value))
            yield return InvalidDate(nameof(EndDate));

        if (FromDate.HasValue && !IsValidDate(FromDate.Value))
            yield return InvalidDate(nameof(FromDate));

        if (ToDate.HasValue && !IsValidDate(ToDate.Value))
            yield return InvalidDate(nameof(ToDate));

        if (Status.HasValue && !Enum.IsDefined(typeof(InspectionStatusEnum.enStatus), Status.Value))
        {
            yield return new ValidationResult(
                "Status is not a valid inspection status.",
                new[] { nameof(Status) });
        }

        if (Date.HasValue && (StartDate.HasValue || EndDate.HasValue || FromDate.HasValue || ToDate.HasValue))
        {
            yield return new ValidationResult(
                "Date cannot be combined with StartDate or EndDate.",
                new[] { nameof(Date), nameof(StartDate), nameof(EndDate) });
        }

        var startDate = StartDate ?? FromDate;
        var endDate = EndDate ?? ToDate;

        if (startDate.HasValue && endDate.HasValue && startDate.Value.Date > endDate.Value.Date)
        {
            yield return new ValidationResult(
                "StartDate must be on or before EndDate.",
                new[] { nameof(StartDate), nameof(EndDate) });
        }
    }

    private static bool IsValidDate(DateTime date)
    {
        return date >= SqlDateTimeMin && date <= SqlDateTimeMax;
    }

    private static ValidationResult InvalidDate(string propertyName)
    {
        return new ValidationResult(
            $"{propertyName} must be between 1/1/1753 and 12/31/9999.",
            new[] { propertyName });
    }
}
