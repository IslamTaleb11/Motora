using BusinessLayer.Authorization;
using BusinessLayer.DTOs.RepairOrderAmendments;
using BusinessLayer.DTOs.Common;
using BusinessLayer.Exceptions;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;
using RepairOrderAmendmentServiceEntity = DataAccessLayer.Entities.RepairOrderAmendmentService;

namespace BusinessLayer.Services;

public sealed class RepairOrderAmendmentService
{
    private readonly RepairOrderAmendmentRepository _repo;
    private readonly PartService _partService;
    private readonly ServiceService _serviceService;
    private readonly VehicleRepairRepository _vehicleRepairRepository;
    private readonly GeneralSettingsService _generalSettingsService;
    private readonly ICurrentUser _currentUser;

    public RepairOrderAmendmentService(RepairOrderAmendmentRepository repo, PartService partService,
        ServiceService serviceService, VehicleRepairRepository vehicleRepairRepository,
        GeneralSettingsService generalSettingsService, ICurrentUser currentUser)
    {
        _repo = repo;
        _partService = partService;
        _serviceService = serviceService;
        _vehicleRepairRepository = vehicleRepairRepository;
        _generalSettingsService = generalSettingsService;
        _currentUser = currentUser;
    }

    private bool IsMechanic => _currentUser.HasRole("Mechanic");

    private async Task EnsureCanAccessRepairOrderAsync(int repairOrderId)
    {
        if (!IsMechanic)
            return;

        var employeeId = _currentUser.EmployeeId ?? throw new ForbiddenAccessException();
        if (!await _repo.IsEmployeeAssignedToRepairOrderAsync(repairOrderId, employeeId))
            throw new ForbiddenAccessException();
    }

    public async Task<bool> HasActiveWorkSessionsAsync(int repairOrderId)
    {
        return await _repo.HasActiveWorkSessionsAsync(repairOrderId);
    }

    public Task<bool> HasPendingAdditionalHoursAsync(int repairOrderId)
    {
        return _repo.HasPendingAdditionalHoursAsync(repairOrderId);
    }

    public Task<decimal> GetAcceptedAdditionalHoursAsync(int amendmentServiceEmployeeId)
    {
        return _repo.GetAcceptedAdditionalHoursAsync(amendmentServiceEmployeeId);
    }

    public async Task<List<CompletedRepairOrderAmendmentServiceEmployeeDTO>>
        GetCompletedRepairOrderAmendmentServiceEmployeesAsync(int repairOrderId)
    {
        var employees = await _repo.GetCompletedRepairOrderAmendmentServiceEmployeesAsync(repairOrderId);

        return employees.Select(employee => new CompletedRepairOrderAmendmentServiceEmployeeDTO
        {
            Id = employee.Id,
            RepairOrderAmendmentServiceId = employee.RepairOrderAmendmentServiceId,
            EmployeeId = employee.EmployeeId,
            EmployeeName = employee.EmployeeName,
            ServiceName = employee.ServiceName,
            CompensationType = employee.CompensationType,
            CompensationRate = employee.CompensationRate,
            AllocatedHours = employee.AllocatedHours,
            WorkingStatus = employee.WorkingStatus,
            WorkingDuration = employee.WorkingDuration,
            AdditionalWorkingHours = employee.AdditionalWorkingHours
        }).ToList();
    }

