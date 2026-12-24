using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;
using System.Security.Authentication.ExtendedProtection;

namespace DataAccessLayer.Repositories;

public sealed class RepairOrderRepository
{
    private readonly AppDbContext _db;
    private readonly StockReservationRepository _stockReservationRepository;
    private readonly VehicleRepairRepository _vehicleRepairRepository;

    public RepairOrderRepository(
        AppDbContext db,
        StockReservationRepository stockReservationRepository,
        VehicleRepairRepository vehicleRepairRepository)
    {
        _db = db;
        _stockReservationRepository = stockReservationRepository;
        _vehicleRepairRepository = vehicleRepairRepository;
    }

    public Task<int?> GetVehicleInspectionStatusAsync(int vehicleInspectionId)
    {
        return _db.VehicleInspections
            .AsNoTracking()
            .Where(inspection => inspection.Id == vehicleInspectionId)
            .Select(inspection => (int?)inspection.Status)
            .FirstOrDefaultAsync();
    }

    public Task<bool> RepairOrderExistsForVehicleInspectionAsync(int vehicleInspectionId)
    {
        return _db.RepairOrders
            .AsNoTracking()
            .AnyAsync(order => order.VehicleInspectionId == vehicleInspectionId);
    }

    public Task<bool> RepairOrderExistsAsync(int repairOrderId)
    {
        return _db.RepairOrders
            .AsNoTracking()
            .AnyAsync(order => order.Id == repairOrderId);
    }

    public Task<bool> IsEmployeeAssignedToRepairOrderAsync(int repairOrderId, int employeeId)
    {
        return _db.RepairOrderServiceEmployees
            .AsNoTracking()
            .AnyAsync(assignment => assignment.EmployeeId == employeeId &&
                                    assignment.RepairOrderService.RepairOrderId == repairOrderId);
    }

    public Task<bool> HasPendingAdditionalHoursAsync(int repairOrderId)
    {
        return _db.RepairOrderServiceEmployeeAdditionalHours.AnyAsync(request =>
            request.RepairOrderServiceEmployee.RepairOrderService.RepairOrderId == repairOrderId &&
            request.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Pending);
    }

    public Task<byte?> GetStatusAsync(int id)
    {
        return _db.RepairOrders
            .AsNoTracking()
            .Where(order => order.Id == id)
            .Select(order => (byte?)order.Status)
            .FirstOrDefaultAsync();
    }

