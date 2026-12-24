using DataAccessLayer.Repositories;
using BusinessLayer.DTOs.Vehicles;

namespace BusinessLayer.Services;

public class VehicleService
{
    private readonly VehicleRepository _repo;
    private readonly GeneralSettingsService _generalSettingsService;

    public VehicleService(VehicleRepository repo, GeneralSettingsService generalSettingsService)
    {
        _repo = repo;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<IEnumerable<VehicleSearchDTO>> SearchAsync(string? term, int page, int pageSize,
        Shared.Enums.VehicleFilterEnum.enVehicleFilter filter, string make, string vehicleType, string fuelType)
    {
        // Add null checks for parameters
        term = term ?? string.Empty;
        make = make ?? string.Empty;
        vehicleType = vehicleType ?? string.Empty;
        fuelType = fuelType ?? string.Empty;

        var items = await _repo.SearchAsync(term, page, pageSize, filter, make, vehicleType, fuelType);

        if (items == null)
        {
            return Enumerable.Empty<VehicleSearchDTO>();
        }

        var dtos = new List<VehicleSearchDTO>();
        foreach (var v in items)
        {
            dtos.Add(new VehicleSearchDTO
            {
                Id = v.Id,
                PlateNumber = v.PlateNumber ?? string.Empty,
                Year = v.Year,
                Mileage = v.Mileage,
                CompanyName = v.CompanyName ?? string.Empty,
                ModelName = v.ModelName ?? string.Empty,
                FuelTypeNames = v.FuelTypeNames ?? new List<string>(),
                VehicleType = v.VehicleType ?? string.Empty,
                CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(v.CreatedAt),
                LastVisit = v.LastVisit.HasValue
                    ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(v.LastVisit.Value)
                    : null,
                Owners = v.Owners ?? new List<string>(),
                IsActive = v.IsActive
            });
        }

        return dtos;
    }

    public async Task<int> CountActiveAsync()
    {
        return await _repo.CountActiveAsync();
    }

    public async Task<IEnumerable<BusinessLayer.DTOs.Vehicles.VehicleListDTO>> GetPagedAsync(int page, int pageSize,
        Shared.Enums.VehicleFilterEnum.enVehicleFilter filter, string make, string vehicleType, string fuelType)
    {
        make = make ?? string.Empty;
        vehicleType = vehicleType ?? string.Empty;
        fuelType = fuelType ?? string.Empty;

        var items = await _repo.GetPaged(page, pageSize, filter, make, vehicleType, fuelType);

        if (items == null)
        {
            return Enumerable.Empty<BusinessLayer.DTOs.Vehicles.VehicleListDTO>();
        }

        var dtos = new List<BusinessLayer.DTOs.Vehicles.VehicleListDTO>();
        foreach (var v in items)
        {
            dtos.Add(new BusinessLayer.DTOs.Vehicles.VehicleListDTO
            {
                Id = v.Id,
                PlateNumber = v.PlateNumber,
                Year = v.Year,
                VehicleType = v.VehicleType,
                FuelTypeNames = v.FuelTypeNames ?? new List<string>(),
                Mileage = v.Mileage,
                CompanyName = v.CompanyName,
                ModelName = v.ModelName,
                CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(v.CreatedAt),
                LastVisit = v.LastVisit.HasValue
                    ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(v.LastVisit.Value)
                    : null,
                Owners = v.Owners ?? new List<string>(),
                IsActive = v.IsActive
            });
        }

        return dtos;
    }

    public async Task<BusinessLayer.DTOs.Vehicles.VehicleCountsDTO> GetTableCountsAsync(BusinessLayer.DTOs.Vehicles.VehicleCountQueryDTO query)
    {
        var (total, active, inactive) = await _repo.GetTableCountsAsync(query.Make, query.VehicleType, query.FuelType, query.SearchTerm);
        return new BusinessLayer.DTOs.Vehicles.VehicleCountsDTO
        {
            Total = total,
            Active = active,
            Inactive = inactive
        };
    }

    public async Task<int> CreateAndLinkToCustomerAsync(BusinessLayer.DTOs.Vehicles.VehicleCreateDTO dto)
    {
        return await _repo.CreateAndLinkToCustomersAsync(dto.CompanyId, dto.ModelId, dto.PlateNumber, dto.Year, dto.Mileage, dto.FuelTypeIds, dto.CustomerIds);
    }

    public async Task<int> CreateAndLinkToCustomersAsync(BusinessLayer.DTOs.Vehicles.VehicleCreateMultipleDTO dto)
    {
        return await _repo.CreateAndLinkToCustomersAsync(dto.CompanyId, dto.ModelId, dto.PlateNumber, dto.Year, dto.Mileage, dto.FuelTypeIds, dto.CustomerIds);
    }

    public async Task<(bool, Shared.Enums.VehicleUpdateResponseEnum.enResponse)> UpdateVehicleAsync(int id, BusinessLayer.DTOs.Vehicles.VehicleUpdateDTO dto)
    {
        return await _repo.UpdateVehicleAsync(id, dto.CompanyId, dto.ModelId, dto.PlateNumber, dto.Year, dto.Mileage, dto.FuelTypeIds, dto.IsActive, dto.OwnersIds);
    }

    public async Task<bool> SetActiveAsync(int id, bool isActive)
    {
        return await _repo.SetActiveAsync(id, isActive);
    }

    public async Task<IEnumerable<BusinessLayer.DTOs.Vehicles.CompanyDTO>> GetCompaniesAsync()
    {
        var items = await _repo.GetCompaniesAsync();
        return items.Select(i => new BusinessLayer.DTOs.Vehicles.CompanyDTO { Id = i.Id, CompanyName = i.CompanyName });
    }

    public async Task<IEnumerable<BusinessLayer.DTOs.Vehicles.ModelDTO>> GetModelsAsync()
    {
        var items = await _repo.GetModelsAsync();
        return items.Select(i => new BusinessLayer.DTOs.Vehicles.ModelDTO { Id = i.Id, ModelName = i.ModelName, CompanyId = i.CompanyId, 
            TypeId = i.TypeId, typeName = i.typeName });
    }

    public async Task<IEnumerable<BusinessLayer.DTOs.Vehicles.FuelTypeDTO>> GetFuelTypesAsync()
    {
        var items = await _repo.GetFuelTypesAsync();
        return items.Select(i => new BusinessLayer.DTOs.Vehicles.FuelTypeDTO { Id = i.Id, Name = i.Name });
    }

    public async Task<IEnumerable<BusinessLayer.DTOs.Vehicles.FuelTypeDTO>> GetVehicleTypesAsync()
    {
        var items = await _repo.GetVehicleTypesAsync();
        return items.Select(i => new BusinessLayer.DTOs.Vehicles.FuelTypeDTO { Id = i.Id, Name = i.Name });
    }


    public async Task<IEnumerable<BusinessLayer.DTOs.Vehicles.VehicleOwnersListDTO>?> GetVehicleOwnersAsync(int vehicleId)
    {
        var items = await _repo.GetVehicleOwnersAsync(vehicleId);
        return items?.Select(i => new BusinessLayer.DTOs.Vehicles.VehicleOwnersListDTO { FullName = i.FullName, OwnerId = i.OwnerId });
    }

    public async Task<bool> VehicleExistsAsync(int vehicleId)
    {
        return await _repo.VehicleExistsAsync(vehicleId);
    }

    public async Task<int> GetCountsAsync()
    {
        return await _repo.GetCountsAsync();
    }

    public async Task<BusinessLayer.DTOs.Vehicles.VehicleDetailsDTO?> GetVehicleDetailsAsync(int id)
    {
        var model = await _repo.GetVehicleDetailsAsync(id);
        if (model == null) return null;

        return new BusinessLayer.DTOs.Vehicles.VehicleDetailsDTO
        {
            Id = model.Id,
            PlateNumber = model.PlateNumber,
            Year = model.Year,
            CurrentMileage = model.Mileage,
            VehicleType = model.VehicleType,
            FuelTypeNames = model.FuelTypeNames,
            Manufacturer = model.Manufacturer,
            Model = model.Model,
            IsActive = model.IsActive,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(model.CreatedAt)
        };
    }

    public async Task<BusinessLayer.DTOs.Vehicles.VehicleStatisticsDTO?> GetVehicleStatisticsAsync(int id)
    {
        var model = await _repo.GetVehicleStatisticsAsync(id);
        if (model == null) return null;

        return new BusinessLayer.DTOs.Vehicles.VehicleStatisticsDTO
        {
            TotalRepairs = model.TotalRepairs,
            TotalVisits = model.TotalVisits,
            TotalSpent = model.TotalSpent,
            LastService = model.LastService.HasValue
                ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(model.LastService.Value)
                : null,
            CurrentMileage = model.CurrentMileage
        };
    }

    public async Task<List<BusinessLayer.DTOs.Vehicles.ServiceHistoryItemDTO>> GetRepairHistoryAsync(int vehicleId, BusinessLayer.DTOs.Vehicles.ServiceHistoryFilterDTO filter)
    {
        var dataFilter = new DataAccessLayer.Models.ServiceHistoryFilterDTO
        {
            Page = filter.Page,
            PageSize = filter.PageSize,
            SearchTerm = filter.SearchTerm,
            ServiceId = filter.ServiceId
        };

        var items = await _repo.GetRepairHistoryAsync(vehicleId, dataFilter);
        var dtos = new List<BusinessLayer.DTOs.Vehicles.ServiceHistoryItemDTO>();
        foreach (var item in items)
        {
            dtos.Add(new BusinessLayer.DTOs.Vehicles.ServiceHistoryItemDTO
            {
                OrderNumber = item.OrderNumber,
                InspectedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.InspectedAt),
                TotalCost = item.TotalCost,
                Status = FormatRepairOrderStatus(item.Status)
            });
        }

        return dtos;
    }

