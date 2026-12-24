using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace DataAccessLayer.Repositories;

public sealed record GeneralSettingsValues(
    string TimeZoneId,
    string DateFormat,
    string TimeFormat,
    string CurrencyCode,
    string DistanceUnit);

public sealed class GeneralSettingsRepository
{
    private const string SettingsCacheKey = "GeneralSettings:Values";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(1);
    private static readonly HashSet<string> SupportedCurrencyCodes = new(StringComparer.Ordinal)
    {
        "USD", "EUR", "GBP", "DZD", "MAD", "TND", "EGP", "SAR", "AED", "QAR",
        "KWD", "BHD", "OMR", "JOD", "TRY", "CAD", "AUD", "CHF", "JPY", "CNY", "INR",
    };

    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;

    public GeneralSettingsRepository(AppDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<GeneralSettingsValues> GetGeneralSettingsAsync()
    {
        if (_cache.TryGetValue(SettingsCacheKey, out GeneralSettingsValues? cachedSettings) &&
            cachedSettings is not null)
        {
            return cachedSettings;
        }

        var setting = await _db.GeneralSettings
            .AsNoTracking()
            .OrderBy(item => item.Id)
            .Select(item => new GeneralSettingsValues(
                item.TimeZoneId,
                item.DateFormat,
                item.TimeFormat,
                item.CurrencyCode,
                item.DistanceUnit))
            .FirstOrDefaultAsync();

        var values = NormalizeSettings(setting);

        _cache.Set(SettingsCacheKey, values, CacheDuration);
        return values;
    }

    public async Task<GeneralSettingsValues> CreateOrUpdateAsync(GeneralSettingsValues values)
    {
        var setting = await _db.GeneralSettings
            .OrderBy(item => item.Id)
            .FirstOrDefaultAsync();

        if (setting is null)
        {
            setting = new Entities.GeneralSetting
            {
                PaymentPeriodByDays = 30,
                TimeZoneId = values.TimeZoneId,
                DateFormat = values.DateFormat,
                TimeFormat = values.TimeFormat,
                CurrencyCode = values.CurrencyCode,
                DistanceUnit = values.DistanceUnit,
            };
            _db.GeneralSettings.Add(setting);
        }
        else
        {
            setting.TimeZoneId = values.TimeZoneId;
            setting.DateFormat = values.DateFormat;
            setting.TimeFormat = values.TimeFormat;
            setting.CurrencyCode = values.CurrencyCode;
            setting.DistanceUnit = values.DistanceUnit;
        }

        await _db.SaveChangesAsync();
        InvalidateTimeZoneCache();

        return new GeneralSettingsValues(
            setting.TimeZoneId,
            setting.DateFormat,
            setting.TimeFormat,
            setting.CurrencyCode,
            setting.DistanceUnit);
    }

    public void InvalidateTimeZoneCache()
    {
        _cache.Remove(SettingsCacheKey);
    }

    private static GeneralSettingsValues NormalizeSettings(GeneralSettingsValues? setting)
    {
        return new GeneralSettingsValues(
            ResolveTimeZoneId(setting?.TimeZoneId),
            ResolveDateFormat(setting?.DateFormat),
            ResolveTimeFormat(setting?.TimeFormat),
            ResolveCurrencyCode(setting?.CurrencyCode),
            ResolveDistanceUnit(setting?.DistanceUnit));
    }

    private static string ResolveCurrencyCode(string? currencyCode)
    {
        var normalized = currencyCode?.Trim().ToUpperInvariant();

        return normalized is not null && SupportedCurrencyCodes.Contains(normalized)
            ? normalized
            : "USD";
    }

    private static string ResolveDistanceUnit(string? distanceUnit)
    {
        return distanceUnit?.Trim().ToLowerInvariant() switch
        {
            "mi" => "mi",
            _ => "km"
        };
    }

    private static string ResolveDateFormat(string? dateFormat)
    {
        return dateFormat?.Trim() switch
        {
            "dd/MM/yyyy" => "dd/MM/yyyy",
            "MM/dd/yyyy" => "MM/dd/yyyy",
            "yyyy-MM-dd" => "yyyy-MM-dd",
            _ => "dd/MM/yyyy"
        };
    }

    private static string ResolveTimeFormat(string? timeFormat)
    {
        return timeFormat?.Trim() switch
        {
            "12h" => "12h",
            "24h" => "24h",
            _ => "24h"
        };
    }

    private static string ResolveTimeZoneId(string? timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId))
            return "Africa/Algiers";

        try
        {
            TimeZoneInfo.FindSystemTimeZoneById(timeZoneId.Trim());
            return timeZoneId.Trim();
        }
        catch (TimeZoneNotFoundException)
        {
            return "Africa/Algiers";
        }
        catch (InvalidTimeZoneException)
        {
            return "Africa/Algiers";
        }
    }
}
