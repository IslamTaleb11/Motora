using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.RepairOrders;
using BusinessLayer.Exceptions;
using BusinessLayer.Storage;
using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;
using RepairOrderServiceEntity = DataAccessLayer.Entities.RepairOrderService;

namespace BusinessLayer.Services;

public sealed class RepairOrderService
{
    private readonly RepairOrderRepository _repo;
    private readonly PartService _partService;
    private readonly IBlobStorage _storage;
    private readonly StockReservationService _stockReservationService;
    private readonly VehicleRepairRepository _vehicleRepairRepository;
    private readonly GeneralSettingsService _generalSettingsService;
    private readonly ICurrentUser _currentUser;

    public RepairOrderService(RepairOrderRepository repo, PartService partService, IBlobStorage storage,
        StockReservationService stockReservationService, VehicleRepairRepository vehicleRepairRepository,
        GeneralSettingsService generalSettingsService, ICurrentUser currentUser)
    {
        _repo = repo;
        _partService = partService;
        _storage = storage;
        _stockReservationService = stockReservationService;
        _vehicleRepairRepository = vehicleRepairRepository;
        _generalSettingsService = generalSettingsService;
        _currentUser = currentUser;
    }

    private bool IsMechanic => _currentUser.HasRole("Mechanic");

    private int? MechanicScopeEmployeeId => IsMechanic ? _currentUser.EmployeeId : null;

    private async Task EnsureCanAccessRepairOrderAsync(int repairOrderId)
    {
        if (!IsMechanic)
            return;

        var employeeId = _currentUser.EmployeeId
            ?? throw new ForbiddenAccessException();
        if (!await _repo.IsEmployeeAssignedToRepairOrderAsync(repairOrderId, employeeId))
            throw new ForbiddenAccessException();
    }

    private async Task EnsureCanAccessServiceEmployeeAsync(int repairOrderServiceEmployeeId)
    {
        if (!IsMechanic)
            return;

        var employeeId = _currentUser.EmployeeId
            ?? throw new ForbiddenAccessException();
        var assignment = await _repo.GetRepairOrderServiceEmployee(repairOrderServiceEmployeeId);
        if (assignment is null)
            return;
        if (assignment.EmployeeId != employeeId)
            throw new ForbiddenAccessException();
    }

    public Task<bool> RepairOrderExistsAsync(int repairOrderId)
    {
        return _repo.RepairOrderExistsAsync(repairOrderId);
    }

    public async Task<bool> IsRepairOrderReadyForRepairAsync(int repairOrderId)
    {
        var status = await _repo.GetStatusAsync(repairOrderId);

        return status.HasValue &&
               status.Value == (byte)RepairOrderStatus.Accepted;
    }

    public Task<bool> HasPendingAdditionalHoursAsync(int repairOrderId)
    {
        return _repo.HasPendingAdditionalHoursAsync(repairOrderId);
    }

