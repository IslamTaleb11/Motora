using BusinessLayer.DTOs.Services;
using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public sealed class ServiceService
{
    private readonly ServiceRepository _repo;
    private readonly GeneralSettingsService _generalSettingsService;

    public ServiceService(ServiceRepository repo, GeneralSettingsService generalSettingsService)
    {
        _repo = repo;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<(List<ServiceReadDTO> Items, int TotalCount)> GetPagedAsync(
        ServiceQueryDTO query)
    {
        var (items, totalCount) = await _repo.GetPagedAsync(
            query.Page, query.PageSize, query.IsActive);

        var result = new List<ServiceReadDTO>(items.Count);
        foreach (var item in items)
            result.Add(await ToDTOAsync(item));

        return (result, totalCount);
    }

    public async Task<(List<ServiceReadDTO> Items, int TotalCount)> SearchAsync(
        ServiceSearchDTO query)
    {
        var (items, totalCount) = await _repo.SearchAsync(
            query.SearchTerm, query.Page, query.PageSize, query.IsActive);

        var result = new List<ServiceReadDTO>(items.Count);
        foreach (var item in items)
            result.Add(await ToDTOAsync(item));

        return (result, totalCount);
    }

    public async Task<ServiceReadDTO?> GetByIdAsync(int id)
    {
        var service = await _repo.GetByIdAsync(id);
        return service is null ? null : await ToDTOAsync(service);
    }

    public async Task<ServiceStatisticsDTO> GetStatisticsAsync()
    {
        var (totalServices, activeServices, inactiveServices) =
            await _repo.GetStatisticsAsync();

        return new ServiceStatisticsDTO
        {
            TotalServices = totalServices,
            ActiveServices = activeServices,
            InactiveServices = inactiveServices
        };
    }

    public async Task<(ServiceResponse Response, ServiceReadDTO? Service)> CreateAsync(
        ServiceCreateDTO dto)
    {
        var name = NormalizeName(dto.Name);
        if (name is null)
            return (ServiceResponse.InvalidName, null);

        if (dto.Price < 0)
            return (ServiceResponse.InvalidPrice, null);

        if (await _repo.NameExistsAsync(name))
            return (ServiceResponse.DuplicateName, null);

        var service = new Service
        {
            Name = name,
            Price = decimal.Round(dto.Price, 2),
            StandardLaborHours = decimal.Round(dto.StandardLaborHours, 2),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.CreateAsync(service);
        return (ServiceResponse.Success, await ToDTOAsync(service));
    }

    public async Task<(ServiceResponse Response, ServiceReadDTO? Service)> UpdateAsync(
        int id, ServiceUpdateDTO dto)
    {
        var name = NormalizeName(dto.Name);
        if (name is null)
            return (ServiceResponse.InvalidName, null);

        if (dto.Price < 0)
            return (ServiceResponse.InvalidPrice, null);

        var service = await _repo.GetByIdForUpdateAsync(id);
        if (service is null)
            return (ServiceResponse.NotFound, null);

        if (await _repo.NameExistsAsync(name, id))
            return (ServiceResponse.DuplicateName, null);

        service.Name = name;
        service.Price = decimal.Round(dto.Price, 2);
        service.StandardLaborHours = decimal.Round(dto.StandardLaborHours, 2);
        service.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync();

        return (ServiceResponse.Success, await ToDTOAsync(service));
    }

    public Task<(ServiceResponse Response, ServiceReadDTO? Service)> ActivateAsync(int id)
    {
        return SetActiveAsync(id, true);
    }

    public Task<(ServiceResponse Response, ServiceReadDTO? Service)> DeactivateAsync(int id)
    {
        return SetActiveAsync(id, false);
    }

    private async Task<(ServiceResponse Response, ServiceReadDTO? Service)> SetActiveAsync(
        int id, bool isActive)
    {
        var service = await _repo.GetByIdForUpdateAsync(id);
        if (service is null)
            return (ServiceResponse.NotFound, null);

        service.IsActive = isActive;
        service.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync();

        return (ServiceResponse.Success, await ToDTOAsync(service));
    }

    private static string? NormalizeName(string? name)
    {
        return string.IsNullOrWhiteSpace(name) ? null : name.Trim();
    }

    private async Task<ServiceReadDTO> ToDTOAsync(ServiceListModel service)
    {
        return new ServiceReadDTO
        {
            Id = service.Id,
            Name = service.Name,
            Price = service.Price,
            StandardLaborHours = service.StandardLaborHours,
            IsActive = service.IsActive,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(service.CreatedAt),
            UpdatedAt = service.UpdatedAt.HasValue
                ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(service.UpdatedAt.Value)
                : null
        };
    }

    private async Task<ServiceReadDTO> ToDTOAsync(Service service)
    {
        return new ServiceReadDTO
        {
            Id = service.Id,
            Name = service.Name,
            Price = service.Price,
            StandardLaborHours = service.StandardLaborHours,
            IsActive = service.IsActive,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(service.CreatedAt),
            UpdatedAt = service.UpdatedAt.HasValue
                ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(service.UpdatedAt.Value)
                : null
        };
    }

    public async Task<int> CountExistingServicesAsync(List<int> serviceIds)
    {
        return await _repo.CountExistingServicesAsync(serviceIds);
    }


    public async Task<Dictionary<int, decimal>> GetServicesUnitPricesAsync(List<int> serviceIds)
    {
        return await _repo.GetServicesUnitPricesAsync(serviceIds);
    }
}
