using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.GeneralSettings;

public sealed class GeneralSettingsUpdateDTO : IValidatableObject
{
    private static readonly HashSet<string> SupportedDateFormats = new(StringComparer.Ordinal)
    {
        "dd/MM/yyyy",
        "MM/dd/yyyy",
        "yyyy-MM-dd",
    };

    private static readonly HashSet<string> SupportedTimeFormats = new(StringComparer.Ordinal)
    {
        "12h",
        "24h",
    };

    private static readonly HashSet<string> SupportedCurrencyCodes = new(StringComparer.Ordinal)
    {
        "USD", "EUR", "GBP", "DZD", "MAD", "TND", "EGP", "SAR", "AED", "QAR",
        "KWD", "BHD", "OMR", "JOD", "TRY", "CAD", "AUD", "CHF", "JPY", "CNY", "INR",
    };

    private static readonly HashSet<string> SupportedDistanceUnits = new(StringComparer.Ordinal)
    {
        "km",
        "mi",
    };

    [Required(ErrorMessage = "TimeZoneId is required.")]
    [StringLength(100, ErrorMessage = "TimeZoneId cannot exceed 100 characters.")]
    public string TimeZoneId { get; set; } = string.Empty;

    [Required(ErrorMessage = "DateFormat is required.")]
    [StringLength(20, ErrorMessage = "DateFormat cannot exceed 20 characters.")]
    public string DateFormat { get; set; } = string.Empty;

    [Required(ErrorMessage = "TimeFormat is required.")]
    [StringLength(5, ErrorMessage = "TimeFormat cannot exceed 5 characters.")]
    public string TimeFormat { get; set; } = string.Empty;

    [Required(ErrorMessage = "CurrencyCode is required.")]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "CurrencyCode must be a 3-letter ISO code.")]
    public string CurrencyCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "DistanceUnit is required.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "DistanceUnit must be either km or mi.")]
    public string DistanceUnit { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(TimeZoneId))
        {
            yield return new ValidationResult(
                "TimeZoneId is required.",
                [nameof(TimeZoneId)]);
        }
        else if (!IsSupportedTimeZone(TimeZoneId))
        {
            yield return new ValidationResult(
                "TimeZoneId is not a valid timezone identifier supported by this server.",
                [nameof(TimeZoneId)]);
        }

        if (string.IsNullOrWhiteSpace(DateFormat))
        {
            yield return new ValidationResult(
                "DateFormat is required.",
                [nameof(DateFormat)]);
        }
        else if (!SupportedDateFormats.Contains(DateFormat.Trim()))
        {
            yield return new ValidationResult(
                "DateFormat must be one of: dd/MM/yyyy, MM/dd/yyyy, or yyyy-MM-dd.",
                [nameof(DateFormat)]);
        }

        if (string.IsNullOrWhiteSpace(TimeFormat))
        {
            yield return new ValidationResult(
                "TimeFormat is required.",
                [nameof(TimeFormat)]);
        }
        else if (!SupportedTimeFormats.Contains(TimeFormat.Trim()))
        {
            yield return new ValidationResult(
                "TimeFormat must be either 12h or 24h.",
                [nameof(TimeFormat)]);
        }

        if (string.IsNullOrWhiteSpace(CurrencyCode))
        {
            yield return new ValidationResult(
                "CurrencyCode is required.",
                [nameof(CurrencyCode)]);
        }
        else if (!SupportedCurrencyCodes.Contains(CurrencyCode.Trim().ToUpperInvariant()))
        {
            yield return new ValidationResult(
                "CurrencyCode is not a supported currency.",
                [nameof(CurrencyCode)]);
        }

        if (string.IsNullOrWhiteSpace(DistanceUnit))
        {
            yield return new ValidationResult(
                "DistanceUnit is required.",
                [nameof(DistanceUnit)]);
        }
        else if (!SupportedDistanceUnits.Contains(DistanceUnit.Trim().ToLowerInvariant()))
        {
            yield return new ValidationResult(
                "DistanceUnit must be either km or mi.",
                [nameof(DistanceUnit)]);
        }
    }

    private static bool IsSupportedTimeZone(string timeZoneId)
    {
        try
        {
            TimeZoneInfo.FindSystemTimeZoneById(timeZoneId.Trim());
            return true;
        }
        catch (TimeZoneNotFoundException)
        {
            return false;
        }
        catch (InvalidTimeZoneException)
        {
            return false;
        }
    }
}