    public async Task<RepairOrderResponse> CreateAsync(
        RepairOrderCreateDTO request)
    {
        request.Parts = request.Parts.DistinctBy(part => part.PartId).ToList();
        request.Services = request.Services.DistinctBy(service => service.ServiceId).ToList();

        var inspectionStatus = await _repo.GetVehicleInspectionStatusAsync(request.VehicleInspectionId);
        if (!inspectionStatus.HasValue)
            return (RepairOrderResponse.VehicleInspectionNotFound);

        if (inspectionStatus.Value != (int)InspectionStatusEnum.enStatus.Completed)
            return RepairOrderResponse.VehicleInspectionNotCompleted;

        if (await _repo.RepairOrderExistsForVehicleInspectionAsync(request.VehicleInspectionId))
            return (RepairOrderResponse.RepairOrderAlreadyExists);

        var partIds = request.Parts.Select(part => part.PartId).ToList();
        if (await _repo.CountActivePartsAsync(partIds) != partIds.Count)
            return (RepairOrderResponse.PartNotFound);

        if (!await _partService.HasSufficientAvailableStockAsync(request.Parts
            .Select(part => (part.PartId, part.Quantity)).ToList()))
            return RepairOrderResponse.PartQuantityNotAvailable;

        var serviceIds = request.Services.Select(service => service.ServiceId).ToList();
        if (await _repo.CountActiveServicesAsync(serviceIds) != serviceIds.Count)
            return (RepairOrderResponse.ServiceNotFound);



        var orderParts = request.Parts.Select(part => new RepairOrderPart
        {
            PartId = part.PartId,
            Quantity = part.Quantity,
            UnitPrice = decimal.Round(part.UnitPrice, 2),
            TotalPrice = decimal.Round(part.Quantity * part.UnitPrice, 2)
        }).ToList();

        var orderServices = request.Services.Select(service => new RepairOrderServiceEntity
        {
            ServiceId = service.ServiceId,
            Quantity = service.Quantity,
            UnitPrice = decimal.Round(service.UnitPrice, 2),
            TotalPrice = decimal.Round(service.Quantity * service.UnitPrice, 2)
        }).ToList();

        var order = new RepairOrder
        {
            OrderNumber = $"RO-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}",
            VehicleInspectionId = request.VehicleInspectionId,
            TotalPrice = decimal.Round(orderParts.Sum(part => part.TotalPrice) +
                                       orderServices.Sum(service => service.TotalPrice), 2),
            Status = (byte)RepairOrderStatus.ApprovalPending,
            CreatedAt = DateTime.UtcNow
        };

        var stockReservation = orderParts.Select(part => new StockReservation
        {
            PartId = part.PartId,
            Quantity = part.Quantity,
            Status = StockReservationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        }).ToList();

        var createdOrder = await _repo.CreateAsync(order, orderParts, orderServices, stockReservation);
        return (RepairOrderResponse.Success);
    }

    public async Task<RepairOrderResponse> UpdateAsync(int id, RepairOrderUpdateDTO request)
    {
        request.Parts = request.Parts.DistinctBy(part => part.PartId).ToList();
        request.Services = request.Services.DistinctBy(service => service.ServiceId).ToList();

        var order = await _repo.GetForUpdateAsync(id);
        if (order is null)
            return RepairOrderResponse.RepairOrderNotFound;

        if (await _vehicleRepairRepository.IsCompletedAsync(id))
            return RepairOrderResponse.VehicleRepairCompleted;

        if (order.Status != (byte)RepairOrderStatus.ApprovalPending)
            return RepairOrderResponse.RepairOrderStatusNotEditable;

        if (order.VehicleInspectionId != request.VehicleInspectionId)
            return RepairOrderResponse.VehicleInspectionMismatch;

        var inspectionStatus = await _repo.GetVehicleInspectionStatusAsync(order.VehicleInspectionId);
        if (!inspectionStatus.HasValue)
            return RepairOrderResponse.VehicleInspectionNotFound;

        if (inspectionStatus.Value != (int)InspectionStatusEnum.enStatus.Completed)
            return RepairOrderResponse.VehicleInspectionNotCompleted;

        var partIds = request.Parts.Select(part => part.PartId).ToList();
        if (await _repo.CountActivePartsAsync(partIds) != partIds.Count)
            return RepairOrderResponse.PartNotFound;

        if (!await _partService.HasEnoughStockAsync(request.Parts
            .Select(part => (part.PartId, part.Quantity)).ToList()))
            return RepairOrderResponse.PartQuantityNotAvailable;

        var serviceIds = request.Services.Select(service => service.ServiceId).ToList();
        if (await _repo.CountActiveServicesAsync(serviceIds) != serviceIds.Count)
            return RepairOrderResponse.ServiceNotFound;

        var orderParts = request.Parts.Select(part => new RepairOrderPart
        {
            PartId = part.PartId,
            Quantity = part.Quantity,
            UnitPrice = decimal.Round(part.UnitPrice, 2),
            TotalPrice = decimal.Round(part.Quantity * part.UnitPrice, 2)
        }).ToList();

        var orderServices = request.Services.Select(service => new RepairOrderServiceEntity
        {
            ServiceId = service.ServiceId,
            Quantity = service.Quantity,
            UnitPrice = decimal.Round(service.UnitPrice, 2),
            TotalPrice = decimal.Round(service.Quantity * service.UnitPrice, 2)
        }).ToList();

        order.TotalPrice = decimal.Round(orderParts.Sum(part => part.TotalPrice) +
                                         orderServices.Sum(service => service.TotalPrice), 2);
        order.UpdatedAt = DateTime.UtcNow;

        await _repo.UpdateAsync(order, orderParts, orderServices);
        return RepairOrderResponse.Success;
    }

