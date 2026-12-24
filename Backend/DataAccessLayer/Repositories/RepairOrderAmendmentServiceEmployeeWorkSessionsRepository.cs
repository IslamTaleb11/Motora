using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public sealed class RepairOrderAmendmentServiceEmployeeWorkSessionsRepository
{
    private readonly AppDbContext _db;

    public RepairOrderAmendmentServiceEmployeeWorkSessionsRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<RepairOrderAmendmentServiceEmployeeWorkSession>> GetByAssignmentAsync(int assignmentId)
    {
        return _db.RepairOrderAmendmentServiceEmployeeWorkSessions.AsNoTracking()
            .Where(session => session.RepairOrderAmendmentServiceEmployeeId == assignmentId)
            .OrderByDescending(session => session.StartedAt)
            .ToListAsync();
    }

    public Task<RepairOrderAmendmentServiceEmployeeWorkSession?> GetActiveAsync(int assignmentId)
    {
        return _db.RepairOrderAmendmentServiceEmployeeWorkSessions
            .FirstOrDefaultAsync(session => session.RepairOrderAmendmentServiceEmployeeId == assignmentId && session.EndedAt == null);
    }

    public async Task<decimal> GetTotalWorkingHoursAsync(int assignmentId)
    {
        var totalSeconds = await _db.RepairOrderAmendmentServiceEmployeeWorkSessions
            .Where(session => session.RepairOrderAmendmentServiceEmployeeId == assignmentId)
            .SumAsync(session => EF.Functions.DateDiffSecond(
                session.StartedAt,
                session.EndedAt ?? DateTime.UtcNow));

        return totalSeconds / 3600.0m;
    }

    public Task<bool> HasEmployeeActiveSessionAsync(int employeeId)
    {
        return _db.RepairOrderAmendmentServiceEmployeeWorkSessions
            .AnyAsync(session => session.AmendmentServiceEmployee.EmployeeId == employeeId && session.EndedAt == null);
    }

    public async Task<bool> ToggleAsync(
        RepairOrderAmendmentServiceEmployee assignment,
        int employeeId,
        byte workStatus)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            var activeSession = await GetActiveAsync(assignment.Id);
            var now = DateTime.UtcNow;

            if (activeSession is null)
            {
                if (await HasEmployeeActiveSessionAsync(assignment.EmployeeId))
                    return false;

                await _db.RepairOrderAmendmentServiceEmployeeWorkSessions.AddAsync(new RepairOrderAmendmentServiceEmployeeWorkSession
                {
                    RepairOrderAmendmentServiceEmployeeId = assignment.Id,
                    StartedAt = now,
                    StartedById = employeeId,
                    CreatedAt = now
                });
            }
            else
            {
                activeSession.EndedAt = now;
                activeSession.EndedById = employeeId;
            }

            assignment.WorkStatus = workStatus;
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
