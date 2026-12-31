using BusinessLayer.DTOs.Payrolls;
using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public sealed class PayrollDetailService
{
    private readonly PayrollDetailRepository _repository;
    private readonly PayrollService _payrollService;
    private readonly RepairOrderEmployeeEarningService _repairOrderEmployeeEarningService;
    private readonly EmployeeService _employeeService;

    public PayrollDetailService(PayrollDetailRepository repository, PayrollService payrollService,
        RepairOrderEmployeeEarningService repairOrderEmployeeEarningService,
        EmployeeService employeeService)
    {
        _repository = repository;
        _payrollService = payrollService;
        _repairOrderEmployeeEarningService = repairOrderEmployeeEarningService;
        _employeeService = employeeService;
    }

    private async Task<List<PayrollDetail>> GetPayrollDetailEmployees(int payrollId)
    {
        return await _repository.GetPayrollDetailEmployeesAsync(payrollId);
    }

    public async Task<(bool Success, PayrollDetailResponse Response)> CreatePayrollDetailsAsync(DateOnly periodStart)
    {
        await _payrollService.EnsureCanCreatePayrollAsync(periodStart);

        var payroll = await _payrollService.GetByPeriodStartAsync(periodStart);

        if (payroll == null)
        {
            return (false, PayrollDetailResponse.PayrollNotFound);
        }

        var employeeEarnings = await _repairOrderEmployeeEarningService.CalculateEarningsAsync(periodStart);
        var employeeEarningModels = employeeEarnings.Employees
            .Select(earning => new PayrollEmployeeEarningModel
            {
                EmployeeId = earning.EmployeeId,
                RepairEarnings = earning.MonthTotalEarnings,
                MonthlySalary = earning.MonthlySalary
            })
            .ToList();

        if (employeeEarningModels.Count == 0)
        {
            return (false, PayrollDetailResponse.NoEmployeeEarnings);
        }

        var existingEmployeesDetail = await GetPayrollDetailEmployees(payroll.Id);

        if (existingEmployeesDetail.Count > 0)
        {
            var existingEmployeeIds = existingEmployeesDetail
                .Select(detail => detail.EmployeeId)
                .ToHashSet();
            var newEmployeesDetail = employeeEarningModels
                .Where(detail => existingEmployeeIds.Add(detail.EmployeeId))
                .ToList();

            // Detail creation is idempotent when all calculated employees already exist.
            if (newEmployeesDetail.Count == 0)
            {
                return (true, PayrollDetailResponse.Success);
            }

            return await _repository.UpdateExisitingPayrollDetail(payroll.Id, newEmployeesDetail)
                ? (true, PayrollDetailResponse.Success)
                : (false, PayrollDetailResponse.Failed);
        }

        var created = await _repository.CreatePayrollDetailAsync(payroll.Id, employeeEarningModels, payroll);
        return created
            ? (true, PayrollDetailResponse.Success)
            : (false, PayrollDetailResponse.Failed);
    }



    public async Task<(bool Success, PayrollDetailResponse Response, PayrollDetailsResultModel Details)> GetPayrollDetailsAsync(
        DateOnly periodStart,
        PayrollDetailStatus? status,
        string? searchTerm,
        int page,
        int pageSize, int? employeeId, int userId)
    {
        var payroll = await _payrollService.GetByPeriodStartAsync(periodStart);
        if (payroll == null)
        {
            return (false, PayrollDetailResponse.PayrollNotFound, new PayrollDetailsResultModel());
        }

        var details = await _repository.GetPayrollDetailsAsync(
            payroll.Id,
            status,
            searchTerm ?? string.Empty,
            page,
            pageSize,
            employeeId);
        if (details.TotalCount == 0)
        {
            return (false, PayrollDetailResponse.NoEmployeeEarnings, details);
        }

        return (true, PayrollDetailResponse.Success, details);
    }


    public async Task<PayrollStatisticsDTO> GetPayrollStatisticsAsync(
        DateOnly periodStart, int? employeeId, int userId)
    {
        var payroll = await _payrollService.GetByPeriodStartAsync(periodStart);
        if (payroll == null)
        {
            return new PayrollStatisticsDTO
            {
                ActivePersonnel = 0,
                TotalNetPayroll = 0,
                PaidCount = 0,
                Remaining = 0
            };
        }
        var statistics = await _repository.GetPayrollStatisticsAsync(
            payroll.Id,
            employeeId);

        PayrollStatisticsDTO statisticsDTO = new PayrollStatisticsDTO
        {
            ActivePersonnel = statistics?.ActivePersonnel ?? 0,
            TotalNetPayroll = statistics?.TotalNetPayroll ?? 0,
            PaidCount = statistics?.PaidCount ?? 0,
            Remaining = statistics?.Remaining ?? 0
        };


        return statisticsDTO;
    }


    public async Task<PayrollDetail?> GetPayrollDetailByPayrollId(int payrollId, int employeeId)
    {
        return await _repository.GetPayrollDetailByPayrollId(payrollId, employeeId);
    }
}
