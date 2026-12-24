using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Parts;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public class PartCategoryService
{
    private readonly PartCategoryRepository _repo;

    public PartCategoryService(PartCategoryRepository repo)
    {
        _repo = repo;
    }

    public async Task<PagedResponseDTO<PartCategoryReadDTO>> GetPagedAsync(PartCategoryQueryDTO query)
    {
        var (items, total) = await _repo.GetActivePagedAsync(
            query.PageNumber, query.PageSize, query.SearchTerm);

        return new PagedResponseDTO<PartCategoryReadDTO>
        {
            Data = items.Select(ToDTO).ToList(),
            TotalCount = total,
            Page = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<PartCategoryReadDTO?> GetByIdAsync(int id)
    {
        var category = await _repo.GetActiveByIdAsync(id);
        return category is null ? null : ToDTO(category);
    }

    public async Task<(PartCategoryResponse Response, PartCategoryReadDTO? Category)> CreateAsync(
        PartCategoryCreateDTO dto)
    {
        var name = NormalizeName(dto.Name);
        if (name is null)
            return (PartCategoryResponse.InvalidName, null);

        if (await _repo.NameExistsAsync(name))
            return (PartCategoryResponse.DuplicateName, null);

        var category = new PartCategory
        {
            Name = name,
            IsActive = true
        };

        var id = await _repo.CreateAsync(category);
        if (id <= 0)
            return (PartCategoryResponse.Failed, null);

        return (PartCategoryResponse.Success, ToDTO(category));
    }

    public async Task<PartCategoryResponse> UpdateAsync(int id, PartCategoryUpdateDTO dto)
    {
        var name = NormalizeName(dto.Name);
        if (name is null)
            return PartCategoryResponse.InvalidName;

        var category = await _repo.GetByIdForUpdateAsync(id);
        if (category is null || !category.IsActive)
            return PartCategoryResponse.NotFound;

        if (await _repo.ActiveNameExistsAsync(name, id))
            return PartCategoryResponse.DuplicateName;

        category.Name = name;
        await _repo.SaveChangesAsync();
        return PartCategoryResponse.Success;
    }

    public async Task<PartCategoryResponse> DeleteAsync(int id)
    {
        var category = await _repo.GetByIdForUpdateAsync(id);
        if (category is null || !category.IsActive)
            return PartCategoryResponse.NotFound;

        category.IsActive = false;
        await _repo.SaveChangesAsync();
        return PartCategoryResponse.Success;
    }

    public async Task<PartCategoryResponse> RestoreAsync(int id)
    {
        var category = await _repo.GetByIdForUpdateAsync(id);
        if (category is null)
            return PartCategoryResponse.NotFound;

        if (category.IsActive)
            return PartCategoryResponse.Success;

        if (await _repo.ActiveNameExistsAsync(category.Name, id))
            return PartCategoryResponse.DuplicateName;

        category.IsActive = true;
        await _repo.SaveChangesAsync();
        return PartCategoryResponse.Success;
    }

    private static string? NormalizeName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        return name.Trim();
    }

    private static PartCategoryReadDTO ToDTO(PartCategory category)
    {
        return new PartCategoryReadDTO
        {
            Id = category.Id,
            Name = category.Name
        };
    }
}
