using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Repositories;

public class SupplierPartRepository
{
    private readonly AppDbContext _db;

    public SupplierPartRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(List<SupplierPartListModel> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, int? supplierId, bool? isActive, int? categoryId,
        string? searchTerm = null)
    {
        var query = BuildQuery(supplierId, isActive, categoryId, searchTerm);
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(item => item.CreatedAt)
            .ThenByDescending(item => item.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(ProjectList())
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(List<AvailablePartModel> Items, int TotalCount)> SearchAvailablePartsAsync(
        string searchTerm, int pageNumber, int pageSize, int? supplierId, int? categoryId)
    {
        var query = _db.Parts
            .AsNoTracking()
            .Where(part => part.IsActive)
            .Where(part => part.CategoryId == categoryId)
            .Where(part =>
                part.Name.Contains(searchTerm) ||
                part.Sku.Contains(searchTerm) ||
                (part.Barcode != null && part.Barcode.Contains(searchTerm)));

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(part => part.Name)
            .ThenBy(part => part.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(part => new AvailablePartModel
            {
                PartId = part.Id,
                PartName = part.Name,
                SKU = part.Sku,
                CategoryId = part.CategoryId,
                CategoryName = part.Category.Name,
                BrandId = part.BrandId,
                BrandName = part.Brand.Name,
                QuantityInStock = part.QuantityInStock,
                CostPrice = part.CostPrice,
                SellingPrice = part.SellingPrice,
                IsActive = part.IsActive,
                AlreadyLinked = supplierId.HasValue && part.SupplierParts
                    .Any(supplierPart => supplierPart.SupplierId == supplierId.Value)
            })
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<SupplierPartDetailsModel?> GetDetailsAsync(int id)
    {
        return await _db.SupplierParts
            .AsNoTracking()
            .Where(supplierPart => supplierPart.Id == id)
            .Select(ProjectDetails())
            .FirstOrDefaultAsync();
    }

    public Task<bool> ActiveSupplierExistsAsync(int supplierId)
    {
        return _db.Suppliers.AnyAsync(supplier => supplier.Id == supplierId && supplier.IsActive);
    }

    public Task<bool> ActivePartExistsAsync(int partId)
    {
        return _db.Parts.AnyAsync(part => part.Id == partId && part.IsActive);
    }

    public Task<bool> ActiveCategoryExistsAsync(int categoryId)
    {
        return _db.PartCategories.AnyAsync(category => category.Id == categoryId && category.IsActive);
    }

    public Task<bool> ActiveBrandExistsAsync(int brandId)
    {
        return _db.PartBrands.AnyAsync(brand => brand.Id == brandId && brand.IsActive);
    }

    public Task<bool> SkuExistsAsync(string sku)
    {
        return _db.Parts.AnyAsync(part => part.Sku == sku);
    }

    public Task<bool> BarcodeExistsAsync(string barcode)
    {
        return _db.Parts.AnyAsync(part => part.Barcode == barcode);
    }

    public Task<SupplierPart?> GetTrackedAsync(int id)
    {
        return _db.SupplierParts
            .Include(supplierPart => supplierPart.Supplier)
            .Include(supplierPart => supplierPart.Part)
            .FirstOrDefaultAsync(supplierPart => supplierPart.Id == id);
    }

    public Task<SupplierPart?> GetBySupplierAndPartAsync(int supplierId, int partId)
    {
        return _db.SupplierParts
            .FirstOrDefaultAsync(supplierPart =>
                supplierPart.SupplierId == supplierId && supplierPart.PartId == partId);
    }

    public async Task<SupplierPartDetailsModel> CreateAsync(SupplierPart supplierPart)
    {
        await _db.SupplierParts.AddAsync(supplierPart);
        await _db.SaveChangesAsync();
        return (await GetDetailsAsync(supplierPart.Id))!;
    }

    public async Task<SupplierPartDetailsModel> ReactivateAsync(
        SupplierPart supplierPart, string? supplierPartNumber)
    {
        supplierPart.IsActive = true;
        supplierPart.SupplierPartNumber = supplierPartNumber ?? supplierPart.SupplierPartNumber;
        supplierPart.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (await GetDetailsAsync(supplierPart.Id))!;
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }

    public async Task<SupplierPartDetailsModel> CreatePartAndLinkAsync(
        Part part, SupplierPart supplierPart)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            await _db.Parts.AddAsync(part);
            await _db.SaveChangesAsync();

            supplierPart.PartId = part.Id;
            await _db.SupplierParts.AddAsync(supplierPart);
            await _db.SaveChangesAsync();

            await transaction.CommitAsync();
            return (await GetDetailsAsync(supplierPart.Id))!;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private IQueryable<SupplierPart> BuildQuery(
        int? supplierId, bool? isActive, int? categoryId, string? searchTerm)
    {
        var query = _db.SupplierParts
            .AsNoTracking()
            .Where(supplierPart => supplierId == null || supplierPart.SupplierId == supplierId)
            .Where(supplierPart => !isActive.HasValue || supplierPart.IsActive == isActive)
            .Where(supplierPart => categoryId == null || supplierPart.Part.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(supplierPart =>
                supplierPart.Supplier.Name.Contains(searchTerm) ||
                supplierPart.Part.Name.Contains(searchTerm) ||
                supplierPart.Part.Sku.Contains(searchTerm) ||
                (supplierPart.SupplierPartNumber != null && supplierPart.SupplierPartNumber.Contains(searchTerm)));
        }

        return query;
    }

    private static System.Linq.Expressions.Expression<Func<SupplierPart, SupplierPartListModel>> ProjectList()
    {
        return supplierPart => new SupplierPartListModel
        {
            SupplierPartId = supplierPart.Id,
            SupplierId = supplierPart.SupplierId,
            SupplierName = supplierPart.Supplier.Name,
            PartId = supplierPart.PartId,
            PartName = supplierPart.Part.Name,
            SKU = supplierPart.Part.Sku,
            SupplierPartNumber = supplierPart.SupplierPartNumber,
            CategoryId = supplierPart.Part.CategoryId,
            CategoryName = supplierPart.Part.Category.Name,
            BrandId = supplierPart.Part.BrandId,
            BrandName = supplierPart.Part.Brand.Name,
            CostPrice = supplierPart.Part.CostPrice,
            SellingPrice = supplierPart.Part.SellingPrice,
            IsActive = supplierPart.IsActive,
            CreatedAt = supplierPart.CreatedAt,
            UpdatedAt = supplierPart.UpdatedAt
        };
    }

    private static System.Linq.Expressions.Expression<Func<SupplierPart, SupplierPartDetailsModel>> ProjectDetails()
    {
        return supplierPart => new SupplierPartDetailsModel
        {
            Id = supplierPart.Id,
            SupplierId = supplierPart.SupplierId,
            SupplierName = supplierPart.Supplier.Name,
            SupplierPartNumber = supplierPart.SupplierPartNumber,
            IsActive = supplierPart.IsActive,
            CreatedAt = supplierPart.CreatedAt,
            UpdatedAt = supplierPart.UpdatedAt,
            PartId = supplierPart.PartId,
            PartName = supplierPart.Part.Name,
            SKU = supplierPart.Part.Sku,
            CategoryId = supplierPart.Part.CategoryId,
            CategoryName = supplierPart.Part.Category.Name,
            BrandId = supplierPart.Part.BrandId,
            BrandName = supplierPart.Part.Brand.Name,
            QuantityInStock = supplierPart.Part.QuantityInStock,
            MinimumStock = supplierPart.Part.MinimumStock,
            CostPrice = supplierPart.Part.CostPrice,
            SellingPrice = supplierPart.Part.SellingPrice,
            Barcode = supplierPart.Part.Barcode,
            Location = supplierPart.Part.Location,
            Description = supplierPart.Part.Description
        };
    }
}
