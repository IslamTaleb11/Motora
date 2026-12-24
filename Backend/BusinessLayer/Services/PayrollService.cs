using System.Globalization;
using BusinessLayer.Exceptions;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;

namespace BusinessLayer.Services;

public sealed class PayrollService
{
    private readonly PayrollRepository _repository;
    private readonly GeneralSettingsService _generalSettingsService;

    public PayrollService(PayrollRepository repository, GeneralSettingsService generalSettingsService)
    {
        _repository = repository;
        _generalSettingsService = generalSettingsService;
    }

    private async Task<bool> PayrollExistsAsync(DateOnly periodStart)
    {
        return await _repository.PayrollExistsAsync(periodStart);
    }

    public async Task<string?> GetPeriodValidationErrorAsync(DateOnly periodStart)
    {
        if (periodStart == DateOnly.MinValue || periodStart.Day != 1)
        {
            return "Period start must be the first day of a valid month.";
        }

        if (periodStart.Year == 9999 && periodStart.Month == 12)
        {
            return "December 9999 cannot be used because its month range exceeds the supported date range.";
        }

        var periodEnd = periodStart.AddMonths(1).AddDays(-1);
        var localNow = await _generalSettingsService.ConvertUtcToLocalTimeAsync(DateTime.UtcNow);
        var today = DateOnly.FromDateTime(localNow);

        if (today <= periodEnd)
        {
            return $"Payroll for {periodStart.ToString("MMMM yyyy", CultureInfo.InvariantCulture)} cannot be created yet. " +
                   $"The period ends on {periodEnd:yyyy-MM-dd} and can only be created after that date.";
        }

        return null;
    }

    public async Task EnsureCanCreatePayrollAsync(DateOnly periodStart)
    {
        var validationError = await GetPeriodValidationErrorAsync(periodStart);
        if (validationError != null)
        {
            throw new PayrollPeriodException(validationError);
        }
    }

    public async Task<bool> CreatePayroll(DateOnly periodStart)
    {
        await EnsureCanCreatePayrollAsync(periodStart);

        if (await PayrollExistsAsync(periodStart))
        {
            return true;
        }
        return await _repository.CreatePayroll(periodStart);
    }

    public async Task<Payroll?> GetByPeriodStartAsync(DateOnly periodStart)
    {
        return await _repository.GetByPeriodStartAsync(periodStart);
    }
}
