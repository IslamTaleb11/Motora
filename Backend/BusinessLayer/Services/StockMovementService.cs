using BusinessLayer.DTOs.StockMovements;
using DataAccessLayer.Models;
using DataAccessLayer.Repositories;

namespace BusinessLayer.Services;

public class StockMovementService
{
    private readonly StockMovementRepository _repo;
    private readonly GeneralSettingsService _generalSettingsService;

    public StockMovementService(StockMovementRepository repo, GeneralSettingsService generalSettingsService)
    {
        _repo = repo;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<StockMovementPagedResponseDTO> GetPagedAsync(StockMovementQueryDTO query)
    {
        var (items, totalCount) = await _repo.GetPagedAsync(
            ToFilter(query), query.PageNumber, query.PageSize);

        return await ToPagedResponse(items, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<StockMovementPagedResponseDTO> SearchAsync(StockMovementSearchDTO query)
    {
        var (items, totalCount) = await _repo.SearchPagedAsync(
            ToFilter(query), query.SearchTerm!.Trim(), query.PageNumber, query.PageSize);

        return await ToPagedResponse(items, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<StockMovementStatisticsDTO> GetStatisticsAsync()
    {
        var (total, purchases, consumptions, returns, damages, adjustments) =
            await _repo.GetStatisticsAsync();

        return new StockMovementStatisticsDTO
        {
            TotalMovements = total,
            PurchaseMovements = purchases,
            ConsumptionMovements = consumptions,
            ReturnMovements = returns,
            DamageMovements = damages,
            AdjustmentMovements = adjustments
        };
    }

    public async Task<StockMovementDetailsDTO?> GetDetailsAsync(int id)
    {
        var model = await _repo.GetDetailsAsync(id);
        if (model is null)
            return null;

        return new StockMovementDetailsDTO
        {
            PartId = model.PartId,
            PartName = model.PartName,
            SKU = model.SKU,
            Id = model.Id,
            MovementType = model.MovementType,
            ReferenceType = model.ReferenceType,
            ReferenceId = model.ReferenceId,
            Quantity = model.Quantity,
            QuantityBefore = model.QuantityBefore,
            QuantityAfter = model.QuantityAfter,
            MovementDate = await _generalSettingsService.ConvertUtcToLocalTimeAsync(model.MovementDate),
            CreatedById = model.CreatedById,
            CreatedByName = JoinName(model.CreatedByFirstName, model.CreatedByLastName),
            Reason = model.Reason
        };
    }

    private static StockMovementFilter ToFilter(StockMovementQueryDTO query)
    {
        return new StockMovementFilter
        {
            PartId = query.PartId,
            MovementType = query.MovementType,
            ReferenceType = query.ReferenceType,
            ReferenceId = query.ReferenceId,
            DateFrom = query.DateFrom,
            DateTo = query.DateTo
        };
    }

    private async Task<StockMovementPagedResponseDTO> ToPagedResponse(
        List<StockMovementReadModel> models, int totalCount, int pageNumber, int pageSize)
    {
        var items = new List<StockMovementListDTO>();
        foreach (var model in models)
        {
            items.Add(new StockMovementListDTO
            {
                Id = model.Id,
                PartId = model.PartId,
                PartName = model.PartName,
                SKU = model.SKU,
                MovementType = model.MovementType,
                ReferenceType = model.ReferenceType,
                ReferenceId = model.ReferenceId,
                Quantity = model.Quantity,
                QuantityBefore = model.QuantityBefore,
                QuantityAfter = model.QuantityAfter,
                MovementDate = await _generalSettingsService.ConvertUtcToLocalTimeAsync(model.MovementDate),
                CreatedById = model.CreatedById,
                CreatedByName = JoinName(model.CreatedByFirstName, model.CreatedByLastName),
                Reason = model.Reason
            });
        }

        return new StockMovementPagedResponseDTO
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    private static string? JoinName(string? firstName, string? lastName)
    {
        var name = string.Join(" ", new[] { firstName, lastName }
            .Where(value => !string.IsNullOrWhiteSpace(value)));
        return string.IsNullOrWhiteSpace(name) ? null : name;
    }
}
