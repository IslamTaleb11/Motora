using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

public sealed class RepairOrderAmendmentRepository
{
    private readonly AppDbContext _db;

    public RepairOrderAmendmentRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<bool> RepairOrderExistsAsync(int repairOrderId)
    {
        return _db.RepairOrders.AsNoTracking().AnyAsync(order => order.Id == repairOrderId);
    }

    public Task<bool> IsEmployeeAssignedToRepairOrderAsync(int repairOrderId, int employeeId)
    {
        return _db.RepairOrderServiceEmployees
            .AsNoTracking()
            .AnyAsync(assignment => assignment.EmployeeId == employeeId &&
                                    assignment.RepairOrderService.RepairOrderId == repairOrderId);
    }

    public Task<byte?> GetRepairOrderStatusAsync(int repairOrderId)
    {
        return _db.RepairOrders.AsNoTracking()
            .Where(order => order.Id == repairOrderId)
            .Select(order => (byte?)order.Status)
            .FirstOrDefaultAsync();
    }

    public Task<bool> HasActiveWorkSessionsAsync(int repairOrderId)
    {
        return _db.RepairOrderAmendmentServiceEmployeeWorkSessions.AnyAsync(session =>
            session.AmendmentServiceEmployee.AmendmentService.Amendment.RepairOrderId == repairOrderId &&
            (session.EndedAt == null ||
             session.AmendmentServiceEmployee.WorkStatus !=
             (byte)RepairOrderServiceEmployeeWorkStatus.Completed));
    }

    public Task<bool> HasPendingAdditionalHoursAsync(int repairOrderId)
    {
        return _db.RepairOrderAmendmentServiceEmployeeAdditionalHours.AnyAsync(request =>
            request.AmendmentServiceEmployee.AmendmentService.Amendment.RepairOrderId == repairOrderId &&
            request.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Pending);
    }

    public async Task<decimal> GetAcceptedAdditionalHoursAsync(int amendmentServiceEmployeeId)
    {
        return await _db.RepairOrderAmendmentServiceEmployeeAdditionalHours
            .Where(request =>
                request.RepairOrderAmendmentServiceEmployeeId == amendmentServiceEmployeeId &&
                request.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Approved)
            .SumAsync(request => (decimal?)request.ApprovedHours) ?? 0m;
    }

    public Task<List<CompletedRepairOrderAmendmentServiceEmployeeModel>>
        GetCompletedRepairOrderAmendmentServiceEmployeesAsync(int repairOrderId)
    {
        return _db.RepairOrderAmendmentServiceEmployees
            .AsNoTracking()
            .Where(assignment =>
                assignment.AmendmentService.Amendment.RepairOrderId == repairOrderId &&
                assignment.WorkStatus == (byte)RepairOrderServiceEmployeeWorkStatus.Completed)
            .Select(assignment => new CompletedRepairOrderAmendmentServiceEmployeeModel
            {
                Id = assignment.Id,
                RepairOrderAmendmentServiceId = assignment.RepairOrderAmendmentServiceId,
                EmployeeId = assignment.EmployeeId,
                EmployeeName = assignment.Employee.User.Person.FirstName + " " +
                               assignment.Employee.User.Person.LastName,
                ServiceName = assignment.AmendmentService.Service.Name,
                CompensationType = assignment.CompensationType,
                CompensationRate = assignment.CompensationRate,
                AllocatedHours = assignment.AllocatedStandardLaborHours,
                WorkingStatus = assignment.WorkStatus,
                WorkingDuration = _db.RepairOrderAmendmentServiceEmployeeWorkSessions
                    .Where(session => session.RepairOrderAmendmentServiceEmployeeId == assignment.Id)
                    .Sum(session => EF.Functions.DateDiffSecond(
                        session.StartedAt,
                        session.EndedAt ?? DateTime.UtcNow)) / 3600.0m,
                AdditionalWorkingHours = _db.RepairOrderAmendmentServiceEmployeeAdditionalHours
                    .Where(request => request.RepairOrderAmendmentServiceEmployeeId == assignment.Id &&
                                      request.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Approved)
                    .Sum(request => (decimal?)request.ApprovedHours) ?? 0m
            })
            .ToListAsync();
    }

    public Task<bool> ExistsForRepairOrderAsync(int repairOrderId)
    {
        return _db.RepairOrderAmendments.AsNoTracking()
            .AnyAsync(amendment => amendment.RepairOrderId == repairOrderId);
    }

    public Task<RepairOrderAmendment?> GetByIdAsync(int id)
    {
        return QueryWithChildren()
            .FirstOrDefaultAsync(amendment => amendment.Id == id);
    }

    public Task<RepairOrderAmendment?> GetByRepairOrderIdAsync(int repairOrderId)
    {
        return QueryWithChildren()
            .FirstOrDefaultAsync(amendment => amendment.RepairOrderId == repairOrderId);
    }

