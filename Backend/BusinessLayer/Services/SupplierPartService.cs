using BusinessLayer.DTOs.SupplierParts;
using BusinessLayer.Enums;
using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services;

public class SupplierPartService
{
    private readonly SupplierPartRepository _repo;
    private readonly GeneralSettingsService _generalSettingsService;

    public SupplierPartService(
        SupplierPartRepository repo,
        GeneralSettingsService generalSettingsService)
    {
        _repo = repo;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<SupplierPartPagedResponseDTO> GetPagedAsync(SupplierPartQueryDTO query)
    {
        var (items, totalCount) = await _repo.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.SupplierId,
            ToIsActive(query.Status),
            query.CategoryId);

        return await ToPagedResponseAsync(items, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<SupplierPartPagedResponseDTO> SearchAsync(SupplierPartSearchDTO query)
    {
        var (items, totalCount) = await _repo.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.SupplierId,
            ToIsActive(query.Status),
            query.CategoryId,
            query.SearchTerm.Trim());

        return await ToPagedResponseAsync(items, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<AvailablePartPagedResponseDTO> SearchAvailablePartsAsync(
        SupplierPartSearchDTO query)
    {
        var (items, totalCount) = await _repo.SearchAvailablePartsAsync(
            query.SearchTerm.Trim(),
            query.PageNumber,
            query.PageSize,
            query.SupplierId,
            query.CategoryId);

        return new AvailablePartPagedResponseDTO
        {
            Items = items.Select(ToAvailablePartDTO).ToList(),
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalPages = CalculateTotalPages(totalCount, query.PageSize)
        };
    }

    public async Task<SupplierPartDetailsDTO?> GetDetailsAsync(int id)
    {
        var item = await _repo.GetDetailsAsync(id);
        return item is null ? null : await ToDetailsDTOAsync(item);
    }

    public async Task<SupplierPartOperationResult> CreatePartAndLinkAsync(CreatePartAndLinkDTO dto)
    {
        var sku = dto.SKU.Trim();
        var name = dto.Name.Trim();
        var barcode = Normalize(dto.Barcode);

        if (!await _repo.ActiveSupplierExistsAsync(dto.SupplierId) ||
            !await _repo.ActiveCategoryExistsAsync(dto.CategoryId) ||
            !await _repo.ActiveBrandExistsAsync(dto.BrandId))
            return SupplierPartOperationResult.InvalidReference;

        if (await _repo.SkuExistsAsync(sku))
            return SupplierPartOperationResult.DuplicateSku;

        if (barcode is not null && await _repo.BarcodeExistsAsync(barcode))
            return SupplierPartOperationResult.DuplicateBarcode;

        var now = DateTime.UtcNow;
        var part = new Part
        {
            Sku = sku,
            Name = name,
            CategoryId = dto.CategoryId,
            BrandId = dto.BrandId,
            CostPrice = decimal.Round(dto.CostPrice, 2),
            SellingPrice = decimal.Round(dto.SellingPrice, 2),
            QuantityInStock = 0,
            MinimumStock = dto.MinimumStock,
            Location = Normalize(dto.Location),
            Barcode = barcode,
            Description = Normalize(dto.Description),
            IsActive = true,
            CreatedAt = now
        };

        var supplierPart = new SupplierPart
        {
            SupplierId = dto.SupplierId,
            SupplierPartNumber = Normalize(dto.SupplierPartNumber),
            IsActive = true,
            CreatedAt = now
        };

        try
        {
            var result = await _repo.CreatePartAndLinkAsync(part, supplierPart);
            return new SupplierPartOperationResult(SupplierPartOperationStatus.Success, await ToDetailsDTOAsync(result));
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            return SupplierPartOperationResult.Conflict;
        }
    }

    public async Task<SupplierPartOperationResult> LinkExistingPartAsync(SupplierPartCreateDTO dto)
    {
        var supplierPartNumber = Normalize(dto.SupplierPartNumber);
        if (!await _repo.ActiveSupplierExistsAsync(dto.SupplierId) ||
            !await _repo.ActivePartExistsAsync(dto.PartId))
            return SupplierPartOperationResult.InvalidReference;

        var existing = await _repo.GetBySupplierAndPartAsync(dto.SupplierId, dto.PartId);
        if (existing is not null)
        {
            if (existing.IsActive)
                return SupplierPartOperationResult.AlreadyLinked;

            var reactivated = await _repo.ReactivateAsync(existing, supplierPartNumber);
            return new SupplierPartOperationResult(
                SupplierPartOperationStatus.Success, await ToDetailsDTOAsync(reactivated));
        }

        var supplierPart = new SupplierPart
        {
            SupplierId = dto.SupplierId,
            PartId = dto.PartId,
            SupplierPartNumber = supplierPartNumber,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            var result = await _repo.CreateAsync(supplierPart);
            return new SupplierPartOperationResult(SupplierPartOperationStatus.Success, await ToDetailsDTOAsync(result));
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            return SupplierPartOperationResult.Conflict;
        }
    }

    public async Task<SupplierPartOperationResult> UpdateAsync(int id, SupplierPartUpdateDTO dto)
    {
        var supplierPart = await _repo.GetTrackedAsync(id);
        if (supplierPart is null)
            return SupplierPartOperationResult.NotFound;

        supplierPart.SupplierPartNumber = Normalize(dto.SupplierPartNumber);
        supplierPart.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync();
        return SupplierPartOperationResult.SuccessOnly;
    }

    public async Task<SupplierPartOperationResult> DeactivateAsync(int id)
    {
        var supplierPart = await _repo.GetTrackedAsync(id);
        if (supplierPart is null)
            return SupplierPartOperationResult.NotFound;

        if (!supplierPart.IsActive)
            return SupplierPartOperationResult.AlreadyInactive;

        supplierPart.IsActive = false;
        supplierPart.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync();
        return SupplierPartOperationResult.SuccessOnly;
    }

    public async Task<SupplierPartOperationResult> ReactivateAsync(int id)
    {
        var supplierPart = await _repo.GetTrackedAsync(id);
        if (supplierPart is null)
            return SupplierPartOperationResult.NotFound;

        if (supplierPart.IsActive)
            return SupplierPartOperationResult.AlreadyActive;

        if (!supplierPart.Supplier.IsActive || !supplierPart.Part.IsActive)
            return SupplierPartOperationResult.InvalidReference;

        supplierPart.IsActive = true;
        supplierPart.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync();
        return SupplierPartOperationResult.SuccessOnly;
    }

    private static bool? ToIsActive(SupplierPartStatus status) => status switch
    {
        SupplierPartStatus.Active => true,
        SupplierPartStatus.Inactive => false,
        _ => null
    };

    private async Task<SupplierPartPagedResponseDTO> ToPagedResponseAsync(
        List<SupplierPartListModel> items, int totalCount, int pageNumber, int pageSize)
    {
        var mappedItems = new List<SupplierPartListDTO>(items.Count);
        foreach (var item in items)
        {
            mappedItems.Add(new SupplierPartListDTO
            {
                SupplierPartId = item.SupplierPartId,
                SupplierId = item.SupplierId,
                SupplierName = item.SupplierName,
                PartId = item.PartId,
                PartName = item.PartName,
                SKU = item.SKU,
                SupplierPartNumber = item.SupplierPartNumber,
                CategoryId = item.CategoryId,
                CategoryName = item.CategoryName,
                BrandId = item.BrandId,
                BrandName = item.BrandName,
                CostPrice = item.CostPrice,
                SellingPrice = item.SellingPrice,
                IsActive = item.IsActive,
                CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.CreatedAt),
                UpdatedAt = item.UpdatedAt.HasValue
                    ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.UpdatedAt.Value)
                    : null
            });
        }

        return new SupplierPartPagedResponseDTO
        {
            Items = mappedItems,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = CalculateTotalPages(totalCount, pageSize)
        };
    }

    private async Task<SupplierPartDetailsDTO> ToDetailsDTOAsync(SupplierPartDetailsModel item) => new()
    {
        Id = item.Id,
        SupplierId = item.SupplierId,
        SupplierName = item.SupplierName,
        SupplierPartNumber = item.SupplierPartNumber,
        IsActive = item.IsActive,
        CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.CreatedAt),
        UpdatedAt = item.UpdatedAt.HasValue
            ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.UpdatedAt.Value)
            : null,
        PartId = item.PartId,
        PartName = item.PartName,
        SKU = item.SKU,
        CategoryId = item.CategoryId,
        CategoryName = item.CategoryName,
        BrandId = item.BrandId,
        BrandName = item.BrandName,
        QuantityInStock = item.QuantityInStock,
        MinimumStock = item.MinimumStock,
        CostPrice = item.CostPrice,
        SellingPrice = item.SellingPrice,
        Barcode = item.Barcode,
        Location = item.Location,
        Description = item.Description
    };

    private static AvailablePartDTO ToAvailablePartDTO(AvailablePartModel item) => new()
    {
        PartId = item.PartId,
        PartName = item.PartName,
        SKU = item.SKU,
        CategoryId = item.CategoryId,
        CategoryName = item.CategoryName,
        BrandId = item.BrandId,
        BrandName = item.BrandName,
        QuantityInStock = item.QuantityInStock,
        CostPrice = item.CostPrice,
        SellingPrice = item.SellingPrice,
        IsActive = item.IsActive,
        AlreadyLinked = item.AlreadyLinked
    };

    private static int CalculateTotalPages(int totalCount, int pageSize) =>
        (int)Math.Ceiling(totalCount / (double)pageSize);

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException { Number: 2601 or 2627 };
    }
}

