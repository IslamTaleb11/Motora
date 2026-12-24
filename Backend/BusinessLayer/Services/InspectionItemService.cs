using BusinessLayer.DTOs.InspectionItems;
using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public sealed class InspectionItemService
{
    private readonly InspectionItemRepository _repo;

    public InspectionItemService(InspectionItemRepository repo)
    {
        _repo = repo;
    }

    public async Task<(List<InspectionItemReadDTO> Items, int TotalCount)> GetPagedAsync(
        InspectionItemQueryDTO query)
    {
        var (items, totalCount) = await _repo.GetPagedAsync(
            query.Page, query.PageSize, query.IsActive);

        return (items.Select(ToDTO).ToList(), totalCount);
    }

    public async Task<(List<InspectionItemReadDTO> Items, int TotalCount)> SearchAsync(
        InspectionItemSearchDTO query)
    {
        var (items, totalCount) = await _repo.SearchAsync(
            query.SearchTerm, query.Page, query.PageSize, query.IsActive);

        return (items.Select(ToDTO).ToList(), totalCount);
    }

    public async Task<InspectionItemReadDTO?> GetByIdAsync(int id)
    {
        var item = await _repo.GetByIdAsync(id);
        return item is null ? null : ToDTO(item);
    }

    public async Task<(InspectionItemResponse Response, InspectionItemReadDTO? Item)> CreateAsync(
        InspectionItemCreateDTO dto)
    {
        var name = NormalizeName(dto.Name);
        if (name is null)
            return (InspectionItemResponse.InvalidName, null);

        if (await _repo.NameExistsAsync(name))
            return (InspectionItemResponse.DuplicateName, null);

        var item = new InspectionItem
        {
            Name = name,
            IsActive = true
        };

        await _repo.CreateAsync(item);
        return (InspectionItemResponse.Success, ToDTO(item));
    }

    public async Task<(InspectionItemResponse Response, InspectionItemReadDTO? Item)> UpdateAsync(
        int id, InspectionItemUpdateDTO dto)
    {
        var name = NormalizeName(dto.Name);
        if (name is null)
            return (InspectionItemResponse.InvalidName, null);

        var item = await _repo.GetByIdForUpdateAsync(id);
        if (item is null)
            return (InspectionItemResponse.NotFound, null);

        if (await _repo.NameExistsAsync(name, id))
            return (InspectionItemResponse.DuplicateName, null);

        item.Name = name;
        await _repo.SaveChangesAsync();
        return (InspectionItemResponse.Success, ToDTO(item));
    }

    public Task<(InspectionItemResponse Response, InspectionItemReadDTO? Item)> ActivateAsync(int id)
    {
        return SetActiveAsync(id, true);
    }

    public Task<(InspectionItemResponse Response, InspectionItemReadDTO? Item)> DeactivateAsync(int id)
    {
        return SetActiveAsync(id, false);
    }

    private async Task<(InspectionItemResponse Response, InspectionItemReadDTO? Item)> SetActiveAsync(
        int id, bool isActive)
    {
        var item = await _repo.GetByIdForUpdateAsync(id);
        if (item is null)
            return (InspectionItemResponse.NotFound, null);

        item.IsActive = isActive;
        await _repo.SaveChangesAsync();
        return (InspectionItemResponse.Success, ToDTO(item));
    }

    private static string? NormalizeName(string? name)
    {
        return string.IsNullOrWhiteSpace(name) ? null : name.Trim();
    }

    private static InspectionItemReadDTO ToDTO(InspectionItemListModel item)
    {
        return new InspectionItemReadDTO
        {
            Id = item.Id,
            Name = item.Name,
            IsActive = item.IsActive
        };
    }

    private static InspectionItemReadDTO ToDTO(InspectionItem item)
    {
        return new InspectionItemReadDTO
        {
            Id = item.Id,
            Name = item.Name,
            IsActive = item.IsActive
        };
    }

    public async Task<int> CountExistingItemsAsync(List<int> ids)
    {
        return await _repo.CountExistingItemsAsync(ids);
    }

}
