using BusinessLayer.DTOs.Common;
using BusinessLayer.DTOs.Parts;
using DataAccessLayer.Repositories;

namespace BusinessLayer.Services;

public class PartService
{
    private readonly PartRepository _repo;
    private readonly GeneralSettingsService _generalSettingsService;

    public PartService(PartRepository repo, GeneralSettingsService generalSettingsService)
    {
        _repo = repo;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<PagedResponseDTO<PartListDTO>> GetPagedAsync(PartQueryDTO query)
    {
        var (items, totalCount) = await _repo.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.SearchTerm,
            query.IncludeInactive);

        var dtos = new List<PartListDTO>();
        foreach (var item in items)
        {
            dtos.Add(new PartListDTO
            {
                Id = item.Id,
                Sku = item.Sku,
                Name = item.Name,
                CategoryId = item.CategoryId,
                CategoryName = item.CategoryName,
                BrandId = item.BrandId,
                BrandName = item.BrandName,
                CostPrice = item.CostPrice,
                SellingPrice = item.SellingPrice,
                QuantityInStock = item.QuantityInStock,
                MinimumStock = item.MinimumStock,
                Location = item.Location,
                Barcode = item.Barcode,
                Description = item.Description,
                IsActive = item.IsActive,
                CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.CreatedAt),
                UpdatedAt = item.UpdatedAt.HasValue
                    ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.UpdatedAt.Value)
                    : null,
                Suppliers = item.Suppliers.Select(supplier => new PartSupplierDTO
                {
                    Id = supplier.Id,
                    SupplierId = supplier.SupplierId,
                    SupplierName = supplier.SupplierName,
                    Phone = supplier.Phone,
                    Email = supplier.Email,
                    SupplierPartNumber = supplier.SupplierPartNumber,
                    IsActive = supplier.IsActive
                }).ToList()
            });
        }

        return new PagedResponseDTO<PartListDTO>
        {
            Data = dtos,
            TotalCount = totalCount,
            Page = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<int> CountExistingPartsAsync(List<int> partIds)
    {
        return await _repo.CountExistingPartsAsync(partIds);
    }

    public Task<bool> HasEnoughStockAsync(List<(int PartId, int Quantity)> requestedParts)
    {
        return _repo.HasEnoughStockAsync(requestedParts);
    }

    public async Task<Dictionary<int, decimal>> GetPartsUnitPricesAsync(List<int> partIds)
    {
        return await _repo.GetPartsUnitPricesAsync(partIds);
    }

    public async Task<int> GetPartQuantity(int partId)
    {
        return await _repo.GetPartQuantity(partId);
    }

    public async Task<int> GetPartReservedStockQuantity(int partId)
    {
        return await _repo.GetPartReservedStockQuantity(partId);
    }

    public async Task<bool> HasSufficientAvailableStockAsync(List<(int PartId, int Quantity)> requestedParts)
    {
        foreach (var part in requestedParts)
        {
            int partQuantity = await _repo.GetPartQuantity(part.PartId);
            int reservedQuantity = await _repo.GetPartReservedStockQuantity(part.PartId);

            int availableQuantity = partQuantity - reservedQuantity;

            if (availableQuantity < part.Quantity)
            {
                return false;
            }
        }
        return true;
    }
}