    private static string FormatRepairOrderStatus(string status)
    {
        if (!byte.TryParse(status, out var code)) return status;

        return (Shared.Enums.RepairOrderStatus)code switch
        {
            Shared.Enums.RepairOrderStatus.ApprovalPending => "Approval Pending",
            Shared.Enums.RepairOrderStatus.Accepted => "Accepted",
            Shared.Enums.RepairOrderStatus.Rejected => "Rejected",
            Shared.Enums.RepairOrderStatus.Cancelled => "Cancelled",
            _ => status
        };
    }

    public async Task<int> GetRepairHistoryCountAsync(int vehicleId, int? serviceId)
    {
        return await _repo.GetRepairHistoryCountAsync(vehicleId, serviceId);
    }

    public async Task<List<BusinessLayer.DTOs.Vehicles.VehicleCustomerDTO>> GetAssociatedCustomersAsync(int vehicleId)
    {
        var models = await _repo.GetAssociatedCustomersAsync(vehicleId);
        return models.Select(model => new BusinessLayer.DTOs.Vehicles.VehicleCustomerDTO
        {
            CustomerId = model.CustomerId,
            FirstName = model.FirstName,
            LastName = model.LastName,
            PhoneNumber = model.PhoneNumber,
            Email = model.Email
        }).ToList();
    }

