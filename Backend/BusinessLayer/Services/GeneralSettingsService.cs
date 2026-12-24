using BusinessLayer.DTOs.GeneralSettings;
using DataAccessLayer.Repositories;

namespace BusinessLayer.Services;

public sealed class GeneralSettingsService
{
    private readonly GeneralSettingsRepository _repository;

    public GeneralSettingsService(GeneralSettingsRepository repository)
    {
        _repository = repository;
    }

    public async Task<GeneralSettingsDTO> GetGeneralSettingsAsync()
    {
        var settings = await _repository.GetGeneralSettingsAsync();

        return Map(settings);
    }

    public async Task<GeneralSettingsDTO> CreateOrUpdateAsync(GeneralSettingsUpdateDTO request)
    {
        var settings = await _repository.CreateOrUpdateAsync(new GeneralSettingsValues(
            request.TimeZoneId.Trim(),
            request.DateFormat.Trim(),
            request.TimeFormat.Trim(),
            request.CurrencyCode.Trim().ToUpperInvariant(),
            request.DistanceUnit.Trim().ToLowerInvariant()));

        return Map(settings);
    }

    public async Task<DateTime> ConvertUtcToLocalTimeAsync(DateTime utcDateTime)
    {
        var settings = await _repository.GetGeneralSettingsAsync();
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(settings.TimeZoneId);

        var utc = utcDateTime.Kind == DateTimeKind.Utc
            ? utcDateTime
            : DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);

        return TimeZoneInfo.ConvertTimeFromUtc(utc, timeZone);
    }

    public async Task<DateTime> ConvertLocalToUtcAsync(DateTime localDateTime)
    {
        var settings = await _repository.GetGeneralSettingsAsync();
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(settings.TimeZoneId);

        var local = DateTime.SpecifyKind(localDateTime, DateTimeKind.Unspecified);

        // Some time zones start DST at midnight, which makes 00:00 a non-existent
        // wall-clock time. Move forward to the first valid local time in that case.
        while (timeZone.IsInvalidTime(local))
        {
            local = local.AddMinutes(30);
        }

        return TimeZoneInfo.ConvertTimeToUtc(local, timeZone);
    }

    private static GeneralSettingsDTO Map(GeneralSettingsValues settings)
    {
        return new GeneralSettingsDTO
        {
            TimeZoneId = settings.TimeZoneId,
            DateFormat = settings.DateFormat,
            TimeFormat = settings.TimeFormat,
            CurrencyCode = settings.CurrencyCode,
            DistanceUnit = settings.DistanceUnit,
        };
    }
}
