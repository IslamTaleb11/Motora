using DataAccessLayer.Entities;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DataAccessLayer.Repositories;

public class PartsPurchaseRepository
{
    private readonly AppDbContext _db;

    public PartsPurchaseRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> ActiveSupplierExistsAsync(int supplierId)
    {
        return await _db.Suppliers.AnyAsync(s => s.Id == supplierId && s.IsActive);
    }

    public async Task<bool> ActiveCategoriesAndBrandsExistAsync(
        IReadOnlyCollection<int> categoryIds,
        IReadOnlyCollection<int> brandIds)
    {
        var categoriesExist = await _db.PartCategories
            .CountAsync(c => c.IsActive && categoryIds.Contains(c.Id)) == categoryIds.Distinct().Count();

        if (!categoriesExist)
            return false;

        return await _db.PartBrands
            .CountAsync(b => b.IsActive && brandIds.Contains(b.Id)) == brandIds.Distinct().Count();
    }

    public async Task<bool> AnySkuExistsAsync(IReadOnlyCollection<string> skus)
    {
        return await _db.Parts.AnyAsync(part => skus.Contains(part.Sku));
    }

    public async Task<List<Part>> GetPartsBySkusAsync(IReadOnlyCollection<string> skus)
    {
        var normalizedSkus = skus
            .Select(sku => sku.Trim().ToLower())
            .Distinct()
            .ToArray();

        return await _db.Parts
            .Where(part => normalizedSkus.Contains(part.Sku.ToLower()))
            .ToListAsync();
    }

    public async Task<List<Part>> GetPartsByIdsAsync(IReadOnlyCollection<int> partIds)
    {
        return await _db.Parts
            .Where(part => partIds.Contains(part.Id))
            .ToListAsync();
    }

    public async Task<bool> ActivePartsAndSupplierLinksExistAsync(
        int supplierId, IReadOnlyCollection<int> partIds)
    {
        if (partIds.Count == 0)
            return true;

        var distinctPartIds = partIds.Distinct().ToArray();
        var activeParts = await _db.Parts
            .CountAsync(part => partIds.Contains(part.Id) && part.IsActive);

        if (activeParts != distinctPartIds.Length)
            return false;

        var activeLinks = await _db.SupplierParts
            .CountAsync(link => link.SupplierId == supplierId &&
                distinctPartIds.Contains(link.PartId) && link.IsActive);

        return activeLinks == distinctPartIds.Length;
    }

