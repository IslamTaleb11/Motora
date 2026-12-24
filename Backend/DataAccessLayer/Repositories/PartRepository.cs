using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

public class PartRepository
{
    private readonly AppDbContext _db;

    public PartRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(List<PartListModel> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, string? searchTerm, bool includeInactive)
    {
        var query = _db.Parts
            .AsNoTracking()
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(part => part.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(part =>
                part.Sku.Contains(term) ||
                part.Name.Contains(term) ||
                (part.Barcode != null && part.Barcode.Contains(term)));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(part => part.Name)
            .ThenBy(part => part.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(part => new PartListModel
            {
                Id = part.Id,
                Sku = part.Sku,
                Name = part.Name,
                CategoryId = part.CategoryId,
                CategoryName = part.Category.Name,
                BrandId = part.BrandId,
                BrandName = part.Brand.Name,
                CostPrice = part.CostPrice,
                SellingPrice = part.SellingPrice,
                QuantityInStock = part.QuantityInStock,
                MinimumStock = part.MinimumStock,
                Location = part.Location,
                Barcode = part.Barcode,
                Description = part.Description,
                IsActive = part.IsActive,
                CreatedAt = part.CreatedAt,
                UpdatedAt = part.UpdatedAt,
                Suppliers = part.SupplierParts
                    .OrderBy(supplierPart => supplierPart.Supplier.Name)
                    .Select(supplierPart => new PartSupplierModel
                    {
                        Id = supplierPart.Id,
                        SupplierId = supplierPart.SupplierId,
                        SupplierName = supplierPart.Supplier.Name,
                        Phone = supplierPart.Supplier.Phone,
                        Email = supplierPart.Supplier.Email,
                        SupplierPartNumber = supplierPart.SupplierPartNumber,
                        IsActive = supplierPart.IsActive
                    })
                    .ToList()
            })
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<int> CountExistingPartsAsync(List<int> partIds)
    {
        return await _db.Parts
        .AsNoTracking()
        .CountAsync(p => p.IsActive && partIds.Contains(p.Id));
    }

    public async Task<bool> HasEnoughStockAsync(List<(int PartId, int Quantity)> requestedParts)
    {
        var partIds = requestedParts
            .Select(part => part.PartId)
            .Distinct()
            .ToList();

        var availableQuantities = await _db.Parts
            .AsNoTracking()
            .Where(part => part.IsActive && partIds.Contains(part.Id))
            .ToDictionaryAsync(part => part.Id, part => part.QuantityInStock);

        return requestedParts.All(part =>
            availableQuantities.TryGetValue(part.PartId, out var availableQuantity) &&
            part.Quantity <= availableQuantity);
    }


    public async Task<Dictionary<int, decimal>> GetPartsUnitPricesAsync(List<int> partIds)
    {
        return await _db.Parts
            .AsNoTracking()
            .Where(part => part.IsActive && partIds.Contains(part.Id))
            .ToDictionaryAsync(part => part.Id, part => part.SellingPrice);
    }

    public async Task<int> GetPartQuantity(int partId)
    {
        var part = await _db.Parts
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == partId && p.IsActive);
        return part?.QuantityInStock ?? 0;
    }

    public async Task<int> GetPartReservedStockQuantity(int partId)
    {
        var reservedQuantity = await _db.StockReservations
            .AsNoTracking()
            .Where(str => str.PartId == partId
                && (str.Status == Shared.Enums.StockReservationStatus.Active
                    || str.Status == Shared.Enums.StockReservationStatus.Pending))
            .SumAsync(str => (int?)str.Quantity) ?? 0;
        return reservedQuantity;
    }


}
