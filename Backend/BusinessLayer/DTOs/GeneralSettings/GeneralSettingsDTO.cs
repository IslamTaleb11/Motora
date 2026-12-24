namespace BusinessLayer.DTOs.GeneralSettings;

public sealed class GeneralSettingsDTO
{
    public string TimeZoneId { get; set; } = string.Empty;
    public string DateFormat { get; set; } = string.Empty;
    public string TimeFormat { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = string.Empty;
    public string DistanceUnit { get; set; } = string.Empty;
}