    public async Task<(List<PartsPurchaseListModel> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, int? supplierId, PurchaseStatus? status,
        PaymentStatus? paymentStatus, DateTime? dateFrom, DateTime? dateTo)
    {
        var query = BuildFilteredQuery(supplierId, status, paymentStatus, dateFrom, dateTo);
        var total = await query.CountAsync();
        var items = await ProjectList(query)
            .OrderByDescending(p => p.PurchaseDate)
            .ThenByDescending(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<(List<PartsPurchaseListModel> Items, int TotalCount)> SearchPagedAsync(
        string searchTerm, int pageNumber, int pageSize, int? supplierId, PurchaseStatus? status,
        PaymentStatus? paymentStatus, DateTime? dateFrom, DateTime? dateTo)
    {
        var query = BuildFilteredQuery(supplierId, status, paymentStatus, dateFrom, dateTo);
        var parsedId = int.TryParse(searchTerm, out var purchaseId) ? purchaseId : (int?)null;
        query = query.Where(p =>
            (parsedId.HasValue && p.Id == parsedId.Value) ||
            p.Supplier.Name.Contains(searchTerm));

        var total = await query.CountAsync();
        var items = await ProjectList(query)
            .OrderByDescending(p => p.PurchaseDate)
            .ThenByDescending(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<PartsPurchaseDetailsModel?> GetDetailsAsync(int id)
    {
        return await _db.PartsPurchases
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PartsPurchaseDetailsModel
            {
                Id = p.Id,
            PurchaseNumber = p.PurchaseNumber,
                SupplierId = p.SupplierId,
                SupplierName = p.Supplier.Name,
                PurchaseDate = p.PurchaseDate,
                TotalAmount = p.TotalAmount,
                Status = p.Status,
                PaymentStatus = p.PaymentStatus,
                Notes = p.Notes,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                Items = p.PurchasesItems.Select(i => new PartsPurchaseItemDetailsModel
                {
                    Id = i.Id,
                    PartId = i.PartId,
                    SKU = i.Part.Sku,
                    PartName = i.Part.Name,
                    CategoryName = i.Part.Category.Name,
                    BrandName = i.Part.Brand.Name,
                    Quantity = i.Quantity,
                    UnitCost = i.UnitCost,
                    TotalPrice = i.TotalPrice
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<PartsPurchaseItemDetailsModel>> GetItemsByPurchaseIdAsync(int purchaseId)
    {
        return await _db.PurchasesItems
            .AsNoTracking()
            .Where(item => item.PurchaseId == purchaseId)
            .Select(item => new PartsPurchaseItemDetailsModel
            {
                Id = item.Id,
                PartId = item.PartId,
                SKU = item.Part.Sku,
                PartName = item.Part.Name,
                CategoryName = item.Part.Category.Name,
                BrandName = item.Part.Brand.Name,
                Quantity = item.Quantity,
                UnitCost = item.UnitCost,
                TotalPrice = item.TotalPrice
            })
            .ToListAsync();
    }

    public async Task<(int Total, int Pending, int Received, int Cancelled, decimal Amount)> GetStatisticsAsync()
    {
        var total = await _db.PartsPurchases.CountAsync();
        var pending = await _db.PartsPurchases.CountAsync(p => p.Status == PurchaseStatus.Pending);
        var received = await _db.PartsPurchases.CountAsync(p => p.Status == PurchaseStatus.Received);
        var cancelled = await _db.PartsPurchases.CountAsync(p => p.Status == PurchaseStatus.Cancelled);
        var amount = await _db.PartsPurchases.Where(p => p.PaymentStatus == PaymentStatus.Paid).Select(p => (decimal?)p.TotalAmount).SumAsync() ?? 0m;
        return (total, pending, received, cancelled, amount);
    }

    private IQueryable<PartsPurchase> BuildFilteredQuery(
        int? supplierId, PurchaseStatus? status, PaymentStatus? paymentStatus,
        DateTime? dateFrom, DateTime? dateTo)
    {
        var query = _db.PartsPurchases.AsNoTracking().AsQueryable();
        if (supplierId.HasValue) query = query.Where(p => p.SupplierId == supplierId.Value);
        if (status.HasValue) query = query.Where(p => p.Status == status.Value);
        if (paymentStatus.HasValue) query = query.Where(p => p.PaymentStatus == paymentStatus.Value);
        if (dateFrom.HasValue) query = query.Where(p => p.PurchaseDate >= dateFrom.Value);
        if (dateTo.HasValue) query = query.Where(p => p.PurchaseDate < dateTo.Value);
        return query;
    }

    private static IQueryable<PartsPurchaseListModel> ProjectList(IQueryable<PartsPurchase> query)
    {
        return query.Select(p => new PartsPurchaseListModel
        {
            Id = p.Id,
            PurchaseNumber = p.PurchaseNumber,
            SupplierId = p.SupplierId,
            SupplierName = p.Supplier.Name,
            PurchaseDate = p.PurchaseDate,
            NumberOfItems = p.PurchasesItems.Count,
            TotalQuantity = p.PurchasesItems.Sum(i => (int?)i.Quantity) ?? 0,
            TotalAmount = p.TotalAmount,
            Status = p.Status,
            PaymentStatus = p.PaymentStatus,
            Notes = p.Notes
        });
    }

    public async Task<PartsPurchase?> GetForUpdateAsync(int id)
    {
        return await _db.PartsPurchases
            .Include(p => p.PurchasesItems)
            .ThenInclude(i => i.Part)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<PartsPurchaseOperationResponse> ReceiveAsync(int id, int createdByUserId)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var purchase = await GetForUpdateAsync(id);
            if (purchase is null)
                return PartsPurchaseOperationResponse.NotFound;
            if (purchase.Status != PurchaseStatus.Pending)
                return PartsPurchaseOperationResponse.InvalidState;

            var now = DateTime.UtcNow;
            var stockMovements = new List<StockMovement>();
            foreach (var item in purchase.PurchasesItems)
            {
                var quantityBefore = item.Part.QuantityInStock;
                item.Part.QuantityInStock += item.Quantity;
                item.Part.UpdatedAt = now;
                stockMovements.Add(new StockMovement
                {
                    PartId = item.PartId,
                    MovementType = MovementType.Purchase,
                    Quantity = item.Quantity,
                    QuantityBefore = quantityBefore,
                    QuantityAfter = item.Part.QuantityInStock,
                    ReferenceType = ReferenceType.PartsPurchase,
                    ReferenceId = purchase.Id,
                    Reason = "Parts purchase received",
                    CreatedByUserId = createdByUserId,
                    CreatedAt = now
                });
            }

            purchase.Status = PurchaseStatus.Received;
            purchase.PaymentStatus = PaymentStatus.Paid;
            purchase.UpdatedAt = now;
            await _db.StockMovements.AddRangeAsync(stockMovements);
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return PartsPurchaseOperationResponse.Success;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<PartsPurchaseOperationResponse> CancelAsync(int id)
    {
        var purchase = await _db.PartsPurchases.FirstOrDefaultAsync(p => p.Id == id);
        if (purchase is null)
            return PartsPurchaseOperationResponse.NotFound;
        if (purchase.Status != PurchaseStatus.Pending)
            return PartsPurchaseOperationResponse.InvalidState;

        purchase.Status = PurchaseStatus.Cancelled;
        purchase.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return PartsPurchaseOperationResponse.Success;
    }

    public async Task<PartsPurchaseOperationResponse> UpdateAsync(
        int id, int supplierId, DateTime purchaseDate, PaymentStatus paymentStatus, string? notes)
    {

        var purchase = await _db.PartsPurchases.FirstOrDefaultAsync(p => p.Id == id);
        if (purchase is null)
            return PartsPurchaseOperationResponse.NotFound;

        if ((purchase.Status == PurchaseStatus.Received && purchase.PaymentStatus == PaymentStatus.Paid) || purchase.Status
            == PurchaseStatus.Cancelled)
        {
            return PartsPurchaseOperationResponse.InvalidState;
        }

        if (!await ActiveSupplierExistsAsync(supplierId))
            return PartsPurchaseOperationResponse.SupplierNotFound;

        purchase.SupplierId = supplierId;
        purchase.PurchaseDate = purchaseDate;
        purchase.PaymentStatus = paymentStatus;
        purchase.Notes = notes;
        purchase.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return PartsPurchaseOperationResponse.Success;
    }

    public async Task<(PartsPurchase Purchase, List<Part> Parts, List<PurchasesItem> Items)> CreateAggregateAsync(
        PartsPurchase purchase,
        List<Part> parts,
        IReadOnlyList<int> quantities,
        IReadOnlyList<decimal> unitCosts,
        int createdByUserId)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        try
        {
            await _db.PartsPurchases.AddAsync(purchase);
            await _db.SaveChangesAsync();

            var items = parts.Select((part, index) => new PurchasesItem
            {
                PartId = part.Id,
                PurchaseId = purchase.Id,
                Quantity = quantities[index],
                UnitCost = unitCosts[index],
                TotalPrice = decimal.Round(quantities[index] * unitCosts[index], 2)
            }).ToList();

            await _db.PurchasesItems.AddRangeAsync(items);
            await _db.SaveChangesAsync();

            if (purchase.Status == PurchaseStatus.Received)
            {
                var stockMovements = parts.Select((part, index) => new StockMovement
                {
                    PartId = part.Id,
                    MovementType = MovementType.Purchase,
                    Quantity = quantities[index],
                    QuantityBefore = part.QuantityInStock - quantities[index],
                    QuantityAfter = part.QuantityInStock,
                    ReferenceType = ReferenceType.PartsPurchase,
                    ReferenceId = purchase.Id,
                    Reason = "Parts purchase received",
                    CreatedByUserId = createdByUserId,
                    CreatedAt = DateTime.UtcNow
                }).ToList();

                await _db.StockMovements.AddRangeAsync(stockMovements);
                await _db.SaveChangesAsync();
            }

            await transaction.CommitAsync();
            return (purchase, parts, items);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
