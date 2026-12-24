using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Parts;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public class PartBrandService
{
    private readonly PartBrandRepository _repo;

    public PartBrandService(PartBrandRepository repo)
    {
        _repo = repo;
    }

    public async Task<PagedResponseDTO<PartBrandReadDTO>> GetPagedAsync(PartBrandQueryDTO query)
    {
        var (items, total) = await _repo.GetActivePagedAsync(
            query.PageNumber, query.PageSize, query.SearchTerm);

        return new PagedResponseDTO<PartBrandReadDTO>
        {
            Data = items.Select(ToDTO).ToList(),
            TotalCount = total,
            Page = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<PartBrandReadDTO?> GetByIdAsync(int id)
    {
        var brand = await _repo.GetActiveByIdAsync(id);
        return brand is null ? null : ToDTO(brand);
    }

    public async Task<List<PartBrandReadDTO>> GetAllForExportAsync(string? searchTerm)
    {
        var brands = await _repo.GetActiveForExportAsync(searchTerm);
        return brands.Select(ToDTO).ToList();
    }

    public async Task<(PartBrandResponse Response, PartBrandReadDTO? Brand)> CreateAsync(PartBrandCreateDTO dto)
    {
        var name = NormalizeName(dto.Name);
        if (name is null)
            return (PartBrandResponse.InvalidName, null);

        if (await _repo.ActiveNameExistsAsync(name))
            return (PartBrandResponse.DuplicateName, null);

        var brand = new PartBrand
        {
            Name = name,
            IsActive = true
        };

        var id = await _repo.CreateAsync(brand);
        if (id <= 0)
            return (PartBrandResponse.Failed, null);

        return (PartBrandResponse.Success, ToDTO(brand));
    }

    public async Task<PartBrandResponse> UpdateAsync(int id, PartBrandUpdateDTO dto)
    {
        var name = NormalizeName(dto.Name);
        if (name is null)
            return PartBrandResponse.InvalidName;

        var brand = await _repo.GetByIdForUpdateAsync(id);
        if (brand is null || !brand.IsActive)
            return PartBrandResponse.NotFound;

        if (await _repo.ActiveNameExistsAsync(name, id))
            return PartBrandResponse.DuplicateName;

        brand.Name = name;
        await _repo.SaveChangesAsync();
        return PartBrandResponse.Success;
    }

    public async Task<PartBrandResponse> DeleteAsync(int id)
    {
        var brand = await _repo.GetByIdForUpdateAsync(id);
        if (brand is null || !brand.IsActive)
            return PartBrandResponse.NotFound;

        brand.IsActive = false;
        await _repo.SaveChangesAsync();
        return PartBrandResponse.Success;
    }

    public async Task<PartBrandResponse> RestoreAsync(int id)
    {
        var brand = await _repo.GetByIdForUpdateAsync(id);
        if (brand is null)
            return PartBrandResponse.NotFound;

        if (brand.IsActive)
            return PartBrandResponse.Success;

        if (await _repo.ActiveNameExistsAsync(brand.Name, id))
            return PartBrandResponse.DuplicateName;

        brand.IsActive = true;
        await _repo.SaveChangesAsync();
        return PartBrandResponse.Success;
    }

    private static string? NormalizeName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        return name.Trim();
    }

    private static PartBrandReadDTO ToDTO(PartBrand brand)
    {
        return new PartBrandReadDTO
        {
            Id = brand.Id,
            Name = brand.Name
        };
    }
}
