using BusinessLayer.DTOs.Parts;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public class PartsPurchaseService
{
    private readonly PartsPurchaseRepository _repo;
    private readonly GeneralSettingsService _generalSettingsService;

    public PartsPurchaseService(PartsPurchaseRepository repo, GeneralSettingsService generalSettingsService)
    {
        _repo = repo;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<PartsPurchasePagedResponseDTO> GetPagedAsync(PartsPurchaseQueryDTO query)
    {
        var (items, total) = await _repo.GetPagedAsync(
            query.PageNumber, query.PageSize, query.SupplierId, query.Status,
            query.PaymentStatus, query.DateFrom, InclusiveDateTo(query.DateTo));

        return await ToPagedResponse(items, total, query.PageNumber, query.PageSize);
    }

    public async Task<PartsPurchasePagedResponseDTO> SearchAsync(PartsPurchaseSearchDTO query)
    {
        var (items, total) = await _repo.SearchPagedAsync(
            query.SearchTerm.Trim(), query.PageNumber, query.PageSize, query.SupplierId,
            query.Status, query.PaymentStatus, query.DateFrom, InclusiveDateTo(query.DateTo));

        return await ToPagedResponse(items, total, query.PageNumber, query.PageSize);
    }

    public async Task<PartsPurchaseStatisticsDTO> GetStatisticsAsync()
    {
        var (total, pending, received, cancelled, amount) = await _repo.GetStatisticsAsync();
        return new PartsPurchaseStatisticsDTO
        {
            TotalPurchases = total,
            PendingPurchases = pending,
            ReceivedPurchases = received,
            CancelledPurchases = cancelled,
            TotalPurchaseAmount = amount
        };
    }

    public async Task<PartsPurchaseDetailsDTO?> GetDetailsAsync(int id)
    {
        var details = await _repo.GetDetailsAsync(id);
        if (details is null) return null;
        return new PartsPurchaseDetailsDTO
        {
            Id = details.Id,
            PurchaseNumber = details.PurchaseNumber,
            SupplierId = details.SupplierId,
            SupplierName = details.SupplierName,
            PurchaseDate = details.PurchaseDate,
            TotalAmount = details.TotalAmount,
            Status = details.Status,
            PaymentStatus = details.PaymentStatus,
            Notes = details.Notes,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(details.CreatedAt),
            UpdatedAt = details.UpdatedAt.HasValue
                ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(details.UpdatedAt.Value)
                : null,
            Items = details.Items.Select(item => new PartsPurchaseItemDetailsDTO
            {
                Id = item.Id,
                PartId = item.PartId,
                SKU = item.SKU,
                PartName = item.PartName,
                CategoryName = item.CategoryName,
                BrandName = item.BrandName,
                Quantity = item.Quantity,
                UnitCost = item.UnitCost,
                TotalPrice = item.TotalPrice
            }).ToList()
        };
    }

    public async Task<List<PartsPurchaseItemDetailsDTO>> GetItemsByPurchaseIdAsync(int purchaseId)
    {
        var items = await _repo.GetItemsByPurchaseIdAsync(purchaseId);
        return items.Select(item => new PartsPurchaseItemDetailsDTO
        {
            Id = item.Id,
            PartId = item.PartId,
            SKU = item.SKU,
            PartName = item.PartName,
            CategoryName = item.CategoryName,
            BrandName = item.BrandName,
            Quantity = item.Quantity,
            UnitCost = item.UnitCost,
            TotalPrice = item.TotalPrice
        }).ToList();
    }

    private async Task<PartsPurchasePagedResponseDTO> ToPagedResponse(
        List<DataAccessLayer.Models.PartsPurchaseListModel> items, int total, int page, int pageSize)
    {
        var dtos = new List<PartsPurchaseListDTO>();
        foreach (var item in items)
        {
            dtos.Add(new PartsPurchaseListDTO
            {
                Id = item.Id,
                PurchaseNumber = item.PurchaseNumber,
                SupplierId = item.SupplierId,
                SupplierName = item.SupplierName,
                PurchaseDate = item.PurchaseDate,
                NumberOfItems = item.NumberOfItems,
                TotalQuantity = item.TotalQuantity,
                TotalAmount = item.TotalAmount,
                Status = item.Status,
                PaymentStatus = item.PaymentStatus,
                Notes = item.Notes
            });
        }

        return new PartsPurchasePagedResponseDTO
        {
            Items = dtos,
            TotalCount = total,
            PageNumber = page,
            PageSize = pageSize
        };
    }

    private static DateTime? InclusiveDateTo(DateTime? dateTo)
    {
        return dateTo?.Date.AddDays(1);
    }

    public async Task<PartsPurchaseOperationResponse> ReceiveAsync(int id, int createdByUserId)
    {
        return await _repo.ReceiveAsync(id, createdByUserId);
    }

    public async Task<PartsPurchaseOperationResponse> CancelAsync(int id)
    {
        return await _repo.CancelAsync(id);
    }

    public async Task<PartsPurchaseOperationResponse> UpdateAsync(int id, PartsPurchaseUpdateDTO dto)
    {
        if (dto.PurchaseDate == default || !Enum.IsDefined(dto.PaymentStatus))
            return PartsPurchaseOperationResponse.InvalidState;

        return await _repo.UpdateAsync(
            id,
            dto.SupplierId,
            dto.PurchaseDate,
            dto.PaymentStatus,
            string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim());
    }

    public async Task<(PartsPurchaseResponse Response, PartsPurchaseCreateResponseDTO? Result)> CreateAsync(
        PartsPurchaseCreateDTO dto, int createdByUserId)
    {
        // Validate the purchase header before doing any database work.
        if (dto.Parts is null || dto.Parts.Count == 0 || !Enum.IsDefined(dto.Status) ||
            !Enum.IsDefined(dto.PaymentStatus) || dto.PurchaseDate == default)
            return (PartsPurchaseResponse.InvalidRequest, null);

        if (!await _repo.ActiveSupplierExistsAsync(dto.SupplierId))
            return (PartsPurchaseResponse.SupplierNotFound, null);

        var partIds = dto.Parts.Select(part => part.PartId).ToArray();
        if (partIds.Distinct().Count() != partIds.Length)
            return (PartsPurchaseResponse.InvalidRequest, null);

        var existingParts = await _repo.GetPartsByIdsAsync(partIds);
        if (existingParts.Count != partIds.Length)
            return (PartsPurchaseResponse.PartNotFound, null);

        if (!await _repo.ActivePartsAndSupplierLinksExistAsync(dto.SupplierId, partIds))
            return (PartsPurchaseResponse.InvalidRequest, null);

        var partsById = existingParts.ToDictionary(part => part.Id);
        var requestedTotal = dto.Parts.Sum(part => part.Quantity * partsById[part.PartId].CostPrice);
        var calculatedTotal = decimal.Round(requestedTotal, 2, MidpointRounding.AwayFromZero);

        var now = DateTime.UtcNow;

        // Build the purchase header using the calculated total rather than trusting a client total.
        var purchase = new PartsPurchase
        {
            PurchaseNumber = $"PP-{Guid.NewGuid():N}",
            SupplierId = dto.SupplierId,
            PurchaseDate = dto.PurchaseDate,
            TotalAmount = calculatedTotal,
            Status = dto.Status,
            PaymentStatus = dto.PaymentStatus,
            Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim(),
            CreatedAt = now,
            UpdatedAt = dto.Status == PurchaseStatus.Received ? now : null
        };
        var resolvedParts = dto.Parts.Select(request =>
        {
            var existingPart = partsById[request.PartId];
            if (dto.Status == PurchaseStatus.Received)
            {
                existingPart.QuantityInStock += request.Quantity;
                existingPart.UpdatedAt = now;
            }

            return existingPart;
        }).ToList();

        var quantities = dto.Parts.Select(part => part.Quantity).ToList();
        var unitCosts = dto.Parts.Select(part => decimal.Round(partsById[part.PartId].CostPrice, 2)).ToList();
        var (_, savedParts, purchaseItems) = await _repo.CreateAggregateAsync(
            purchase, resolvedParts, quantities, unitCosts, createdByUserId);

        var localCreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(purchase.CreatedAt);

        return (PartsPurchaseResponse.Success, new PartsPurchaseCreateResponseDTO
        {
            Id = purchase.Id,
            SupplierId = purchase.SupplierId,
            PurchaseDate = purchase.PurchaseDate,
            Status = purchase.Status,
            PaymentStatus = purchase.PaymentStatus,
            TotalAmount = purchase.TotalAmount,
            CreatedAt = localCreatedAt,
            Parts = savedParts.Select(part => new CreatedPartDTO
            {
                Id = part.Id,
                SKU = part.Sku,
                Name = part.Name
            }).ToList(),
            PurchaseItems = purchaseItems.Select(item => new CreatedPurchaseItemDTO
            {
                Id = item.Id,
                PartId = item.PartId,
                PurchaseId = item.PurchaseId,
                Quantity = item.Quantity,
                UnitCost = item.UnitCost,
                TotalPrice = item.TotalPrice
            }).ToList()
        });
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
