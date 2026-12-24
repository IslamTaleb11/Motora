using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

public sealed class RepairOrderEmployeeEarningRepository
{
    private readonly AppDbContext _db;

    public RepairOrderEmployeeEarningRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<bool> RepairOrderExistsAsync(int repairOrderId)
    {
        return _db.RepairOrders.AsNoTracking()
            .AnyAsync(order => order.Id == repairOrderId);
    }

    public Task<bool> EmployeeExistsAsync(int employeeId)
    {
        return _db.Employees.AsNoTracking()
            .AnyAsync(employee => employee.Id == employeeId);
    }

    public Task<bool> ExistsAsync(int repairOrderId, int employeeId)
    {
        return _db.RepairOrderEmployeeEarnings.AsNoTracking()
            .AnyAsync(earning => earning.RepairOrderId == repairOrderId && earning.EmployeeId == employeeId);
    }

    public Task<bool> ExistsByIdAsync(int id)
    {
        return _db.RepairOrderEmployeeEarnings.AsNoTracking()
            .AnyAsync(earning => earning.Id == id);
    }

    public async Task<List<EmployeeMonthlyEarningModel>> CalculateMonthlyEarningsAsync(
        DateTime monthStart,
        DateTime monthEnd)
    {
        var earningTotals = await _db.RepairOrderEmployeeEarnings
            .AsNoTracking()
            .Where(earning => earning.IsActive &&
                              earning.FinalizedAt >= monthStart &&
                              earning.FinalizedAt < monthEnd)
            .GroupBy(earning => earning.EmployeeId)
            .Select(group => new
            {
                EmployeeId = group.Key,
                MonthTotalEarnings = group.Sum(earning => earning.TotalEarnings),
            })
            .ToListAsync();

        if (earningTotals.Count == 0)
            return new List<EmployeeMonthlyEarningModel>();

        var employeeIds = earningTotals.Select(earning => earning.EmployeeId).ToList();
        var employees = await _db.Employees
            .AsNoTracking()
            .Where(employee => employeeIds.Contains(employee.Id))
            .Select(employee => new EmployeeMonthlyEarningModel
            {
                EmployeeId = employee.Id,
                FullName = employee.User.Person.FirstName + " " + employee.User.Person.LastName,
                RoleName = employee.Role.Name,
                CompensationType = employee.EmployeeCompensations
                    .OrderByDescending(compensation => compensation.UpdatedAt)
                    .Select(compensation => (byte?)compensation.CompensationType)
                    .FirstOrDefault() ?? 0,
                MonthlySalary = employee.EmployeeCompensations
                    .Where(compensation => compensation.CompensationType == (byte)CompensationType.MonthlySalary)
                    .OrderByDescending(compensation => compensation.UpdatedAt)
                    .Select(compensation => (decimal?)compensation.Amount)
                    .FirstOrDefault() ?? 0m
            })
            .ToListAsync();

        var earningTotalsByEmployeeId = earningTotals.ToDictionary(earning => earning.EmployeeId);

        foreach (var employee in employees)
        {
            employee.MonthTotalEarnings = earningTotalsByEmployeeId[employee.EmployeeId].MonthTotalEarnings;
        }


        return employees;
    }

    public async Task<bool> CreateAsync(
        List<RepairOrderEmployeeEarning> earnings)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            await _db.RepairOrderEmployeeEarnings.AddRangeAsync(earnings);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> UpdateAndCreateAsync(
        List<RepairOrderEmployeeEarning> earnings)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            foreach (var earning in earnings)
            {
                var existingEarning = await _db.RepairOrderEmployeeEarnings
                    .Include(e => e.Details)
                    .FirstOrDefaultAsync(e => e.RepairOrderId == earning.RepairOrderId && e.EmployeeId == earning.EmployeeId);
                if (existingEarning != null)
                {
                    // Update existing earning
                    existingEarning.TotalEarnings += earning.TotalEarnings;
                    existingEarning.FinalizedAt = earning.FinalizedAt;
                    existingEarning.IsActive = earning.IsActive;

                    // Add new details
                    foreach (var detail in earning.Details)
                    {
                        detail.RepairOrderEmployeeEarningId = existingEarning.Id;
                        _db.RepairOrderEmployeeEarningDetails.Add(detail);
                    }
                }
                else
                {
                    // Create new earning
                    await _db.RepairOrderEmployeeEarnings.AddAsync(earning);
                }
            }
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