    public async Task<RepairOrderResponse> ChangeStatusAsync(
        int id,
        RepairOrderStatusUpdateDTO request)
    {
        if (!Enum.IsDefined(typeof(RepairOrderStatus), request.Status))
            return RepairOrderResponse.InvalidRepairOrderStatus;

        var currentStatus = await _repo.GetStatusAsync(id);
        if (!currentStatus.HasValue)
            return RepairOrderResponse.RepairOrderNotFound;

        if (currentStatus.Value != (byte)RepairOrderStatus.ApprovalPending)
            return RepairOrderResponse.RepairOrderStatusNotEditable;

        var updatedAt = DateTime.UtcNow;
        var affectedRows = await _repo.UpdateStatusIfApprovalPendingAsync(
            id,
            request.Status,
            updatedAt);

        return affectedRows == 1
            ? RepairOrderResponse.Success
            : RepairOrderResponse.RepairOrderStatusUpdateConflict;
    }

    public async Task<bool> IsRepairOrderCancelledAsync(int repairOrderId)
    {
        var status = await _repo.GetStatusAsync(repairOrderId);
        return status == (byte)RepairOrderStatus.Cancelled;
    }

    public Task<PagedResponseDTO<RepairOrderListDTO>> GetPagedAsync(RepairOrderQueryDTO query)
    {
        return GetPagedAsync(query, null);
    }

    public async Task<RepairOrderStatisticsDTO> GetStatisticsAsync()
    {
        int? scopedEmployeeId = null;
        if (IsMechanic)
        {
            scopedEmployeeId = _currentUser.EmployeeId
                ?? throw new ForbiddenAccessException();
        }

        var statistics = await _repo.GetStatisticsAsync(scopedEmployeeId);

        return new RepairOrderStatisticsDTO
        {
            TotalOrders = statistics.TotalOrders,
            ApprovalPending = statistics.ApprovalPending,
            Accepted = statistics.Accepted,
            Rejected = statistics.Rejected,
            Cancelled = statistics.Cancelled
        };
    }

    public async Task<RepairOrderResponse> CreateServiceEmployeeAssignmentsAsync(CreateRepairOrderServiceEmployeesDto request)
    {
        var (response, assignments) = await PrepareServiceEmployeeAssignmentsAsync(
            request.RepairOrderId,
            request.Services,
            RepairOrderStatus.Accepted);

        if (response != RepairOrderResponse.Success)
            return response;

        try
        {
            await _repo.CreateRepairOrderServiceEmployeesAsync(assignments!);
            return RepairOrderResponse.Success;
        }
        catch (DbUpdateException)
        {
            return RepairOrderResponse.ServiceEmployeeAssignmentAlreadyExists;
        }
        catch
        {
            return RepairOrderResponse.Failed;
        }
    }

    public async Task<RepairOrderResponse> UpdateStatusAndServiceEmployeesAsync(
        int repairOrderId,
        RepairOrderStatusAndEmployeesUpdateDTO request)
    {
        if (request.Status != (byte)RepairOrderStatus.Accepted)
            return RepairOrderResponse.InvalidRepairOrderStatus;

        var (response, assignments) = await PrepareServiceEmployeeAssignmentsAsync(
            repairOrderId,
            request.Services,
            RepairOrderStatus.ApprovalPending);

        if (response != RepairOrderResponse.Success)
            return response;

        try
        {
            var updated = await _repo.UpdateStatusAndCreateServiceEmployeeAssignmentsAsync(
                repairOrderId,
                request.Status,
                assignments!);

            return updated
                ? RepairOrderResponse.Success
                : RepairOrderResponse.RepairOrderStatusUpdateConflict;
        }
        catch (DbUpdateException)
        {
            return RepairOrderResponse.ServiceEmployeeAssignmentAlreadyExists;
        }
        catch
        {
            return RepairOrderResponse.Failed;
        }
    }

