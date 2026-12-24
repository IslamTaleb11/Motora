using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

public sealed class RepairOrderAmendmentAdditionalHoursRepository
{
    private readonly AppDbContext _db;

    public RepairOrderAmendmentAdditionalHoursRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<RepairOrderAmendmentServiceEmployeeAdditionalHour?> GetByIdAsync(int id)
    {
        return _db.RepairOrderAmendmentServiceEmployeeAdditionalHours
            .FirstOrDefaultAsync(request => request.Id == id);
    }

    public Task<List<RepairOrderAmendmentServiceEmployeeAdditionalHour>> GetByAssignmentAsync(int assignmentId)
    {
        return _db.RepairOrderAmendmentServiceEmployeeAdditionalHours.AsNoTracking()
            .Where(request => request.RepairOrderAmendmentServiceEmployeeId == assignmentId)
            .OrderByDescending(request => request.CreatedAt)
            .ThenByDescending(request => request.Id)
            .ToListAsync();
    }

    public async Task<(List<RepairOrderAmendmentAdditionalHoursListModel> Items, int TotalCount)> GetRequestsAsync(
        string? searchTerm,
        byte? status,
        DateTime? dateFrom,
        DateTime? dateToExclusive,
        int page,
        int pageSize,
        int? employeeId = null)
    {
        var query = _db.RepairOrderAmendmentServiceEmployeeAdditionalHours
            .AsNoTracking()
            .AsQueryable();

        if (employeeId.HasValue)
        {
            var scopedEmployeeId = employeeId.Value;
            query = query.Where(hour => hour.AmendmentServiceEmployee.EmployeeId == scopedEmployeeId);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var pattern = $"%{searchTerm.Trim()}%";
            query = query.Where(hour =>
                EF.Functions.Like(hour.AmendmentServiceEmployee.Employee.User.Person.FirstName + " " +
                                  hour.AmendmentServiceEmployee.Employee.User.Person.LastName, pattern) ||
                EF.Functions.Like(hour.AmendmentServiceEmployee.AmendmentService.Amendment.RepairOrder.OrderNumber, pattern) ||
                EF.Functions.Like(hour.AmendmentServiceEmployee.AmendmentService.Amendment.RepairOrder.VehicleInspection.VehicleCheckIn.Vehicle.Company.CompanyName, pattern) ||
                EF.Functions.Like(hour.AmendmentServiceEmployee.AmendmentService.Amendment.RepairOrder.VehicleInspection.VehicleCheckIn.Vehicle.Model.ModelName, pattern) ||
                EF.Functions.Like(hour.AmendmentServiceEmployee.AmendmentService.Amendment.RepairOrder.VehicleInspection.VehicleCheckIn.Vehicle.PlateNumber, pattern) ||
                EF.Functions.Like(hour.AmendmentServiceEmployee.AmendmentService.Service.Name, pattern));
        }

        if (status.HasValue)
            query = query.Where(hour => hour.Status == status.Value);

        if (dateFrom.HasValue)
            query = query.Where(hour => hour.CreatedAt >= dateFrom.Value);

        if (dateToExclusive.HasValue)
            query = query.Where(hour => hour.CreatedAt < dateToExclusive.Value);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(hour => hour.CreatedAt)
            .ThenByDescending(hour => hour.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(hour => new RepairOrderAmendmentAdditionalHoursListModel
            {
                Id = hour.Id,
                EmployeeName = hour.AmendmentServiceEmployee.Employee.User.Person.FirstName + " " +
                               hour.AmendmentServiceEmployee.Employee.User.Person.LastName,
                RepairOrderNumber = hour.AmendmentServiceEmployee.AmendmentService.Amendment.RepairOrder.OrderNumber,
                VehicleCompany = hour.AmendmentServiceEmployee.AmendmentService.Amendment.RepairOrder.VehicleInspection.VehicleCheckIn.Vehicle.Company.CompanyName,
                VehicleModel = hour.AmendmentServiceEmployee.AmendmentService.Amendment.RepairOrder.VehicleInspection.VehicleCheckIn.Vehicle.Model.ModelName,
                PlateNumber = hour.AmendmentServiceEmployee.AmendmentService.Amendment.RepairOrder.VehicleInspection.VehicleCheckIn.Vehicle.PlateNumber,
                ServiceName = hour.AmendmentServiceEmployee.AmendmentService.Service.Name,
                AllocatedHours = hour.AmendmentServiceEmployee.AllocatedStandardLaborHours,
                ActualWorkingSeconds = _db.RepairOrderAmendmentServiceEmployeeWorkSessions
                    .Where(session => session.RepairOrderAmendmentServiceEmployeeId == hour.RepairOrderAmendmentServiceEmployeeId)
                    .Sum(session => EF.Functions.DateDiffSecond(session.StartedAt, session.EndedAt ?? DateTime.UtcNow)),
                RequestedHours = hour.RequestedHours,
                ApprovedHours = hour.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Approved ||
                                hour.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.PartiallyApproved
                    ? hour.ApprovedHours
                    : null,
                Reason = hour.Reason,
                Status = hour.Status,
                RequestedAt = hour.CreatedAt
            })
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(int PendingRequests, int ApprovedRequests, int PartiallyApprovedRequests, int RejectedRequests, decimal ApprovedAdditionalHours)> GetStatisticsAsync(int? employeeId = null)
    {
        var source = _db.RepairOrderAmendmentServiceEmployeeAdditionalHours.AsQueryable();
        if (employeeId.HasValue)
        {
            var scopedEmployeeId = employeeId.Value;
            source = source.Where(hour => hour.AmendmentServiceEmployee.EmployeeId == scopedEmployeeId);
        }

        var statistics = await source
            .GroupBy(_ => 1)
            .Select(group => new
            {
                PendingRequests = group.Count(hour => hour.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Pending),
                ApprovedRequests = group.Count(hour => hour.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Approved),
                PartiallyApprovedRequests = group.Count(hour => hour.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.PartiallyApproved),
                RejectedRequests = group.Count(hour => hour.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Rejected),
                ApprovedAdditionalHours = group.Sum(hour => hour.ApprovedHours ?? 0m)
            })
            .SingleOrDefaultAsync();

        return statistics is null
            ? (0, 0, 0, 0, 0m)
            : (statistics.PendingRequests, statistics.ApprovedRequests, statistics.PartiallyApprovedRequests,
                statistics.RejectedRequests, statistics.ApprovedAdditionalHours);
    }

    public async Task<bool> CreateAsync(RepairOrderAmendmentServiceEmployeeAdditionalHour request)
    {
        await _db.RepairOrderAmendmentServiceEmployeeAdditionalHours.AddAsync(request);
        return await _db.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateAsync(RepairOrderAmendmentServiceEmployeeAdditionalHour request)
    {
        return await _db.SaveChangesAsync() > 0;
    }
}