    public async Task<(List<RepairOrderAmendment> Items, int TotalCount)> GetByRepairOrderIdPagedAsync(
        int repairOrderId, int page, int pageSize)
    {
        var query = QueryWithChildren()
            .AsNoTracking()
            .Where(amendment => amendment.RepairOrderId == repairOrderId);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(amendment => amendment.CreatedAt)
            .ThenByDescending(amendment => amendment.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public Task<byte?> GetStatusAsync(int id)
    {
        return _db.RepairOrderAmendments.AsNoTracking()
            .Where(amendment => amendment.Id == id)
            .Select(amendment => (byte?)amendment.Status)
            .FirstOrDefaultAsync();
    }

    public Task<int> UpdateStatusIfApprovalPendingAsync(int id, byte status, DateTime updatedAt)
    {
        return _db.RepairOrderAmendments
            .Where(amendment => amendment.Id == id && amendment.Status == (byte)Shared.Enums.RepairOrderStatus.ApprovalPending)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(amendment => amendment.Status, status)
                .SetProperty(amendment => amendment.UpdatedAt, updatedAt));
    }

    public async Task<bool> AcceptIfApprovalPendingAsync(int id, DateTime updatedAt)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var affectedRows = await _db.RepairOrderAmendments
                .Where(amendment => amendment.Id == id && amendment.Status == (byte)Shared.Enums.RepairOrderStatus.ApprovalPending)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(amendment => amendment.Status, (byte)Shared.Enums.RepairOrderStatus.Accepted)
                    .SetProperty(amendment => amendment.UpdatedAt, updatedAt));

            if (affectedRows != 1)
            {
                await transaction.RollbackAsync();
                return false;
            }

            await _db.StockReservations
                .Where(reservation => reservation.RepairOrderAmendmentPart != null
                    && reservation.RepairOrderAmendmentPart.AmendmentId == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(reservation => reservation.Status, Shared.Enums.StockReservationStatus.Active));

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public Task<int> CountActivePartsAsync(List<int> partIds)
    {
        return _db.Parts.AsNoTracking()
            .CountAsync(part => part.IsActive && partIds.Contains(part.Id));
    }

    public Task<int> CountActiveServicesAsync(List<int> serviceIds)
    {
        return _db.Services.AsNoTracking()
            .CountAsync(service => service.IsActive && serviceIds.Contains(service.Id));
    }

    public Task<List<RepairOrderAmendmentService>> GetServicesAsync(List<int> ids)
    {
        return _db.RepairOrderAmendmentServices.AsNoTracking()
            .Where(service => ids.Contains(service.Id))
            .ToListAsync();
    }

    public Task<List<Employee>> GetEmployeesAsync(List<int> ids)
    {
        return _db.Employees.AsNoTracking()
            .Where(employee => ids.Contains(employee.Id))
            .ToListAsync();
    }

    public Task<RepairOrderAmendmentServiceEmployee?> GetAssignmentAsync(int id)
    {
        return _db.RepairOrderAmendmentServiceEmployees
            .Include(assignment => assignment.Employee)
                .ThenInclude(employee => employee.User)
                    .ThenInclude(user => user.Person)
            .Include(assignment => assignment.AmendmentService)
                .ThenInclude(amendmentService => amendmentService.Amendment)
            .FirstOrDefaultAsync(assignment => assignment.Id == id);
    }

    public Task<bool> AssignmentExistsAsync(int amendmentServiceId, int employeeId)
    {
        return _db.RepairOrderAmendmentServiceEmployees.AsNoTracking()
            .AnyAsync(assignment => assignment.RepairOrderAmendmentServiceId == amendmentServiceId && assignment.EmployeeId == employeeId);
    }

    public async Task CreateAssignmentsAsync(List<RepairOrderAmendmentServiceEmployee> assignments)
    {
        await _db.RepairOrderAmendmentServiceEmployees.AddRangeAsync(assignments);
        await _db.SaveChangesAsync();
    }

    public async Task<RepairOrderAmendment> CreateAsync(
        RepairOrderAmendment amendment,
        List<RepairOrderAmendmentPart> parts,
        List<RepairOrderAmendmentService> services,
        List<StockReservation> stockReservations)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            await _db.RepairOrderAmendments.AddAsync(amendment);
            await _db.SaveChangesAsync();

            foreach (var part in parts)
                part.AmendmentId = amendment.Id;
            foreach (var service in services)
                service.AmendmentId = amendment.Id;

            await _db.RepairOrderAmendmentParts.AddRangeAsync(parts);
            await _db.RepairOrderAmendmentServices.AddRangeAsync(services);
            await _db.SaveChangesAsync();