    public async Task<RepairOrderAmendmentResponse> CreateAsync(RepairOrderAmendmentCreateDTO request)
    {
        request.Parts = request.Parts.DistinctBy(part => part.PartId).ToList();
        request.Services = request.Services.DistinctBy(service => service.ServiceId).ToList();

        if (request.Parts.Count == 0 && request.Services.Count == 0)
            return RepairOrderAmendmentResponse.EmptyItems;

        if (!await _repo.RepairOrderExistsAsync(request.RepairOrderId))
            return RepairOrderAmendmentResponse.RepairOrderNotFound;

        if (await _vehicleRepairRepository.IsCompletedAsync(request.RepairOrderId))
            return RepairOrderAmendmentResponse.VehicleRepairCompleted;

        if (await _repo.GetRepairOrderStatusAsync(request.RepairOrderId) != (byte)RepairOrderStatus.Accepted)
            return RepairOrderAmendmentResponse.RepairOrderStatusNotEditable;

        //if (await _repo.ExistsForRepairOrderAsync(request.RepairOrderId))
        //    return RepairOrderAmendmentResponse.AmendmentAlreadyExists;

        var partIds = request.Parts.Select(part => part.PartId).ToList();
        if (await _repo.CountActivePartsAsync(partIds) != partIds.Count)
            return RepairOrderAmendmentResponse.PartNotFound;

        if (!await _partService.HasSufficientAvailableStockAsync(request.Parts.Select(part => (part.PartId, part.Quantity)).ToList()))
        {
            return RepairOrderAmendmentResponse.PartNotInStock;
        }

        var serviceIds = request.Services.Select(service => service.ServiceId).ToList();
        if (await _repo.CountActiveServicesAsync(serviceIds) != serviceIds.Count)
            return RepairOrderAmendmentResponse.ServiceNotFound;

        Dictionary<int, decimal> partUnitPrices = await _partService.GetPartsUnitPricesAsync(partIds);

        var parts = request.Parts.Select(part => new RepairOrderAmendmentPart
        {
            PartId = part.PartId,
            Quantity = part.Quantity,
            UnitPrice = decimal.Round(partUnitPrices[part.PartId], 2),
            TotalPrice = decimal.Round(part.Quantity * partUnitPrices[part.PartId], 2)
        }).ToList();

        Dictionary<int, decimal> serviceUnitPrices = await _serviceService.GetServicesUnitPricesAsync(serviceIds);

        var services = request.Services.Select(service => new RepairOrderAmendmentServiceEntity
        {
            ServiceId = service.ServiceId,
            Quantity = service.Quantity,
            UnitPrice = decimal.Round(serviceUnitPrices[service.ServiceId], 2),
            TotalPrice = decimal.Round(service.Quantity * serviceUnitPrices[service.ServiceId], 2)
        }).ToList();

        var stockReservations = parts.Select(part => new StockReservation
        {
            PartId = part.PartId,
            Quantity = part.Quantity,
            Status = StockReservationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        }).ToList();

        var amendment = new RepairOrderAmendment
        {
            RepairOrderId = request.RepairOrderId,
            Reason = request.Reason,
            Notes = request.Notes,
            TotalAmount = decimal.Round(parts.Sum(part => part.TotalPrice) + services.Sum(service => service.TotalPrice), 2),
            Status = (byte)RepairOrderStatus.ApprovalPending,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            await _repo.CreateAsync(amendment, parts, services, stockReservations);
            return RepairOrderAmendmentResponse.Success;
        }
        catch (DbUpdateException)
        {
            return RepairOrderAmendmentResponse.AmendmentAlreadyExists;
        }
        catch
        {
            return RepairOrderAmendmentResponse.Failed;
        }
    }