public sealed class SupplierPartOperationResult
{
    public SupplierPartOperationStatus Status { get; }
    public SupplierPartDetailsDTO? Details { get; }

    public SupplierPartOperationResult(SupplierPartOperationStatus status, SupplierPartDetailsDTO? details = null)
    {
        Status = status;
        Details = details;
    }

    public static SupplierPartOperationResult SuccessOnly => new(SupplierPartOperationStatus.Success);
    public static SupplierPartOperationResult AlreadyLinked => new(SupplierPartOperationStatus.AlreadyLinked);
    public static SupplierPartOperationResult NotFound => new(SupplierPartOperationStatus.NotFound);
    public static SupplierPartOperationResult InvalidReference => new(SupplierPartOperationStatus.InvalidReference);
    public static SupplierPartOperationResult DuplicateSku => new(SupplierPartOperationStatus.DuplicateSku);
    public static SupplierPartOperationResult DuplicateBarcode => new(SupplierPartOperationStatus.DuplicateBarcode);
    public static SupplierPartOperationResult Conflict => new(SupplierPartOperationStatus.Conflict);
    public static SupplierPartOperationResult AlreadyInactive => new(SupplierPartOperationStatus.AlreadyInactive);
    public static SupplierPartOperationResult AlreadyActive => new(SupplierPartOperationStatus.AlreadyActive);
}
