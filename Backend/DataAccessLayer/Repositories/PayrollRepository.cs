using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public sealed class PayrollRepository
{
    private readonly AppDbContext _db;

    public PayrollRepository(AppDbContext db)
    {
        _db = db;
    }


    public async Task<bool> CreatePayroll(DateOnly PeriodStart)
    {
        var payroll = new Payroll
        {
            PeriodStart = PeriodStart,
            PayrollNumber = Guid.NewGuid().ToString(),
            PeriodEnd = PeriodStart.AddMonths(1).AddDays(-1),
            Status = (byte)Shared.Enums.PayrollStatus.Draft
        };

        await _db.Payrolls.AddAsync(payroll);

        await _db.SaveChangesAsync();

        payroll.PayrollNumber =
        $"PAY-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{payroll.Id:D5}";

        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<bool> PayrollExistsAsync(DateOnly periodStart)
    {
        return await _db.Payrolls.AsNoTracking()
            .AnyAsync(payroll => payroll.PeriodStart == periodStart);
    }

    public async Task<Payroll?> GetByPeriodStartAsync(DateOnly periodStart)
    {
        return await _db.Payrolls
            .AsNoTracking()
            .FirstOrDefaultAsync(payroll => payroll.PeriodStart == periodStart);
    }
}