    private async Task<(RepairOrderResponse Response, List<RepairOrderServiceEmployee>? Assignments)>
        PrepareServiceEmployeeAssignmentsAsync(
            int repairOrderId,
            List<RepairOrderServiceEmployeeAssignmentDto>? services,
            RepairOrderStatus expectedStatus)
    {
        if (services is null || services.Count == 0)
            return (RepairOrderResponse.EmptyItems, null);

        var repairOrder = await _repo.GetRepairOrderStatusInfoAsync(repairOrderId);
        if (repairOrder is null)
            return (RepairOrderResponse.RepairOrderNotFound, null);

        if (await _vehicleRepairRepository.IsCompletedAsync(repairOrderId))
            return (RepairOrderResponse.VehicleRepairCompleted, null);

        if (repairOrder.Status != (byte)expectedStatus)
        {
            return (expectedStatus == RepairOrderStatus.Accepted
                ? RepairOrderResponse.RepairOrderNotAccepted
                : RepairOrderResponse.RepairOrderStatusNotEditable, null);
        }

        var submittedServiceIds = services.Select(s => s.RepairOrderServiceId).ToList();
        if (submittedServiceIds.Count != submittedServiceIds.Distinct().Count())
            return (RepairOrderResponse.DuplicateRepairOrderService, null);

        foreach (var serviceAssignment in services)
        {
            if (serviceAssignment.Employees is null || serviceAssignment.Employees.Count == 0)
                return (RepairOrderResponse.EmptyItems, null);
        }

        var repairOrderServices = await _repo.GetRepairOrderServicesWithLaborHoursAsync(submittedServiceIds);
        if (repairOrderServices.Count != submittedServiceIds.Count)
            return (RepairOrderResponse.RepairOrderServiceNotFound, null);

        if (repairOrderServices.Any(ros => ros.RepairOrderId != repairOrderId))
            return (RepairOrderResponse.RepairOrderServiceDoesNotBelongToOrder, null);

        var serviceInfoById = repairOrderServices.ToDictionary(x => x.Id);
        var submittedEmployeeIds = services.SelectMany(s => s.Employees.Keys).Distinct().ToList();
        if (submittedEmployeeIds.Count == 0)
            return (RepairOrderResponse.EmptyItems, null);

        var employees = await _repo.GetActiveEmployeesWithCompensationAsync(submittedEmployeeIds);
        if (employees.Count != submittedEmployeeIds.Count)
            return (RepairOrderResponse.EmployeeNotFound, null);

        var employeeById = employees.ToDictionary(x => x.EmployeeId);
        foreach (var emp in employees)
        {
            if (!emp.IsActive)
                return (RepairOrderResponse.EmployeeInactive, null);
            if (!emp.CompensationType.HasValue || !emp.CompensationRate.HasValue)
                return (RepairOrderResponse.EmployeeCompensationNotConfigured, null);
        }

        var now = DateTime.UtcNow;
        var assignments = new List<RepairOrderServiceEmployee>();
        foreach (var serviceAssignment in services)
        {
            decimal totalAllocated = 0m;
            foreach (var kvp in serviceAssignment.Employees)
            {
                if (!employeeById.ContainsKey(kvp.Key))
                    return (RepairOrderResponse.EmployeeNotFound, null);
                if (kvp.Value <= 0)
                    return (RepairOrderResponse.InvalidAllocatedHours, null);

                totalAllocated += kvp.Value;
                var empInfo = employeeById[kvp.Key];
                assignments.Add(new RepairOrderServiceEmployee
                {
                    RepairOrderServiceId = serviceAssignment.RepairOrderServiceId,
                    EmployeeId = kvp.Key,
                    AllocatedStandardLaborHours = decimal.Round(kvp.Value, 2),
                    CompensationType = empInfo.CompensationType!.Value,
                    CompensationRate = empInfo.CompensationRate!.Value,
                    WorkStatus = 1,
                    CreatedAt = now
                });
            }

            if (totalAllocated > serviceInfoById[serviceAssignment.RepairOrderServiceId].StandardLaborHours)
                return (RepairOrderResponse.AllocatedHoursExceedStandardLaborHours, null);
        }

        var existingAssignments = await _repo.GetExistingServiceEmployeeAssignmentsAsync(submittedServiceIds);
        var existingSet = existingAssignments.ToHashSet();
        if (assignments.Any(a => existingSet.Contains((a.RepairOrderServiceId, a.EmployeeId))))
            return (RepairOrderResponse.ServiceEmployeeAssignmentAlreadyExists, null);

        return (RepairOrderResponse.Success, assignments);
    }

