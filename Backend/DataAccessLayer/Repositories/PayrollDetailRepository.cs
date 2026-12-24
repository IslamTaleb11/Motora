using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

public sealed class PayrollDetailRepository
{
    private readonly AppDbContext _db;

    public PayrollDetailRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> CreatePayrollDetailAsync(
        int payrollId,
        List<PayrollEmployeeEarningModel> employeeEarnings, Payroll payroll)
    {
        if (payrollId <= 0 || employeeEarnings is null || employeeEarnings.Count == 0)
            return false;

        if (!await _db.Payrolls.AsNoTracking().AnyAsync(payroll => payroll.Id == payrollId))
            return false;

        var payrollDetails = employeeEarnings.Select(earning => new PayrollDetail
        {
            PayrollId = payrollId,
            EmployeeId = earning.EmployeeId,
            RepairEarnings = decimal.Round(earning.RepairEarnings, 2),
            MonthlySalary = decimal.Round(earning.MonthlySalary, 2),
            Bonuses = 0,
            Deductions = 0,
            NetAmount = decimal.Round(earning.RepairEarnings + earning.MonthlySalary, 2),
            Status = PayrollDetailStatus.Unpaid,
            CreatedAt = DateTime.UtcNow
        }).ToList();

        payroll.FinalizedAt = DateTime.UtcNow;

        await _db.PayrollDetails.AddRangeAsync(payrollDetails);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<bool> DoesPayrollExistsAsync(int payrollId)
    {
        return await _db.Payrolls.AsNoTracking()
            .AnyAsync(payroll => payroll.Id == payrollId);
    }

    public async Task<List<PayrollDetail>> GetPayrollDetailEmployeesAsync(int payrollId)
    {
        return await _db.PayrollDetails
            .AsNoTracking()
            .Where(detail => detail.PayrollId == payrollId)
            .Select(d => new PayrollDetail
            {
                EmployeeId = d.EmployeeId,
            })
            .ToListAsync();
    }

    private async Task<IQueryable<PayrollDetail>> Search(string searchTerm, IQueryable<PayrollDetail> query)
    {
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(detail =>
                detail.Employee.User.Person.FirstName.Contains(searchTerm) ||
                detail.Employee.User.Person.LastName.Contains(searchTerm));
        }
        return query;
    }

    public async Task<PayrollDetailsResultModel> GetPayrollDetailsAsync(int payrollId,
        PayrollDetailStatus? status,
        string searchTerm = "", int page = 1,
        int pageSize = 10, int? employeeId = null)
    {

        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.PayrollDetails
            .Where(detail => detail.PayrollId == payrollId);

        if (employeeId.HasValue)
        {
            var scopedEmployeeId = employeeId.Value;
            query = query.Where(detail => detail.EmployeeId == scopedEmployeeId);
        }

        if (status.HasValue)
        {
            query = query.Where(detail => detail.Status == status.Value);
        }


        query = await Search(searchTerm, query);

        var totalCount = await query.CountAsync();
        var paidCount = await query.CountAsync(detail => detail.Status == PayrollDetailStatus.Paid);
        var unpaidCount = await query.CountAsync(detail => detail.Status == PayrollDetailStatus.Unpaid);

        var details = await query
            .AsNoTracking()
            .OrderBy(detail => detail.Employee.User.Person.FirstName)
            .ThenBy(detail => detail.Employee.User.Person.LastName)
            .Select(detail => new PayrollDetailModel
            {
                PayrollDetailId = detail.Id,
                EmployeeId = detail.EmployeeId,
                RepairEarnings = detail.RepairEarnings,
                MonthlySalary = detail.MonthlySalary,
                FullName = detail.Employee.User.Person.FirstName + " " + detail.Employee.User.Person.LastName,
                CompensationType = detail.Employee.EmployeeCompensations
                    .Select(compensation => (CompensationType?)compensation.CompensationType)
                    .FirstOrDefault(),
                Bonus = detail.Bonuses,
                Deductions = detail.Deductions,
                NetTotal = detail.NetAmount,
                Status = detail.Status
            })
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PayrollDetailsResultModel
        {
            Details = details,
            TotalCount = totalCount,
            PaidCount = paidCount,
            UnpaidCount = unpaidCount
        };
    }



    public async Task<bool> UpdateExisitingPayrollDetail(int payrollId, List<PayrollEmployeeEarningModel> employeeEarnings)
    {
        if (payrollId <= 0 || employeeEarnings is null || employeeEarnings.Count == 0)
            return false;

        var payrollDetails = await _db.PayrollDetails
            .Where(detail => detail.PayrollId == payrollId)
            .ToListAsync();

        if (payrollDetails.Count == 0)
            return false;

        await _db.PayrollDetails.AddRangeAsync(employeeEarnings.Select(earning => new PayrollDetail
        {
            PayrollId = payrollId,
            EmployeeId = earning.EmployeeId,
            RepairEarnings = decimal.Round(earning.RepairEarnings, 2),
            MonthlySalary = decimal.Round(earning.MonthlySalary, 2),
            Bonuses = 0,
            Deductions = 0,
            NetAmount = decimal.Round(earning.RepairEarnings + earning.MonthlySalary, 2),
            Status = PayrollDetailStatus.Unpaid,
            CreatedAt = DateTime.UtcNow
        }));

        return await _db.SaveChangesAsync() > 0;
    }


    public async Task<PayrollStatisticsModel?> GetPayrollStatisticsAsync(int payrollId, int? employeeId = null)
    {
        var source = _db.PayrollDetails.Where(detail => detail.PayrollId == payrollId);
        if (employeeId.HasValue)
        {
            var scopedEmployeeId = employeeId.Value;
            source = source.Where(detail => detail.EmployeeId == scopedEmployeeId);
        }

        return await source
            .GroupBy(detail => detail.PayrollId)
            .Select(group => new PayrollStatisticsModel
            {
                ActivePersonnel = 
                     group.Select(d => d.EmployeeId)
                    .Distinct()
                    .Count(),
                TotalNetPayroll = group.Sum(d => d.NetAmount),
                PaidCount = group.Count(d => d.Status == PayrollDetailStatus.Paid),
                Remaining = group
                    .Where(d => d.Status == PayrollDetailStatus.Unpaid)
                    .Sum(d => d.NetAmount)
            })
            .FirstOrDefaultAsync();
    }



    public async Task<PayrollDetail?> GetPayrollDetailByPayrollId(int payrollDetailId, int employeeId)
    {
        return await _db.PayrollDetails
            .Where(detail => detail.Id == payrollDetailId && detail.EmployeeId == employeeId)
            .FirstOrDefaultAsync();
    }
}
