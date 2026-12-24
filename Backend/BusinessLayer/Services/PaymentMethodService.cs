using BusinessLayer.DTOs.PaymentMethods;
using DataAccessLayer.Entities;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace BusinessLayer.Services;

public class PaymentMethodService
{
    private readonly PaymentMethodRepository _repo;
    private readonly GeneralSettingsService _generalSettingsService;

    public PaymentMethodService(PaymentMethodRepository repo, GeneralSettingsService generalSettingsService)
    {
        _repo = repo;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<List<PaymentMethodReadDTO>> GetAllAsync(bool? isActive)
    {
        var items = await _repo.GetAllAsync(isActive);
        var result = new List<PaymentMethodReadDTO>(items.Count);
        foreach (var item in items)
            result.Add(await ToDTOAsync(item));

        return result;
    }

    public async Task<List<PaymentMethodActiveReadDTO>> GetActiveAsync()
    {
        var items = await _repo.GetActiveAsync();
        return items.Select(pm => new PaymentMethodActiveReadDTO
        {
            Id = pm.Id,
            Name = pm.Name
        }).ToList();
    }

    public async Task<PaymentMethodReadDTO?> GetByIdAsync(int id)
    {
        var paymentMethod = await _repo.GetByIdAsync(id);
        return paymentMethod is null ? null : await ToDTOAsync(paymentMethod);
    }

    public async Task<PaymentMethodStatisticsDTO> GetStatisticsAsync()
    {
        var (total, active, inactive) = await _repo.GetStatisticsAsync();
        return new PaymentMethodStatisticsDTO
        {
            TotalPaymentMethods = total,
            ActivePaymentMethods = active,
            InactivePaymentMethods = inactive
        };
    }

    public async Task<(PaymentMethodResponse Response, PaymentMethodReadDTO? PaymentMethod)> CreateAsync(PaymentMethodCreateDTO dto)
    {
        var name = NormalizeName(dto.Name);
        if (name is null)
            return (PaymentMethodResponse.InvalidName, null);

        if (await _repo.NameExistsAsync(name))
            return (PaymentMethodResponse.DuplicateName, null);

        var paymentMethod = new PaymentMethod
        {
            Name = name,
            Description = NormalizeDescription(dto.Description),
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            var id = await _repo.CreateAsync(paymentMethod);
            if (id <= 0)
                return (PaymentMethodResponse.Failed, null);
        }
        catch (DbUpdateException)
        {
            if (await _repo.NameExistsAsync(name))
                return (PaymentMethodResponse.DuplicateName, null);

            throw;
        }

        return (PaymentMethodResponse.Success, await ToDTOAsync(paymentMethod));
    }

    public async Task<(PaymentMethodResponse Response, PaymentMethodReadDTO? PaymentMethod)> UpdateAsync(int id, PaymentMethodUpdateDTO dto)
    {
        var name = NormalizeName(dto.Name);
        if (name is null)
            return (PaymentMethodResponse.InvalidName, null);

        var paymentMethod = await _repo.GetByIdForUpdateAsync(id);
        if (paymentMethod is null)
            return (PaymentMethodResponse.NotFound, null);

        if (await _repo.NameExistsAsync(name, id))
            return (PaymentMethodResponse.DuplicateName, null);

        paymentMethod.Name = name;
        paymentMethod.Description = NormalizeDescription(dto.Description);
        paymentMethod.IsActive = dto.IsActive;
        paymentMethod.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _repo.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            if (await _repo.NameExistsAsync(name, id))
                return (PaymentMethodResponse.DuplicateName, null);

            throw;
        }

        return (PaymentMethodResponse.Success, await ToDTOAsync(paymentMethod));
    }

    public async Task<(PaymentMethodResponse Response, PaymentMethodReadDTO? PaymentMethod)> UpdateStatusAsync(int id, bool isActive)
    {
        var paymentMethod = await _repo.GetByIdForUpdateAsync(id);
        if (paymentMethod is null)
            return (PaymentMethodResponse.NotFound, null);

        paymentMethod.IsActive = isActive;
        paymentMethod.UpdatedAt = DateTime.UtcNow;

        await _repo.SaveChangesAsync();
        return (PaymentMethodResponse.Success, await ToDTOAsync(paymentMethod));
    }

    private static string? NormalizeName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return null;

        return name.Trim();
    }

    private static string? NormalizeDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return null;

        return description.Trim();
    }

    private async Task<PaymentMethodReadDTO> ToDTOAsync(PaymentMethod paymentMethod)
    {
        return new PaymentMethodReadDTO
        {
            Id = paymentMethod.Id,
            Name = paymentMethod.Name,
            Description = paymentMethod.Description,
            IsActive = paymentMethod.IsActive,
            CreatedAt = await _generalSettingsService.ConvertUtcToLocalTimeAsync(paymentMethod.CreatedAt),
            UpdatedAt = paymentMethod.UpdatedAt.HasValue
                ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(paymentMethod.UpdatedAt.Value)
                : null
        };
    }
}