    public Task<PagedResponseDTO<RepairOrderListDTO>> SearchAsync(RepairOrderSearchQueryDTO query)
    {
        return GetPagedAsync(query, query.SearchTerm!.Trim());
    }

    private async Task<PagedResponseDTO<RepairOrderListDTO>> GetPagedAsync(
        RepairOrderQueryDTO query, string? searchTerm)
    {
        var filter = new RepairOrderFilter
        {
            Status = query.Status,
            StartDate = query.StartDate,
            EndDate = query.EndDate,
            MechanicId = query.MechanicId,
            CustomerId = query.CustomerId,
            AssignedEmployeeId = MechanicScopeEmployeeId,
            SearchTerm = searchTerm
        };

        if (IsMechanic && !filter.AssignedEmployeeId.HasValue)
            throw new ForbiddenAccessException();

        var (items, totalCount) = await _repo.GetPagedAsync(filter, query.PageNumber, query.PageSize);
        var data = new List<RepairOrderListDTO>();
        foreach (var item in items)
        {
            data.Add(await ToDTO(item));
        }
        foreach (var image in data.SelectMany(order => order.DamageImages))
            image.ImageUrl = await _storage.GetReadUrlAsync(image.ImageUrl) ?? string.Empty;

        return new PagedResponseDTO<RepairOrderListDTO>
        {
            Data = data,
            TotalCount = totalCount,
            Page = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    private async Task<RepairOrderListDTO> ToDTO(RepairOrderListModel item)
    {
        return new RepairOrderListDTO
        {
            Id = item.Id,
            OrderNumber = item.OrderNumber,
            CustomerName = $"{item.CustomerFirstName} {item.CustomerLastName}".Trim(),
            CustomerPhone = item.CustomerPhone,
            VehiclePlateNumber = item.VehiclePlateNumber,
            VehicleCompanyName = item.VehicleCompanyName,
            VehicleModelName = item.VehicleModelName,
            VehicleInspectionId = item.VehicleInspectionId,
            Status = (RepairOrderStatus)item.Status,
             IsCompleted = item.IsCompleted,
            InvoiceId = item.InvoiceId,
            TotalPrice = item.TotalPrice,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.CreatedAt),
            Parts = item.Parts.Select(part => new RepairOrderPartReadDTO
            {
                Id = part.Id,
                PartId = part.PartId,
                Quantity = part.Quantity,
                UnitPrice = part.UnitPrice,
                TotalPrice = part.TotalPrice,
                PartName = part.PartName
            }).ToList(),
            Services = item.Services.Select(service => new RepairOrderServiceReadDTO
            {
                Id = service.Id,
                ServiceId = service.ServiceId,
                Quantity = service.Quantity,
                UnitPrice = service.UnitPrice,
                TotalPrice = service.TotalPrice,
                ServiceName = service.ServiceName
            }).ToList(),
            DamageImages = item.DamageImages.Select(image => new RepairOrderDamageImageReadDTO
            {
                ImageUrl = image.ImageUrl
            }).ToList()
        };
    }

    private async Task<RepairOrderReadDTO> ToDTO(
        RepairOrder order,
        List<RepairOrderPart> parts,
        List<RepairOrderServiceEntity> services)
    {
        return new RepairOrderReadDTO
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            VehicleInspectionId = order.VehicleInspectionId,
            TotalPrice = order.TotalPrice,
            Status = (RepairOrderStatus)order.Status,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(order.CreatedAt),
            UpdatedAt = order.UpdatedAt.HasValue
                ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(order.UpdatedAt.Value)
                : null,
            Parts = parts.Select(part => new RepairOrderPartReadDTO
            {
                Id = part.Id,
                PartId = part.PartId,
                Quantity = part.Quantity,
                UnitPrice = part.UnitPrice,
                TotalPrice = part.TotalPrice
            }).ToList(),
            Services = services.Select(service => new RepairOrderServiceReadDTO
            {
                Id = service.Id,
                ServiceId = service.ServiceId,
                Quantity = service.Quantity,
                UnitPrice = service.UnitPrice,
                TotalPrice = service.TotalPrice
            }).ToList()
        };
    }



