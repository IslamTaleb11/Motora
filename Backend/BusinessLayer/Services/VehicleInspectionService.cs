using BusinessLayer.Authorization;
using BusinessLayer.DTOs.Inspections;
using BusinessLayer.Exceptions;
using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public class VehicleInspectionService
{
    private readonly VehicleInspectionRepository _repo;
    private readonly VehicleCheckInService _checkInService;
    private readonly EmployeeService _employeeService;
    private readonly InspectionItemService _inspectionItemService;
    private readonly PartService _partService;
    private readonly ServiceService _serviceService;
    private readonly GeneralSettingsService _generalSettingsService;
    private readonly ICurrentUser _currentUser;

    public VehicleInspectionService(VehicleInspectionRepository repo, VehicleCheckInService checkInService,
        EmployeeService employeeService, InspectionItemService inspectionItemService, PartService partService, ServiceService serviceService,
        GeneralSettingsService generalSettingsService, ICurrentUser currentUser)
    {

        _repo = repo;
        _checkInService = checkInService;
        _employeeService = employeeService;
        _inspectionItemService = inspectionItemService;
        _generalSettingsService = generalSettingsService;
        _partService = partService;
        _serviceService = serviceService;
        _currentUser = currentUser;
    }

    private bool IsMechanic => _currentUser.HasRole("Mechanic");

    private int? MechanicScopeEmployeeId
    {
        get
        {
            if (!IsMechanic)
                return null;
            return _currentUser.EmployeeId ?? throw new ForbiddenAccessException();
        }
    }

    private void EnsureInspectionAccess(VehicleInspection inspection)
    {
        if (!IsMechanic)
            return;
        var employeeId = _currentUser.EmployeeId ?? throw new ForbiddenAccessException();
        if (inspection.MechanicId != employeeId)
            throw new ForbiddenAccessException();
    }

    private async Task<(bool IsValid, VehicleInspectionReponse.enVehicleInspectionResponse Response, int? MechanicId)> _implementChecksAndValidation(
        CreateVehicleInspectionRequest request, int userId, int? employeeId)
    {
        var mechanicId = IsMechanic
            ? (_currentUser.EmployeeId ?? throw new ForbiddenAccessException())
            : (employeeId ?? await _employeeService.GetEmployeeIdByUserIdAsync(userId));
        if (!mechanicId.HasValue)
        {
            return (false, VehicleInspectionReponse.enVehicleInspectionResponse.mechanicNotFound, null);
        }

        if (!await _checkInService.CheckInExistsAsync(request.VehicleCheckInId))
        {
            return (false, VehicleInspectionReponse.enVehicleInspectionResponse.vehicleCheckInNotFound, mechanicId);
        }

        if (await _repo.VehicleCheckInHasInspectionAsync(request.VehicleCheckInId))
        {
            return (false, VehicleInspectionReponse.enVehicleInspectionResponse.vehicleCheckInAlreadyHasInspection, mechanicId);
        }

        var checkInStatus = await _checkInService.GetStatusByIdAsync(request.VehicleCheckInId);
        if (checkInStatus != CheckInStatusEnum.enStatus.Completed)
        {
            return (false, VehicleInspectionReponse.enVehicleInspectionResponse.vehicleCheckInNotCompleted, mechanicId);
        }

        if (!await _employeeService.EmployeeExistsAsync(mechanicId.Value))
        {
            return (false, VehicleInspectionReponse.enVehicleInspectionResponse.mechanicNotFound, mechanicId);
        }

        var inspectionItemIds = request.InspectionItems.Select(i => i.InspectionItemId).ToList();
        if (inspectionItemIds.Count != inspectionItemIds.Distinct().Count())
            return (false, VehicleInspectionReponse.enVehicleInspectionResponse.badRequest, mechanicId);

        var distinctInspectionItemIds = inspectionItemIds.Distinct().ToList();
        int CountExistingInspectionItems = await _inspectionItemService.CountExistingItemsAsync(distinctInspectionItemIds);

        if (CountExistingInspectionItems != distinctInspectionItemIds.Count)
        {
            return (false, VehicleInspectionReponse.enVehicleInspectionResponse.inspectionItemNotFound, mechanicId);
        }

        var inspectionPartIds = request.InspectionParts.Select(p => p.InspectionPartId).ToList();
        if (inspectionPartIds.Count != inspectionPartIds.Distinct().Count())
            return (false, VehicleInspectionReponse.enVehicleInspectionResponse.badRequest, mechanicId);

        var distinctInspectionPartIds = inspectionPartIds.Distinct().ToList();
        int CountExistingInspectionParts = await _partService.CountExistingPartsAsync(distinctInspectionPartIds);

        if (CountExistingInspectionParts != distinctInspectionPartIds.Count)
        {
            return (false, VehicleInspectionReponse.enVehicleInspectionResponse.partNotFound, mechanicId);
        }

        if (!await _partService.HasEnoughStockAsync(request.InspectionParts
            .Select(part => (part.InspectionPartId, part.Quantity)).ToList()))
        {
            return (false, VehicleInspectionReponse.enVehicleInspectionResponse.partQuantityNotAvailable, mechanicId);
        }

        var serviceIds = request.InspectionServices.Select(s => s.VehicleInspectionServiceId).ToList();
        if (serviceIds.Count != serviceIds.Distinct().Count())
            return (false, VehicleInspectionReponse.enVehicleInspectionResponse.badRequest, mechanicId);

        var distinctServiceIds = serviceIds.Distinct().ToList();
        int CountExistingServices = await _serviceService.CountExistingServicesAsync(distinctServiceIds);

        if (CountExistingServices != distinctServiceIds.Count)
        {
            return (false, VehicleInspectionReponse.enVehicleInspectionResponse.inspectionServicesNotFound, mechanicId);
        }

        return (true, VehicleInspectionReponse.enVehicleInspectionResponse.validationSuccess, mechanicId);
    }

    public async Task<(bool Success, VehicleInspectionReponse.enVehicleInspectionResponse Response)> CreateVehicleInspectionAsync(
        CreateVehicleInspectionRequest request, int userId, int? employeeId)
    {
        var (isValid, validationResponse, mechanicId) = await _implementChecksAndValidation(request, userId, employeeId);

        if (!isValid)
        {
            return (false, validationResponse);
        }

        var vehicleInspection = new VehicleInspection
        {
            VehicleCheckInId = request.VehicleCheckInId,
            MechanicId = mechanicId!.Value,
            InspectedAt = DateTime.UtcNow,
            GeneralDiagnosis = request.GeneralDiagnosis,
            Notes = request.Notes,
            Status = (int)InspectionStatusEnum.enStatus.Pending,
        };

        var VehicleInspectionItems = request.InspectionItems.Select(item => new VehicleInspectionItem
        {
            InspectionItemId = item.InspectionItemId,
            Status = (byte)item.Status,
            Notes = item.Notes
        }).ToList();

        var VehicleInspectionParts = request.InspectionParts.Select(part => new VehicleInspectionsPart
        {
            PartId = part.InspectionPartId,
            Quantity = part.Quantity,
        }).ToList();

        var VehicleInspectionServices = request.InspectionServices.Select(service => new VehicleInspectionsService
        {
            ServiceId = service.VehicleInspectionServiceId,
        }).ToList();

        var result = await _repo.CreateVehicleInspectionAsync(
            vehicleInspection, VehicleInspectionItems, VehicleInspectionParts, VehicleInspectionServices);

        return result
            ? (true, VehicleInspectionReponse.enVehicleInspectionResponse.vehicleInspectionCreated)
            : (false, VehicleInspectionReponse.enVehicleInspectionResponse.badRequest);
    }

    public async Task<InspectionStatsDTO> GetStatsAsync()
    {
        var localToday = (await _generalSettingsService.ConvertUtcToLocalTimeAsync(DateTime.UtcNow)).Date;
        var settings = await _generalSettingsService.GetGeneralSettingsAsync();
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(settings.TimeZoneId);
        var todayStartUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(localToday, DateTimeKind.Unspecified), timeZone);
        var tomorrowStartUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(localToday.AddDays(1), DateTimeKind.Unspecified), timeZone);
        var (total, today, awaiting, inProgress) = await _repo.GetStatsAsync(
            todayStartUtc, tomorrowStartUtc, MechanicScopeEmployeeId);

        return new InspectionStatsDTO
        {
            TotalInspections = total,
            TodayInspections = today,
            AwaitingInspections = awaiting,
            InProgressInspections = inProgress
        };
    }

    public async Task<(List<InspectionReadDTO> Items, int TotalCount)> GetInspectionsAsync(InspectionQueryDTO query)
    {
        var filter = ToFilter(query);
        if (MechanicScopeEmployeeId.HasValue)
            filter.MechanicId = MechanicScopeEmployeeId;
        var (models, total) = await _repo.GetInspectionsAsync(
            filter, query.Page, query.PageSize);

        return (await MapAsync(models), total);
    }

    public async Task<VehicleInspectionDetailsDTO?> GetByIdAsync(int id)
    {
        var inspection = await _repo.GetByIdAsync(id);
        if (inspection == null)
            return null;

        EnsureInspectionAccess(inspection);

        return new VehicleInspectionDetailsDTO
        {
            VehicleInspectionId = inspection.Id,
            VehicleCheckInId = inspection.VehicleCheckInId,
            MechanicId = inspection.MechanicId,
            MechanicName = JoinNonEmpty(inspection.Mechanic.User.Person.FirstName, inspection.Mechanic.User.Person.LastName),
            GeneralDiagnosis = inspection.GeneralDiagnosis,
            Notes = inspection.Notes,
            InspectedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(inspection.InspectedAt),
            Status = (InspectionStatusEnum.enStatus)inspection.Status,
            Vehicle = new VehicleInspectionVehicleDTO
            {
                Id = inspection.VehicleCheckIn.Vehicle.Id,
                PlateNumber = inspection.VehicleCheckIn.Vehicle.PlateNumber,
                Make = inspection.VehicleCheckIn.Vehicle.Company.CompanyName,
                Model = inspection.VehicleCheckIn.Vehicle.Model.ModelName
            },
            Customer = new VehicleInspectionCustomerDTO
            {
                Id = inspection.VehicleCheckIn.Customer.Id,
                Name = JoinNonEmpty(inspection.VehicleCheckIn.Customer.FirstName, inspection.VehicleCheckIn.Customer.LastName)
            },
            VehicleCheckIn = new VehicleInspectionCheckInDTO
            {
                 CheckedInAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(inspection.VehicleCheckIn.CheckedInAt),
                FuelLevel = inspection.VehicleCheckIn.FuelLevel,
                Notes = inspection.VehicleCheckIn.Notes
            },
            InspectionItems = inspection.VehicleInspectionItems.Select(item => new VehicleInspectionItemDTO
            {
                InspectionItemId = item.InspectionItemId,
                Name = item.InspectionItem.Name,
                Status = (InspectionItemStatus.enInspectionItemStatus)item.Status,
                Notes = item.Notes
            }).ToList(),
            Parts = inspection.VehicleInspectionsParts.Select(part => new VehicleInspectionPartDTO
            {
                PartId = part.PartId,
                Name = part.Part.Name,
                Quantity = part.Quantity
            }).ToList(),
            Services = inspection.VehicleInspectionsServices.Select(service => new VehicleInspectionServiceDTO
            {
                ServiceId = service.ServiceId,
                Name = service.Service.Name
            }).ToList()
        };
    }

    public async Task<VehicleInspectionReponse.enVehicleInspectionResponse> UpdateVehicleInspectionAsync(
        int id, UpdateVehicleInspectionRequest request)
    {
        var inspection = await _repo.GetForUpdateAsync(id);
        if (inspection == null)
            return VehicleInspectionReponse.enVehicleInspectionResponse.vehicleInspectionNotFound;

        EnsureInspectionAccess(inspection);
        if (IsMechanic && request.MechanicId != _currentUser.EmployeeId)
            throw new ForbiddenAccessException();

        if (inspection.Status == (byte)InspectionStatusEnum.enStatus.Completed ||
            inspection.Status == (byte)InspectionStatusEnum.enStatus.Cancelled)
            return VehicleInspectionReponse.enVehicleInspectionResponse.badRequest;

        var validation = await ValidateSelectionAsync(request.MechanicId, request.InspectionItems,
            request.InspectionParts, request.InspectionServices);
        if (validation != VehicleInspectionReponse.enVehicleInspectionResponse.validationSuccess)
            return validation;

        inspection.MechanicId = request.MechanicId;
        inspection.GeneralDiagnosis = request.GeneralDiagnosis;
        inspection.Notes = request.Notes;
        inspection.InspectedAt = request.InspectedAt;

        var items = request.InspectionItems.Select(item => new VehicleInspectionItem
        {
            VehicleInspectionId = id,
            InspectionItemId = item.InspectionItemId,
            Status = (byte)item.Status,
            Notes = item.Notes
        }).ToList();
        var parts = request.InspectionParts.Select(part => new VehicleInspectionsPart
        {
            VehicleInspectionId = id,
            PartId = part.InspectionPartId,
            Quantity = part.Quantity
        }).ToList();
        var services = request.InspectionServices.Select(service => new VehicleInspectionsService
        {
            VehicleInspectionId = id,
            ServiceId = service.VehicleInspectionServiceId
        }).ToList();

        await _repo.UpdateVehicleInspectionAsync(inspection, items, parts, services);
        return VehicleInspectionReponse.enVehicleInspectionResponse.vehicleInspectionUpdated;
    }

    public async Task<VehicleInspectionReponse.enVehicleInspectionResponse> CompleteVehicleInspectionAsync(int id)
    {
        return await ChangeStatusAsync(id, InspectionStatusEnum.enStatus.Completed,
            InspectionStatusEnum.enStatus.Pending,
            InspectionStatusEnum.enStatus.InProgress);
    }

    public async Task<VehicleInspectionReponse.enVehicleInspectionResponse> CancelVehicleInspectionAsync(int id)
    {
        return await ChangeStatusAsync(id, InspectionStatusEnum.enStatus.Cancelled,
            InspectionStatusEnum.enStatus.Pending, InspectionStatusEnum.enStatus.InProgress);
    }

    private async Task<VehicleInspectionReponse.enVehicleInspectionResponse> ChangeStatusAsync(
        int id, InspectionStatusEnum.enStatus newStatus, params InspectionStatusEnum.enStatus[] allowedStatuses)
    {
        var inspection = await _repo.GetForUpdateAsync(id);
        if (inspection == null)
            return VehicleInspectionReponse.enVehicleInspectionResponse.vehicleInspectionNotFound;

        EnsureInspectionAccess(inspection);

        if (!allowedStatuses.Contains((InspectionStatusEnum.enStatus)inspection.Status))
            return VehicleInspectionReponse.enVehicleInspectionResponse.badRequest;

        await _repo.UpdateStatusAsync(id, newStatus);
        return VehicleInspectionReponse.enVehicleInspectionResponse.success;
    }

    private async Task<VehicleInspectionReponse.enVehicleInspectionResponse> ValidateSelectionAsync(
        int mechanicId, List<VehicleInspectionItemRequest> items,
        List<VehicleInspectionPartRequest> parts, List<VehicleInspectionServiceRequest> services)
    {
        if (!await _employeeService.EmployeeExistsAsync(mechanicId))
            return VehicleInspectionReponse.enVehicleInspectionResponse.mechanicNotFound;

        var itemIds = items.Select(item => item.InspectionItemId).ToList();
        if (itemIds.Count != itemIds.Distinct().Count() ||
            await _inspectionItemService.CountExistingItemsAsync(itemIds.Distinct().ToList()) != itemIds.Distinct().Count())
            return VehicleInspectionReponse.enVehicleInspectionResponse.inspectionItemNotFound;

        var partIds = parts.Select(part => part.InspectionPartId).ToList();
        if (parts.Any(part => part.Quantity <= 0) || partIds.Count != partIds.Distinct().Count() ||
            await _partService.CountExistingPartsAsync(partIds.Distinct().ToList()) != partIds.Distinct().Count())
            return VehicleInspectionReponse.enVehicleInspectionResponse.partNotFound;

        var serviceIds = services.Select(service => service.VehicleInspectionServiceId).ToList();
        if (serviceIds.Count != serviceIds.Distinct().Count() ||
            await _serviceService.CountExistingServicesAsync(serviceIds.Distinct().ToList()) != serviceIds.Distinct().Count())
            return VehicleInspectionReponse.enVehicleInspectionResponse.inspectionServicesNotFound;

        return VehicleInspectionReponse.enVehicleInspectionResponse.validationSuccess;
    }

    public async Task<(List<InspectionReadDTO> Items, int TotalCount)> SearchInspectionsAsync(InspectionSearchDTO query)
    {
        var filter = ToFilter(query);
        if (MechanicScopeEmployeeId.HasValue)
            filter.MechanicId = MechanicScopeEmployeeId;
        var (models, total) = await _repo.SearchInspectionsAsync(
            query.SearchTerm!, filter, query.Page, query.PageSize);

        return (await MapAsync(models), total);
    }

    public async Task<int> CountInspectionsAsync(InspectionCountQueryDTO query)
    {
        var filter = ToFilter(query);
        if (MechanicScopeEmployeeId.HasValue)
            filter.MechanicId = MechanicScopeEmployeeId;
        return await _repo.CountInspectionsAsync(filter);
    }

    private static VehicleInspectionFilter ToFilter(InspectionFilterDTO query)
    {
        return new VehicleInspectionFilter
        {
            Status = query.Status.HasValue
                ? (InspectionStatusEnum.enStatus)query.Status.Value
                : null,
            MechanicId = query.MechanicId,
            VehicleCheckInId = query.VehicleCheckInId,
            Date = query.Date,
            StartDate = query.StartDate ?? query.FromDate,
            EndDate = query.EndDate ?? query.ToDate
        };
    }

    private async Task<List<InspectionReadDTO>> MapAsync(List<VehicleInspectionListItemModel> models)
    {
        var dtos = new List<InspectionReadDTO>();
        foreach (var m in models)
        {
            dtos.Add(new InspectionReadDTO
        {
            Id = m.Id,
            Vehicle = JoinNonEmpty(m.VehicleMake, m.VehicleModel),
            LicensePlate = m.LicensePlate,
            Customer = JoinNonEmpty(m.CustomerFirstName, m.CustomerLastName),
            CustomerPhone = m.CustomerPhone,
            InspectionDate = await _generalSettingsService.ConvertUtcToLocalTimeAsync(m.InspectionDate),
            Mileage = m.Mileage,
            Status = (InspectionStatusEnum.enStatus)m.Status,
            AssignedEmployee = JoinNonEmpty(m.MechanicFirstName, m.MechanicLastName),
            GeneralDiagnosis = m.GeneralDiagnosis,
            Notes = m.Notes,
            UpdatedAt = m.UpdatedAt.HasValue
                ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(m.UpdatedAt.Value)
                : null,
            VehicleCheckInId = m.VehicleCheckInId,
            MechanicId = m.MechanicId
            });
        }

        return dtos;
    }

    private static string? JoinNonEmpty(params string?[] parts)
    {
        var value = string.Join(" ", parts.Where(p => !string.IsNullOrWhiteSpace(p)));
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