    public async Task<List<BusinessLayer.DTOs.Vehicles.CheckInHistoryItemDTO>> GetCheckInHistoryAsync(int vehicleId, int page, int pageSize)
    {
        var dataFilter = new DataAccessLayer.Models.CheckInHistoryFilterDTO
        {
            Page = page <= 0 ? 1 : page,
            PageSize = pageSize <= 0 ? 20 : pageSize
        };

        var items = await _repo.GetCheckInHistoryAsync(vehicleId, dataFilter);
        var dtos = new List<BusinessLayer.DTOs.Vehicles.CheckInHistoryItemDTO>();
        foreach (var item in items)
        {
            dtos.Add(new BusinessLayer.DTOs.Vehicles.CheckInHistoryItemDTO
            {
                CheckInId = item.CheckInId,
                CheckInDate = await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.CheckInDate),
                MechanicName = item.MechanicName,
                Notes = item.Notes
            });
        }

        return dtos;
    }

    public async Task<int> GetCheckInHistoryCountAsync(int vehicleId)
    {
        return await _repo.GetCheckInHistoryCountAsync(vehicleId);
    }

    public async Task<VehicleActivityFeedPagedResponseDTO> GetActivityFeedAsync(int vehicleId, int page, int pageSize)
    {
        var dataFilter = new DataAccessLayer.Models.VehicleActivityFeedFilterDTO
        {
            Page = page <= 0 ? 1 : page,
            PageSize = pageSize <= 0 ? 20 : Math.Min(pageSize, 100)
        };

        var items = await _repo.GetActivityFeedAsync(vehicleId, dataFilter);
        var totalCount = await _repo.GetActivityFeedCountAsync(vehicleId);

        var data = new List<VehicleActivityItemDTO>();
        foreach (var item in items)
        {
            data.Add(new VehicleActivityItemDTO
            {
                Id = item.Id,
                Type = item.Type,
                Timestamp = await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.Timestamp),
                Status = GetActivityStatusLabel(item.Type, item.StatusCode)
            });
        }

        return new VehicleActivityFeedPagedResponseDTO
        {
            Data = data,
            TotalCount = totalCount,
            Page = dataFilter.Page,
            PageSize = dataFilter.PageSize
        };
    }

    private static string GetActivityStatusLabel(string type, int statusCode)
    {
        return type switch
        {
            "CheckIn" => (Shared.Enums.CheckInStatusEnum.enStatus)statusCode switch
            {
                Shared.Enums.CheckInStatusEnum.enStatus.Awaiting => "Awaiting",
                Shared.Enums.CheckInStatusEnum.enStatus.InProgress => "In Progress",
                Shared.Enums.CheckInStatusEnum.enStatus.Cancelled => "Cancelled",
                Shared.Enums.CheckInStatusEnum.enStatus.Completed => "Completed",
                _ => "Unknown"
            },
            "Inspection" => (Shared.Enums.InspectionStatusEnum.enStatus)statusCode switch
            {
                Shared.Enums.InspectionStatusEnum.enStatus.Pending => "Pending",
                Shared.Enums.InspectionStatusEnum.enStatus.InProgress => "In Progress",
                Shared.Enums.InspectionStatusEnum.enStatus.Cancelled => "Cancelled",
                Shared.Enums.InspectionStatusEnum.enStatus.Completed => "Completed",
                _ => "Unknown"
            },
            "RepairOrder" => (Shared.Enums.RepairOrderStatus)statusCode switch
            {
                Shared.Enums.RepairOrderStatus.ApprovalPending => "Approval Pending",
                Shared.Enums.RepairOrderStatus.Accepted => "Accepted",
                Shared.Enums.RepairOrderStatus.Rejected => "Rejected",
                Shared.Enums.RepairOrderStatus.Cancelled => "Cancelled",
                _ => "Unknown"
            },
            _ => "Unknown"
        };
    }

    public async Task<List<BusinessLayer.DTOs.Vehicles.ActivityItemDTO>> GetActivitiesAsync(int vehicleId)
    {
        var models = await _repo.GetActivitiesAsync(vehicleId);
        var dtos = new List<BusinessLayer.DTOs.Vehicles.ActivityItemDTO>();

        foreach (var model in models)
        {
            dtos.Add(new BusinessLayer.DTOs.Vehicles.ActivityItemDTO
            {
                Type = model.ActivityType,
                Timestamp = await _generalSettingsService.ConvertUtcToLocalTimeAsync(model.Timestamp),
                Description = model.Description
            });
        }

        return dtos;
    }
}
