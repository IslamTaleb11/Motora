using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Suppliers;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public class SupplierService
{
    private readonly SupplierRepository _repo;
    private readonly GeneralSettingsService _generalSettingsService;

    public SupplierService(SupplierRepository repo, GeneralSettingsService generalSettingsService)
    {
        _repo = repo;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<PagedResponseDTO<SupplierListDTO>> GetPagedAsync(SupplierQueryDTO query)
    {
        var (items, total) = await _repo.GetPagedAsync(
            query.PageNumber, query.PageSize, query.SearchTerm, query.Status);

        var data = new List<SupplierListDTO>(items.Count);
        foreach (var item in items)
            data.Add(await ToListDTOAsync(item));

        return new PagedResponseDTO<SupplierListDTO>
        {
            Data = data,
            TotalCount = total,
            Page = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<List<SupplierReadDTO>> GetAllForExportAsync()
    {
        var suppliers = await _repo.GetAllAsync();
        var result = new List<SupplierReadDTO>(suppliers.Count);
        foreach (var supplier in suppliers)
            result.Add(await ToReadDTOAsync(supplier));

        return result;
    }

    public async Task<SupplierCountDTO> GetCountsAsync()
    {
        var (total, active, inactive) = await _repo.GetCountsAsync();

        return new SupplierCountDTO
        {
            Total = total,
            Active = active,
            Inactive = inactive
        };
    }

    public async Task<SupplierReadDTO?> GetByIdAsync(int id)
    {
        var supplier = await _repo.GetByIdAsync(id);
        return supplier is null ? null : await ToReadDTOAsync(supplier);
    }

    public async Task<(SupplierResponseEnum.enResponse Response, SupplierReadDTO? Supplier)> CreateAsync(SupplierCreateDTO dto)
    {
        var taxNumber = dto.TaxNumber.Trim();

        // Tax numbers identify the supplier for invoicing, so they must stay unique.
        if (await _repo.TaxNumberExistsAsync(taxNumber))
            return (SupplierResponseEnum.enResponse.DuplicateTaxNumber, null);

        var supplier = new Supplier
        {
            Name = dto.Name.Trim(),
            Phone = dto.Phone.Trim(),
            Email = dto.Email.Trim(),
            Address = dto.Address.Trim(),
            TaxNumber = taxNumber,
            Notes = TrimOrNull(dto.Notes),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null,
            IsActive = true
        };

        var id = await _repo.CreateAsync(supplier);
        if (id <= 0)
            return (SupplierResponseEnum.enResponse.Failed, null);

        return (SupplierResponseEnum.enResponse.Success, await ToReadDTOAsync(supplier));
    }

    public async Task<SupplierResponseEnum.enResponse> UpdateAsync(int id, SupplierUpdateDTO dto)
    {
        var supplier = await _repo.GetByIdForUpdateAsync(id);
        if (supplier is null)
            return SupplierResponseEnum.enResponse.NotFound;

        var taxNumber = dto.TaxNumber.Trim();
        if (await _repo.TaxNumberExistsAsync(taxNumber, id))
            return SupplierResponseEnum.enResponse.DuplicateTaxNumber;

        supplier.Name = dto.Name.Trim();
        supplier.Phone = dto.Phone.Trim();
        supplier.Email = dto.Email.Trim();
        supplier.Address = dto.Address.Trim();
        supplier.TaxNumber = taxNumber;
        supplier.Notes = TrimOrNull(dto.Notes);
        supplier.UpdatedAt = DateTime.UtcNow;

        return await _repo.UpdateAsync(supplier)
            ? SupplierResponseEnum.enResponse.Success
            : SupplierResponseEnum.enResponse.Failed;
    }

    public async Task<(SupplierResponseEnum.enResponse Response, bool Changed)> SetActiveAsync(int id, bool isActive)
    {
        var (found, changed) = await _repo.SetActiveAsync(id, isActive);
        if (!found)
            return (SupplierResponseEnum.enResponse.NotFound, false);

        return (SupplierResponseEnum.enResponse.Success, changed);
    }

    private async Task<SupplierListDTO> ToListDTOAsync(Supplier supplier)
    {
        return new SupplierListDTO
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Phone = supplier.Phone,
            Email = supplier.Email,
            Address = supplier.Address,
            TaxNumber = supplier.TaxNumber,
            IsActive = supplier.IsActive,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(supplier.CreatedAt),
            UpdatedAt = supplier.UpdatedAt.HasValue
                ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(supplier.UpdatedAt.Value)
                : null
        };
    }

    private async Task<SupplierReadDTO> ToReadDTOAsync(Supplier supplier)
    {
        return new SupplierReadDTO
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Phone = supplier.Phone,
            Email = supplier.Email,
            Address = supplier.Address,
            TaxNumber = supplier.TaxNumber,
            Notes = supplier.Notes,
            IsActive = supplier.IsActive,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(supplier.CreatedAt),
            UpdatedAt = supplier.UpdatedAt.HasValue
                ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(supplier.UpdatedAt.Value)
                : null
        };
    }

    private static string? TrimOrNull(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
