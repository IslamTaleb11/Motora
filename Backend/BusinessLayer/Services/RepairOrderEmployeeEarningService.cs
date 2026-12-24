using BusinessLayer.DTOs.Employees;
using BusinessLayer.DTOs.RepairOrders;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;

namespace BusinessLayer.Services;

public sealed class RepairOrderEmployeeEarningService
{
    private readonly RepairOrderEmployeeEarningRepository _repository;
    private readonly PayrollService _payrollService;
    private readonly GeneralSettingsService _generalSettingsService;

    public RepairOrderEmployeeEarningService(
        RepairOrderEmployeeEarningRepository repository,
        PayrollService payrollService,
        GeneralSettingsService generalSettingsService)
    {
        _repository = repository;
        _payrollService = payrollService;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<MonthlyEmployeeEarningsDTO> CalculateEarningsAsync(DateOnly periodStart)
    {
        await _payrollService.EnsureCanCreatePayrollAsync(periodStart);

        var monthStartLocal = periodStart.ToDateTime(TimeOnly.MinValue);
        var monthEndLocal = periodStart.AddMonths(1).ToDateTime(TimeOnly.MinValue);
        var monthStartUtc = await _generalSettingsService.ConvertLocalToUtcAsync(monthStartLocal);
        var monthEndUtc = await _generalSettingsService.ConvertLocalToUtcAsync(monthEndLocal);
        var earnings = await _repository.CalculateMonthlyEarningsAsync(monthStartUtc, monthEndUtc);

        var employees = earnings
            .Select(earning => new EmployeeMonthlyEarningDTO
            {
                EmployeeId = earning.EmployeeId,
                FullName = earning.FullName,
                RoleName = earning.RoleName,
                CompensationType = (Shared.Enums.CompensationType)earning.CompensationType,
                MonthlySalary = earning.MonthlySalary,
                MonthTotalEarnings = earning.MonthTotalEarnings,
            })
            .OrderBy(earning => earning.FullName)
            .ToList();

        if (!await _payrollService.CreatePayroll(periodStart))
        {
            return new MonthlyEmployeeEarningsDTO
            {
                TotalMonthEarning = 0,
                Employees = new List<EmployeeMonthlyEarningDTO>()
            };
        }

        return new MonthlyEmployeeEarningsDTO
        {
            TotalMonthEarning = employees.Sum(earning => earning.MonthTotalEarnings + earning.MonthlySalary),
            Employees = employees
        };
    }

    public async Task<bool> CreateAsync(List<CreateRepairOrderEmployeeEarningDTO> request)
    {
        if (request == null || request.Count == 0)
        {
            return false;
        }

        foreach (var e in request)
        {
            if (e.Details is null || e.Details.Count == 0 ||
                e.TotalEarnings < 0 ||
                e.Details.Any(detail =>
                    detail.Quantity <= 0 || detail.Rate < 0 || detail.Amount < 0))
            {
                return false;
            }

            if (!await _repository.RepairOrderExistsAsync(e.RepairOrderId) ||
            !await _repository.EmployeeExistsAsync(e.EmployeeId) ||
            await _repository.ExistsAsync(e.RepairOrderId, e.EmployeeId))
            {
                return false;
            }
        }

        var earnings = request.Select(e => new RepairOrderEmployeeEarning
        {
            EmployeeId = e.EmployeeId,
            RepairOrderId = e.RepairOrderId,
            TotalEarnings = decimal.Round(e.TotalEarnings, 2),
            FinalizedAt = e.FinalizedAt,
            CreatedAt = DateTime.UtcNow,
            IsActive = e.IsActive,
            Details = e.Details.Select(detail => new RepairOrderEmployeeEarningDetail
            {
                EarningType = detail.EarningType,
                Description = detail.Description,
                Quantity = decimal.Round(detail.Quantity, 2),
                Rate = decimal.Round(detail.Rate, 4),
                Amount = decimal.Round(detail.Amount, 2),
                CreatedAt = DateTime.UtcNow,
                IsActive = e.IsActive
            }).ToList()
        }).ToList();
        
        return await _repository.CreateAsync(earnings);
    }



    public async Task<bool> CreateWithDictionary(int repairOrderId, Dictionary<int, List<RepairOrderEmployeeEarningDetail>> employeeEarnings)
    {
        if (employeeEarnings == null || employeeEarnings.Count == 0)
        {
            return false;
        }
        var earnings = new List<RepairOrderEmployeeEarning>();
        foreach (var kvp in employeeEarnings)
        {
            var employeeId = kvp.Key;
            var details = kvp.Value;
            if (details == null || details.Count == 0 ||
                details.Any(detail =>
                    detail.Quantity <= 0 || detail.Rate < 0 || detail.Amount < 0))
            {
                return false;
            }
            if (!await _repository.RepairOrderExistsAsync(repairOrderId) ||
                !await _repository.EmployeeExistsAsync(employeeId))
            {
                return false;
            }
            var totalEarnings = details.Sum(detail => detail.Amount);
            var earning = new RepairOrderEmployeeEarning
            {
                EmployeeId = employeeId,
                RepairOrderId = repairOrderId,
                TotalEarnings = decimal.Round(totalEarnings, 2),
                FinalizedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                Details = details.Select(detail => new RepairOrderEmployeeEarningDetail
                {
                    EarningType = detail.EarningType,
                    Description = detail.Description,
                    Quantity = decimal.Round(detail.Quantity, 2),
                    Rate = decimal.Round(detail.Rate, 4),
                    Amount = decimal.Round(detail.Amount, 2),
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                }).ToList()
            };
            earnings.Add(earning);
        }
        return await _repository.UpdateAndCreateAsync(earnings);
    }

}