    public async Task<RepairOrderAmendmentResponse> UpdateAsync(int id, RepairOrderAmendmentUpdateDTO request)
    {
        request.Parts = request.Parts.DistinctBy(part => part.PartId).ToList();
        request.Services = request.Services.DistinctBy(service => service.ServiceId).ToList();

        if (request.Parts.Count == 0 && request.Services.Count == 0)
            return RepairOrderAmendmentResponse.EmptyItems;

        var amendment = await _repo.GetByIdAsync(id);
        if (amendment is null)
            return RepairOrderAmendmentResponse.AmendmentNotFound;

        if (await _vehicleRepairRepository.IsCompletedAsync(amendment.RepairOrderId))
            return RepairOrderAmendmentResponse.VehicleRepairCompleted;

        if (amendment.Status != (byte)RepairOrderStatus.ApprovalPending)
            return RepairOrderAmendmentResponse.RepairOrderStatusNotEditable;

        if (!await _partService.HasSufficientAvailableStockAsync(request.Parts.Select(part => (part.PartId, part.Quantity)).ToList()))
        {
            return RepairOrderAmendmentResponse.PartNotInStock;
        }

        var partIds = request.Parts.Select(part => part.PartId).ToList();
        if (await _repo.CountActivePartsAsync(partIds) != partIds.Count)
            return RepairOrderAmendmentResponse.PartNotFound;

        var serviceIds = request.Services.Select(service => service.ServiceId).ToList();
        if (await _repo.CountActiveServicesAsync(serviceIds) != serviceIds.Count)
            return RepairOrderAmendmentResponse.ServiceNotFound;

        Dictionary<int, decimal> partUnitPrices = await _partService.GetPartsUnitPricesAsync(partIds);
        Dictionary<int, decimal> serviceUnitPrices = await _serviceService.GetServicesUnitPricesAsync(serviceIds);

        var parts = request.Parts.Select(part => new RepairOrderAmendmentPart
        {
            PartId = part.PartId,
            Quantity = part.Quantity,
            UnitPrice = decimal.Round(partUnitPrices[part.PartId], 2),
            TotalPrice = decimal.Round(part.Quantity * partUnitPrices[part.PartId], 2)
        }).ToList();

        var services = request.Services.Select(service => new RepairOrderAmendmentServiceEntity
        {
            ServiceId = service.ServiceId,
            Quantity = service.Quantity,
            UnitPrice = decimal.Round(serviceUnitPrices[service.ServiceId], 2),
            TotalPrice = decimal.Round(service.Quantity * serviceUnitPrices[service.ServiceId], 2)
        }).ToList();

        amendment.Reason = request.Reason;
        amendment.Notes = request.Notes;
        amendment.TotalAmount = decimal.Round(parts.Sum(part => part.TotalPrice) + services.Sum(service => service.TotalPrice), 2);
        amendment.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _repo.UpdateAsync(amendment, parts, services);
            return RepairOrderAmendmentResponse.Success;
        }
        catch
        {
            return RepairOrderAmendmentResponse.Failed;
        }
    }

    public async Task<RepairOrderAmendmentReadDTO?> GetByIdAsync(int id)
    {
        var amendment = await _repo.GetByIdAsync(id);
        if (amendment is null)
            return null;

        await EnsureCanAccessRepairOrderAsync(amendment.RepairOrderId);
        return await MapAsync(amendment);
    }

    public async Task<PagedResponseDTO<RepairOrderAmendmentReadDTO>?> GetByRepairOrderIdAsync(
        int repairOrderId, PagedRequestDTO query)
    {
        await EnsureCanAccessRepairOrderAsync(repairOrderId);

        if (!await _repo.RepairOrderExistsAsync(repairOrderId))
            return null;

        var (items, totalCount) = await _repo.GetByRepairOrderIdPagedAsync(
            repairOrderId, query.Page, query.PageSize);

        var data = new List<RepairOrderAmendmentReadDTO>(items.Count);
        foreach (var item in items)
            data.Add(await MapAsync(item));

        return new PagedResponseDTO<RepairOrderAmendmentReadDTO>
        {
            Data = data,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<RepairOrderAmendmentResponse> ChangeStatusAsync(int id, RepairOrderAmendmentStatusUpdateDTO request)
    {
        if (!Enum.IsDefined(request.Status))
            return RepairOrderAmendmentResponse.InvalidStatus;

        var currentStatus = await _repo.GetStatusAsync(id);
        if (!currentStatus.HasValue)
            return RepairOrderAmendmentResponse.AmendmentNotFound;

        if (currentStatus.Value != (byte)RepairOrderStatus.ApprovalPending)
            return RepairOrderAmendmentResponse.RepairOrderStatusNotEditable;

        if (request.Status == RepairOrderStatus.Accepted)
        {
            var accepted = await _repo.AcceptIfApprovalPendingAsync(id, DateTime.UtcNow);
            return accepted
                ? RepairOrderAmendmentResponse.Success
                : RepairOrderAmendmentResponse.StatusUpdateConflict;
        }

        var affectedRows = await _repo.UpdateStatusIfApprovalPendingAsync(id, (byte)request.Status, DateTime.UtcNow);
        return affectedRows == 1
            ? RepairOrderAmendmentResponse.Success
            : RepairOrderAmendmentResponse.StatusUpdateConflict;
    }

    public async Task<RepairOrderAmendmentResponse> CreateAssignmentsAsync(
        int amendmentId,
        List<RepairOrderAmendmentServiceEmployeeAssignmentDTO> requests)
    {
        if (requests.Count == 0)
            return RepairOrderAmendmentResponse.EmptyItems;

        var amendment = await _repo.GetByIdAsync(amendmentId);
        if (amendment is null)
            return RepairOrderAmendmentResponse.AmendmentNotFound;
        if (amendment.Status != (byte)RepairOrderStatus.Accepted)
            return RepairOrderAmendmentResponse.RepairOrderStatusNotEditable;

        if (requests.Select(request => (request.AmendmentServiceId, request.EmployeeId)).Distinct().Count() != requests.Count)
            return RepairOrderAmendmentResponse.AssignmentAlreadyExists;

        var serviceIds = requests.Select(request => request.AmendmentServiceId).Distinct().ToList();
        if (amendment.Services.Count(service => serviceIds.Contains(service.Id)) != serviceIds.Count)
            return RepairOrderAmendmentResponse.ServiceNotFoundForAmendment;

        var employeeIds = requests.Select(request => request.EmployeeId).Distinct().ToList();
        var employees = await _repo.GetEmployeesAsync(employeeIds);
        if (employees.Count != employeeIds.Count)
            return RepairOrderAmendmentResponse.EmployeeNotFound;
        if (employees.Any(employee => !employee.IsActive))
            return RepairOrderAmendmentResponse.EmployeeInactive;

        foreach (var request in requests)
        {
            if (await _repo.AssignmentExistsAsync(request.AmendmentServiceId, request.EmployeeId))
                return RepairOrderAmendmentResponse.AssignmentAlreadyExists;
        }

        var assignments = requests.Select(request => new RepairOrderAmendmentServiceEmployee
        {
            RepairOrderAmendmentServiceId = request.AmendmentServiceId,
            EmployeeId = request.EmployeeId,
            CompensationType = (byte)request.CompensationType,
            CompensationRate = decimal.Round(request.CompensationRate, 2),
            AllocatedStandardLaborHours = decimal.Round(request.AllocatedStandardLaborHours, 2),
            WorkStatus = (byte)RepairOrderServiceEmployeeWorkStatus.NotStarted,
            CreatedAt = DateTime.UtcNow
        }).ToList();

        try
        {
            await _repo.CreateAssignmentsAsync(assignments);
            return RepairOrderAmendmentResponse.Success;
        }
        catch (DbUpdateException)
        {
            return RepairOrderAmendmentResponse.AssignmentAlreadyExists;
        }
        catch
        {
            return RepairOrderAmendmentResponse.Failed;
        }
    }

    public async Task<(RepairOrderAmendmentResponse Response, RepairOrderAmendmentServiceEmployeeReadDTO? Assignment)> GetAssignmentAsync(int id)
    {
        var assignment = await _repo.GetAssignmentAsync(id);
        if (assignment is null)
            return (RepairOrderAmendmentResponse.AssignmentNotFound, null);

        await EnsureCanAccessRepairOrderAsync(assignment.AmendmentService.Amendment.RepairOrderId);

        return (RepairOrderAmendmentResponse.Success, new RepairOrderAmendmentServiceEmployeeReadDTO
            {
                Id = assignment.Id,
                AmendmentServiceId = assignment.RepairOrderAmendmentServiceId,
                EmployeeId = assignment.EmployeeId,
                EmployeeName = $"{assignment.Employee.User.Person.FirstName} {assignment.Employee.User.Person.LastName}",
                CompensationType = (CompensationType)assignment.CompensationType,
                CompensationRate = assignment.CompensationRate,
                AllocatedStandardLaborHours = assignment.AllocatedStandardLaborHours,
                WorkStatus = (RepairOrderServiceEmployeeWorkStatus)assignment.WorkStatus,
                CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(assignment.CreatedAt)
            });
    }

    private async Task<RepairOrderAmendmentReadDTO?> MapAsync(Task<RepairOrderAmendment?> task)
    {
        var amendment = await task;
        if (amendment is null)
            return null;

        return await MapAsync(amendment);
    }

    private async Task<RepairOrderAmendmentReadDTO> MapAsync(RepairOrderAmendment amendment)
    {
        var parts = amendment.Parts.Select(part => new RepairOrderAmendmentPartReadDTO
        {
            Id = part.Id,
            PartId = part.PartId,
            PartName = part.Part.Name,
            Quantity = part.Quantity,
            UnitPrice = part.UnitPrice,
            TotalPrice = part.TotalPrice
        }).ToList();

        var services = new List<RepairOrderAmendmentServiceReadDTO>(amendment.Services.Count);
        foreach (var service in amendment.Services)
        {
            var employees = new List<RepairOrderAmendmentServiceEmployeeReadDTO>(service.Employees.Count);
            foreach (var assignment in service.Employees)
            {
                employees.Add(new RepairOrderAmendmentServiceEmployeeReadDTO
                {
                    Id = assignment.Id,
                    AmendmentServiceId = assignment.RepairOrderAmendmentServiceId,
                    EmployeeId = assignment.EmployeeId,
                    EmployeeName = $"{assignment.Employee.User.Person.FirstName} {assignment.Employee.User.Person.LastName}",
                    CompensationType = (CompensationType)assignment.CompensationType,
                    CompensationRate = assignment.CompensationRate,
                    AllocatedStandardLaborHours = assignment.AllocatedStandardLaborHours,
                    WorkStatus = (RepairOrderServiceEmployeeWorkStatus)assignment.WorkStatus,
                    CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(assignment.CreatedAt)
                });
            }

            services.Add(new RepairOrderAmendmentServiceReadDTO
            {
                Id = service.Id,
                ServiceId = service.ServiceId,
                ServiceName = service.Service.Name,
                Quantity = service.Quantity,
                UnitPrice = service.UnitPrice,
                TotalPrice = service.TotalPrice,
                Employees = employees
            });
        }

        return new RepairOrderAmendmentReadDTO
        {
            Id = amendment.Id,
            RepairOrderId = amendment.RepairOrderId,
            Reason = amendment.Reason,
            Notes = amendment.Notes,
            TotalAmount = amendment.TotalAmount,
            Status = (RepairOrderStatus)amendment.Status,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(amendment.CreatedAt),
            UpdatedAt = amendment.UpdatedAt.HasValue
                ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(amendment.UpdatedAt.Value)
                : null,
            Parts = parts,
            Services = services
        };
    }
}