            foreach (var reservation in stockReservations)
            {
                var part = parts.FirstOrDefault(p => p.PartId == reservation.PartId);
                if (part == null)
                    throw new InvalidOperationException(
                        $"No RepairOrderAmendmentPart found for PartId {reservation.PartId}");

                reservation.RepairOrderAmendmentPartId = part.Id;
            }

            await _db.StockReservations.AddRangeAsync(stockReservations);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return amendment;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(
        RepairOrderAmendment amendment,
        IReadOnlyCollection<RepairOrderAmendmentPart> parts,
        IReadOnlyCollection<RepairOrderAmendmentService> services)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            var submittedPartIds = parts.Select(part => part.PartId).ToHashSet();
            var submittedServiceIds = services.Select(service => service.ServiceId).ToHashSet();

            var removedParts = amendment.Parts
                .Where(part => !submittedPartIds.Contains(part.PartId))
                .ToList();
            var removedPartIds = removedParts.Select(part => part.Id).ToList();

            if (removedPartIds.Count > 0)
            {
                var reservationsToRemove = await _db.StockReservations
                    .Where(reservation => reservation.RepairOrderAmendmentPartId.HasValue
                        && removedPartIds.Contains(reservation.RepairOrderAmendmentPartId.Value))
                    .ToListAsync();
                _db.StockReservations.RemoveRange(reservationsToRemove);
            }

            _db.RepairOrderAmendmentParts.RemoveRange(removedParts);
            _db.RepairOrderAmendmentServices.RemoveRange(amendment.Services
                .Where(service => !submittedServiceIds.Contains(service.ServiceId)));

            var existingAmendmentPartIds = amendment.Parts
                .Where(part => submittedPartIds.Contains(part.PartId))
                .Select(part => part.Id)
                .ToList();
            var existingReservations = existingAmendmentPartIds.Count > 0
                ? await _db.StockReservations
                    .Where(reservation => reservation.RepairOrderAmendmentPartId.HasValue
                        && existingAmendmentPartIds.Contains(reservation.RepairOrderAmendmentPartId.Value))
                    .ToListAsync()
                : new List<StockReservation>();

            foreach (var part in parts)
            {
                var existing = amendment.Parts.FirstOrDefault(item => item.PartId == part.PartId);
                if (existing is null)
                {
                    part.AmendmentId = amendment.Id;
                    await _db.RepairOrderAmendmentParts.AddAsync(part);
                }
                else
                {
                    existing.Quantity = part.Quantity;
                    existing.UnitPrice = part.UnitPrice;
                    existing.TotalPrice = part.TotalPrice;

                    var reservation = existingReservations.FirstOrDefault(r => r.RepairOrderAmendmentPartId == existing.Id);
                    if (reservation != null)
                    {
                        reservation.Quantity = part.Quantity;
                    }
                    else
                    {
                        await _db.StockReservations.AddAsync(new StockReservation
                        {
                            PartId = existing.PartId,
                            RepairOrderAmendmentPartId = existing.Id,
                            Quantity = part.Quantity,
                            Status = Shared.Enums.StockReservationStatus.Pending,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }
            }

            foreach (var service in services)
            {
                var existing = amendment.Services.FirstOrDefault(item => item.ServiceId == service.ServiceId);
                if (existing is null)
                {
                    service.AmendmentId = amendment.Id;
                    await _db.RepairOrderAmendmentServices.AddAsync(service);
                }
                else
                {
                    existing.Quantity = service.Quantity;
                    existing.UnitPrice = service.UnitPrice;
                    existing.TotalPrice = service.TotalPrice;
                }
            }

            await _db.SaveChangesAsync();

            var newlyInsertedParts = amendment.Parts
                .Where(p => submittedPartIds.Contains(p.PartId)
                    && !existingAmendmentPartIds.Contains(p.Id))
                .ToList();

            if (newlyInsertedParts.Count > 0)
            {
                var newReservations = newlyInsertedParts.Select(part => new StockReservation
                {
                    PartId = part.PartId,
                    RepairOrderAmendmentPartId = part.Id,
                    Quantity = part.Quantity,
                    Status = Shared.Enums.StockReservationStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                }).ToList();

                await _db.StockReservations.AddRangeAsync(newReservations);
                await _db.SaveChangesAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private IQueryable<RepairOrderAmendment> QueryWithChildren()
    {
        return _db.RepairOrderAmendments
            .Include(amendment => amendment.Parts)
                .ThenInclude(part => part.Part)
            .Include(amendment => amendment.Services)
                .ThenInclude(service => service.Service)
            .Include(amendment => amendment.Services)
                .ThenInclude(service => service.Employees)
                    .ThenInclude(employee => employee.Employee)
                        .ThenInclude(employee => employee.User)
                            .ThenInclude(user => user.Person);
    }
}