    public async Task<List<RepairOrderServiceWithEmployeesDTO>> GetRepairOrderServicesAsync(int repairOrderId)
    {
         await EnsureCanAccessRepairOrderAsync(repairOrderId);
         var result = await _repo.GetRepairOrderServicesAsync(repairOrderId);
         
         var dtoResult = result.Select(s => new RepairOrderServiceWithEmployeesDTO
         {
             ServiceName = s.ServiceName,
              StandardLaborHours = s.StandardLaborHours,
             Employees = s.Employees.Select(e => new RepairOrderServiceEmployeeDTO 
             {
                 Id = e.Id,
                 EmployeeName = e.EmployeeName,
                 CompensationType = e.CompensationType,
                 CompensationRate = e.CompensationRate,
                 AllocatedHours = e.AllocatedHours,
                  WorkingStatus = e.WorkingStatus,
                  WorkingDuration = e.WorkingDuration
             }).ToList()
         })
         .ToList();

        return dtoResult;
    }


    public async Task<RepairOrderServiceEmployeeDetailsDTO?> GetRepairOrderServiceDetailsAsync(
        int repairOrderServiceEmployeeId)
    {
        await EnsureCanAccessServiceEmployeeAsync(repairOrderServiceEmployeeId);
        var result = await _repo.GetRepairOrderServiceDetailsAsync(repairOrderServiceEmployeeId);
        if (result is null)
        {
            return null;
        }

        return new RepairOrderServiceEmployeeDetailsDTO
        {
            Id = result.Id,
            RepairOrderServiceId = result.RepairOrderServiceId,
            EmployeeId = result.EmployeeId,
            AllocatedStandardLaborHours = result.AllocatedStandardLaborHours,
            WorkStatus = result.WorkStatus,
            CompensationType = result.CompensationType,
            CompensationRate = result.CompensationRate,
            TotalWorkingHours = result.TotalWorkingHours
        };
    }

    public async Task<RepairOrderServiceEmployee?> GetRepairOrderServiceEmployee(int id)
    {
        return await _repo.GetRepairOrderServiceEmployee(id);
    }

    public Task<bool> RepairOrderServiceEmployeeExistsAsync(int id)
    {
        return _repo.RepairOrderServiceEmployeeExistsAsync(id);
    }

    public async Task<bool> UpdateRepairOrderServiceEmployeeAsync(RepairOrderServiceEmployee serviceEmployee, RepairOrderServiceEmployeeWorkStatus workStatus)
    {
        serviceEmployee.WorkStatus = (byte)workStatus;
        return await _repo.UpdateRepairOrderServiceEmployeeAsync(serviceEmployee);
    }

    public async Task<RepairOrderServiceEmployeeWorkStatus?> GetRepairOrderServiceEmployeeWorkStatusAsync(int id)
    {
        if (!await _repo.RepairOrderServiceEmployeeExistsAsync(id))
        {
            return null;
        }

        await EnsureCanAccessServiceEmployeeAsync(id);
        return await _repo.GetRepairOrderServiceEmployeeWorkStatusAsync(id);
    }

    public async Task<bool> HasActiveWorkSessionsAsync(int repairOrderId)
    {
        return await _repo.HasActiveWorkSessionsAsync(repairOrderId);
    }

    public async Task<List<CompletedRepairOrderServiceEmployeeDTO>> GetCompletedRepairOrderServiceEmployeesAsync(int repairOrderId)
    {
        var serviceEmployees = await _repo.GetCompletedRepairOrderServiceEmployeesAsync(repairOrderId);

        return serviceEmployees.Select(employee => new CompletedRepairOrderServiceEmployeeDTO
        {
            Id = employee.serviceEmployeeId,
            RepairOrderServiceId = employee.RepairOrderServiceId,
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

    public async Task<decimal> GetAcceptedAdditionalHoursAsync(int repairOrderServiceEmployeeId)
    {
        return await _repo.GetAcceptedAdditionalHoursAsync(repairOrderServiceEmployeeId);
    }


}