    public Task<int> UpdateStatusIfApprovalPendingAsync(
        int id,
        byte status,
        DateTime updatedAt)
    {
        return _db.RepairOrders
            .Where(order => order.Id == id &&
                            order.Status == (byte)RepairOrderStatus.ApprovalPending)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(order => order.Status, status)
                .SetProperty(order => order.UpdatedAt, updatedAt));
    }

    public async Task<(int TotalOrders, int ApprovalPending, int Accepted, int Rejected, int Cancelled)>
        GetStatisticsAsync(int? assignedEmployeeId = null)
    {
        var pending = (byte)RepairOrderStatus.ApprovalPending;
        var accepted = (byte)RepairOrderStatus.Accepted;
        var rejected = (byte)RepairOrderStatus.Rejected;
        var cancelled = (byte)RepairOrderStatus.Cancelled;

        var source = _db.RepairOrders.AsNoTracking();
        if (assignedEmployeeId.HasValue)
        {
            var employeeId = assignedEmployeeId.Value;
            source = source.Where(order => order.RepairOrderServices.Any(service =>
                service.RepairOrderServiceEmployees.Any(assignment => assignment.EmployeeId == employeeId)));
        }

        var statistics = await source
            .GroupBy(_ => 1)
            .Select(group => new
            {
                TotalOrders = group.Count(),
                ApprovalPending = group.Count(order => order.Status == pending),
                Accepted = group.Count(order => order.Status == accepted),
                Rejected = group.Count(order => order.Status == rejected),
                Cancelled = group.Count(order => order.Status == cancelled)
            })
            .FirstOrDefaultAsync();

        return statistics is null
            ? (0, 0, 0, 0, 0)
            : (statistics.TotalOrders, statistics.ApprovalPending, statistics.Accepted,
                statistics.Rejected, statistics.Cancelled);
    }

    public async Task<(List<RepairOrderListModel> Items, int TotalCount)> GetPagedAsync(
        RepairOrderFilter filter, int pageNumber, int pageSize)
    {
        var query = BuildQuery(filter);
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(order => order.CreatedAt)
            .ThenByDescending(order => order.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(order => new RepairOrderListModel
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CustomerFirstName = order.VehicleInspection.VehicleCheckIn.Customer.FirstName,
                CustomerLastName = order.VehicleInspection.VehicleCheckIn.Customer.LastName,
                CustomerPhone = order.VehicleInspection.VehicleCheckIn.Customer.PhoneNumber,
                VehiclePlateNumber = order.VehicleInspection.VehicleCheckIn.Vehicle.PlateNumber,
                VehicleCompanyName = order.VehicleInspection.VehicleCheckIn.Vehicle.Company.CompanyName,
                VehicleModelName = order.VehicleInspection.VehicleCheckIn.Vehicle.Model.ModelName,
                VehicleInspectionId = order.VehicleInspectionId,
                Status = order.Status,
                 IsCompleted = order.VehiclesRepair != null &&
                               order.VehiclesRepair.Status == (byte)VehicleRepairStatus.Completed,
                InvoiceId = order.RepairOrdersInvoice != null ? order.RepairOrdersInvoice.Id : (int?)null,
                TotalPrice = order.TotalPrice,
                CreatedAt = order.CreatedAt,
                Parts = order.RepairOrderParts.Select(part => new RepairOrderPartListModel
                {
                    Id = part.Id,
                    PartId = part.PartId,
                    Quantity = part.Quantity,
                    UnitPrice = part.UnitPrice,
                    TotalPrice = part.TotalPrice,
                    PartName = part.Part.Name
                }).ToList(),
                Services = order.RepairOrderServices.Select(service => new RepairOrderServiceListModel
                {
                    Id = service.Id,
                    ServiceId = service.ServiceId,
                    Quantity = service.Quantity,
                    UnitPrice = service.UnitPrice,
                    TotalPrice = service.TotalPrice,
                    ServiceName = service.Service.Name
                }).ToList(),
                DamageImages = order.VehicleInspection.VehicleCheckIn.VehicleDamageImages.Select(image => new RepairOrderDamageImageListModel
                {
                    ImageUrl = image.ImagePath
                }).ToList()
            })
            .ToListAsync();

        return (items, totalCount);
    }

    private IQueryable<RepairOrder> BuildQuery(RepairOrderFilter filter)
    {
        var query = _db.RepairOrders.AsNoTracking();

        if (filter.Status.HasValue)
            query = query.Where(order => order.Status == (int)filter.Status.Value);

        if (filter.StartDate.HasValue)
            query = query.Where(order => order.CreatedAt >= filter.StartDate.Value.Date);

        if (filter.EndDate.HasValue)
        {
            var endDateExclusive = filter.EndDate.Value.Date.AddDays(1);
            query = query.Where(order => order.CreatedAt < endDateExclusive);
        }

        if (filter.MechanicId.HasValue)
            query = query.Where(order => order.VehicleInspection.MechanicId == filter.MechanicId.Value);

        if (filter.CustomerId.HasValue)
            query = query.Where(order =>
                order.VehicleInspection.VehicleCheckIn.CustomerId == filter.CustomerId.Value);

        if (filter.AssignedEmployeeId.HasValue)
        {
            var assignedEmployeeId = filter.AssignedEmployeeId.Value;
            query = query.Where(order => order.RepairOrderServices.Any(service =>
                service.RepairOrderServiceEmployees.Any(assignment => assignment.EmployeeId == assignedEmployeeId)));
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim();
            query = query.Where(order =>
                order.OrderNumber.Contains(term) ||
                order.VehicleInspection.VehicleCheckIn.Customer.FirstName.Contains(term) ||
                order.VehicleInspection.VehicleCheckIn.Customer.LastName.Contains(term) ||
                (order.VehicleInspection.VehicleCheckIn.Customer.FirstName + " " +
                 order.VehicleInspection.VehicleCheckIn.Customer.LastName).Contains(term) ||
                order.VehicleInspection.VehicleCheckIn.Customer.PhoneNumber.Contains(term) ||
                order.VehicleInspection.VehicleCheckIn.Vehicle.PlateNumber.Contains(term) ||
                order.VehicleInspection.VehicleCheckIn.Vehicle.Company.CompanyName.Contains(term) ||
                order.VehicleInspection.VehicleCheckIn.Vehicle.Model.ModelName.Contains(term));
        }

        return query;
    }

    public Task<int> CountActivePartsAsync(List<int> partIds)
    {
        return _db.Parts
            .AsNoTracking()
            .CountAsync(part => part.IsActive && partIds.Contains(part.Id));
    }

    public Task<int> CountActiveServicesAsync(List<int> serviceIds)
    {
        return _db.Services
            .AsNoTracking()
            .CountAsync(service => service.IsActive && serviceIds.Contains(service.Id));
    }

    public Task<RepairOrder?> GetForUpdateAsync(int id)
    {
        return _db.RepairOrders
            .Include(order => order.RepairOrderParts)
            .Include(order => order.RepairOrderServices)
            .FirstOrDefaultAsync(order => order.Id == id);
    }

    public async Task UpdateAsync(
        RepairOrder order,
        IReadOnlyCollection<RepairOrderPart> parts,
        IReadOnlyCollection<RepairOrderService> services)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            var submittedPartIds = parts.Select(part => part.PartId).ToHashSet();
            var submittedServiceIds = services.Select(service => service.ServiceId).ToHashSet();

            _db.RepairOrderParts.RemoveRange(order.RepairOrderParts
                .Where(part => !submittedPartIds.Contains(part.PartId)));
            _db.RepairOrderServices.RemoveRange(order.RepairOrderServices
                .Where(service => !submittedServiceIds.Contains(service.ServiceId)));

            foreach (var part in parts)
            {
                var existing = order.RepairOrderParts.FirstOrDefault(item => item.PartId == part.PartId);
                if (existing is null)
                {
                    part.RepairOrderId = order.Id;
                    await _db.RepairOrderParts.AddAsync(part);
                }
                else
                {
                    existing.Quantity = part.Quantity;
                    existing.UnitPrice = part.UnitPrice;
                    existing.TotalPrice = part.TotalPrice;
                }
            }

            foreach (var service in services)
            {
                var existing = order.RepairOrderServices.FirstOrDefault(item => item.ServiceId == service.ServiceId);
                if (existing is null)
                {
                    service.RepairOrderId = order.Id;
                    await _db.RepairOrderServices.AddAsync(service);
                }
                else
                {
                    existing.Quantity = service.Quantity;
                    existing.UnitPrice = service.UnitPrice;
                    existing.TotalPrice = service.TotalPrice;
                }
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<RepairOrder> CreateAsync(
        RepairOrder order,
        List<RepairOrderPart> parts,
        List<RepairOrderService> services, List<StockReservation> stockReservations)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            await _db.RepairOrders.AddAsync(order);
            await _db.SaveChangesAsync();

            foreach (var part in parts)
                part.RepairOrderId = order.Id;

            foreach (var service in services)
                service.RepairOrderId = order.Id;

            await _db.RepairOrderParts.AddRangeAsync(parts);
            await _db.RepairOrderServices.AddRangeAsync(services);
            await _db.SaveChangesAsync();


            foreach (var reservation in stockReservations)
            {
                var part = parts.FirstOrDefault(p => p.PartId == reservation.PartId);

                if (part == null)
                    throw new InvalidOperationException(
                        $"No RepairOrderPart found for PartId {reservation.PartId}");

                reservation.RepairOrderPartId = part.Id;
            }

            await _db.StockReservations.AddRangeAsync(stockReservations);

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return order;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public Task<RepairOrder?> GetRepairOrderStatusInfoAsync(int repairOrderId)
    {
        return _db.RepairOrders
            .AsNoTracking()
            .Where(order => order.Id == repairOrderId)
            .Select(order => new RepairOrder
            {
                Id = order.Id,
                Status = order.Status
            })
            .FirstOrDefaultAsync();
    }

    public Task<List<RepairOrderServiceAssignmentInfo>> GetRepairOrderServicesWithLaborHoursAsync(List<int> repairOrderServiceIds)
    {
        return _db.RepairOrderServices
            .AsNoTracking()
            .Where(ros => repairOrderServiceIds.Contains(ros.Id))
            .Select(ros => new RepairOrderServiceAssignmentInfo
            {
                Id = ros.Id,
                RepairOrderId = ros.RepairOrderId,
                StandardLaborHours = ros.Service.StandardLaborHours
            })
            .ToListAsync();
    }

    public Task<List<EmployeeCompensationAssignmentInfo>> GetActiveEmployeesWithCompensationAsync(List<int> employeeIds)
    {
        return _db.Employees
            .AsNoTracking()
            .Where(e => employeeIds.Contains(e.Id))
            .Select(e => new EmployeeCompensationAssignmentInfo
            {
                EmployeeId = e.Id,
                IsActive = e.IsActive,
                CompensationType = e.EmployeeCompensations
                    .Select(c => (byte?)c.CompensationType)
                    .FirstOrDefault(),
                CompensationRate = e.EmployeeCompensations
                    .Select(c => (decimal?)c.Amount)
                    .FirstOrDefault()
            })
            .ToListAsync();
    }

    public Task<List<(int RepairOrderServiceId, int EmployeeId)>> GetExistingServiceEmployeeAssignmentsAsync(List<int> repairOrderServiceIds)
    {
        return _db.RepairOrderServiceEmployees
            .AsNoTracking()
            .Where(x => repairOrderServiceIds.Contains(x.RepairOrderServiceId))
            .Select(x => new ValueTuple<int, int>(x.RepairOrderServiceId, x.EmployeeId))
            .ToListAsync();
    }

    public async Task CreateRepairOrderServiceEmployeesAsync(List<RepairOrderServiceEmployee> assignments)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            await _db.RepairOrderServiceEmployees.AddRangeAsync(assignments);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> UpdateStatusAndCreateServiceEmployeeAssignmentsAsync(
        int repairOrderId,
        byte status,
        List<RepairOrderServiceEmployee> assignments)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            var affectedRows = await _db.RepairOrders
                .Where(order => order.Id == repairOrderId &&
                                order.Status == (byte)RepairOrderStatus.ApprovalPending)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(order => order.Status, status)
                    .SetProperty(order => order.UpdatedAt, DateTime.UtcNow));

            if (affectedRows != 1)
            {
                await transaction.RollbackAsync();
                return false;
            }

            affectedRows = await _stockReservationRepository.ChangeStockReservationStatus(repairOrderId, StockReservationStatus.Active);

            if (affectedRows != 1)
            {
                await transaction.RollbackAsync();
                return false;
            }

            if (!await _db.VehiclesRepairs.AnyAsync(vehicleRepair => vehicleRepair.RepairOrderId == repairOrderId))
            {
                await _vehicleRepairRepository.Create(repairOrderId);
            }

            await _db.RepairOrderServiceEmployees.AddRangeAsync(assignments);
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



    public async Task<List<RepairOrderServiceWithEmployeesModel>> GetRepairOrderServicesAsync(int repairOrderId)
    {
        var result = await _db.RepairOrderServiceEmployees
            .AsNoTracking()
            .Where(se => se.RepairOrderService.RepairOrderId == repairOrderId)
            .GroupBy(se => new
            {
                se.RepairOrderServiceId,
                ServiceName = se.RepairOrderService.Service.Name,
                StandardLaborHours = se.RepairOrderService.Service.StandardLaborHours,
            })
            .Select(g => new RepairOrderServiceWithEmployeesModel
            {
                ServiceName = g.Key.ServiceName,
                StandardLaborHours = g.Key.StandardLaborHours,
                Employees = g.Select(se => new RepairOrderServiceEmployeeModel
                {
                    Id = se.Id,
                    EmployeeName = se.Employee.User.Person.FirstName + " " +
                                   se.Employee.User.Person.LastName,

                    CompensationType = se.CompensationType,
                    CompensationRate = se.CompensationRate,
                    AllocatedHours = se.AllocatedStandardLaborHours,
                    WorkingStatus = se.WorkStatus,
                    WorkingDuration = se.WorkStatus == (byte)RepairOrderServiceEmployeeWorkStatus.NotStarted ? 0 : 
                    _db.RepairOrderServiceEmployeeWorkSessions.Where(ws => ws.RepairOrderServiceEmployeeId == se.Id)
                    .Sum(ws => EF.Functions.DateDiffSecond(ws.StartedAt, ws.EndedAt ?? DateTime.UtcNow)) / 3600.0m

                }).ToList()
            })
            .ToListAsync();

        return result;
    }


    public Task<RepairOrderServiceEmployeeDetailsModel?> GetRepairOrderServiceDetailsAsync(int repairOrderServiceEmployeeId)
    {
        return _db.RepairOrderServiceEmployees
            .AsNoTracking()
            .Where(se => se.Id == repairOrderServiceEmployeeId)
            .Select(se => new RepairOrderServiceEmployeeDetailsModel
            {
                Id = se.Id,
                RepairOrderServiceId = se.RepairOrderServiceId,
                EmployeeId = se.EmployeeId,
                AllocatedStandardLaborHours = se.AllocatedStandardLaborHours,
                WorkStatus = se.WorkStatus,
                CompensationType = se.CompensationType,
                CompensationRate = se.CompensationRate,
                TotalWorkingHours = _db.RepairOrderServiceEmployeeWorkSessions
                    .Where(ws => ws.RepairOrderServiceEmployeeId == se.Id)
                    .Sum(ws => EF.Functions.DateDiffSecond(ws.StartedAt, ws.EndedAt ?? DateTime.UtcNow)) / 3600.0m
            })
            .FirstOrDefaultAsync();
    }
    public async Task<RepairOrderServiceEmployee?> GetRepairOrderServiceEmployee(int id)
    {
        return await _db.RepairOrderServiceEmployees
            .AsNoTracking()
            .Include(se => se.RepairOrderService)
            .FirstOrDefaultAsync(se => se.Id == id) ?? null;
    }

    public Task<bool> RepairOrderServiceEmployeeExistsAsync(int id)
    {
        return _db.RepairOrderServiceEmployees
            .AsNoTracking()
            .AnyAsync(se => se.Id == id);
    }

    public async Task<bool> UpdateRepairOrderServiceEmployeeAsync(RepairOrderServiceEmployee serviceEmployee)
    {
        var affectedRows = await _db.RepairOrderServiceEmployees
            .Where(se => se.Id == serviceEmployee.Id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(se => se.WorkStatus, serviceEmployee.WorkStatus));

        return affectedRows == 1;
    }

    public async Task<RepairOrderServiceEmployeeWorkStatus> GetRepairOrderServiceEmployeeWorkStatusAsync(int id)
    {
        var workStatus = await _db.RepairOrderServiceEmployees
            .Where(se => se.Id == id)
            .Select(se => se.WorkStatus)
            .FirstOrDefaultAsync();

        return (RepairOrderServiceEmployeeWorkStatus)workStatus;
    }

    public async Task<bool> HasActiveWorkSessionsAsync(int repairOrderId)
    {
        var activeWorkSessions = await _db.RepairOrderServiceEmployeeWorkSessions.AnyAsync(rsew => (rsew.EndedAt == null && 
        rsew.RepairOrderServiceEmployee.RepairOrderService.RepairOrderId == repairOrderId) || 
        (rsew.RepairOrderServiceEmployee.WorkStatus != (byte)RepairOrderServiceEmployeeWorkStatus.Completed &&
        rsew.RepairOrderServiceEmployee.RepairOrderService.RepairOrderId == repairOrderId));

        return activeWorkSessions;
    }

    public Task<List<CompletedRepairOrderServiceEmployeeModel>> GetCompletedRepairOrderServiceEmployeesAsync(int repairOrderId)
    {
        return _db.RepairOrderServiceEmployees
            .AsNoTracking()
            .Where(se => se.RepairOrderService.RepairOrderId == repairOrderId && se.WorkStatus == (byte)RepairOrderServiceEmployeeWorkStatus.Completed)
            .Select(se => new CompletedRepairOrderServiceEmployeeModel
            {
                serviceEmployeeId = se.Id,
                RepairOrderServiceId = se.RepairOrderServiceId,
                EmployeeId = se.EmployeeId,
                EmployeeName = se.Employee.User.Person.FirstName + " " +
                               se.Employee.User.Person.LastName,
                ServiceName = se.RepairOrderService.Service.Name,
                CompensationType = se.CompensationType,
                CompensationRate = se.CompensationRate,
                AllocatedHours = se.AllocatedStandardLaborHours,
                WorkingStatus = se.WorkStatus,
                WorkingDuration = _db.RepairOrderServiceEmployeeWorkSessions.Where(ws => ws.RepairOrderServiceEmployeeId == se.Id)
                .Sum(ws => EF.Functions.DateDiffSecond(ws.StartedAt, ws.EndedAt ?? DateTime.UtcNow)) / 3600.0m,
                AdditionalWorkingHours = _db.RepairOrderServiceEmployeeAdditionalHours.Where(ah => ah.RepairOrderServiceEmployeeId == se.Id
                && ah.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Approved)
                .Sum(ah => (decimal?)ah.ApprovedHours) ?? 0m
            })
            .ToListAsync();
    }


    public async Task<decimal> GetAcceptedAdditionalHoursAsync(int repairOrderServiceEmployeeId)
    {
        return await _db.RepairOrderServiceEmployeeAdditionalHours
            .Where(ah => ah.RepairOrderServiceEmployeeId == repairOrderServiceEmployeeId &&
                         ah.Status == (byte)RepairOrderServiceEmployeeAdditionalHourStatus.Approved)
            .SumAsync(ah => (decimal?)ah.ApprovedHours) ?? 0m;
    }

}

public sealed class RepairOrderServiceAssignmentInfo
{
    public int Id { get; set; }
    public int RepairOrderId { get; set; }
    public decimal StandardLaborHours { get; set; }
}

public sealed class EmployeeCompensationAssignmentInfo
{
    public int EmployeeId { get; set; }
    public bool IsActive { get; set; }
    public byte? CompensationType { get; set; }
    public decimal? CompensationRate { get; set; }
}

