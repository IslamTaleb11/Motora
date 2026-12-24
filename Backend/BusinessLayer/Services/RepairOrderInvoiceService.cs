using DataAccessLayer.Repositories;
using DataAccessLayer.Models;
using Shared.Enums;
using DataAccessLayer.Entities;
using BusinessLayer.DTOs.RepairOrderInvoices;
using Shared.Enums;
namespace BusinessLayer.Services;

public sealed class RepairOrderInvoiceService
{
    private readonly RepairOrderInvoiceRepository _repository;
    private readonly GeneralSettingsService _generalSettingsService;

    public RepairOrderInvoiceService(RepairOrderInvoiceRepository repository, GeneralSettingsService generalSettingsService)
    {
        _repository = repository;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<bool> CreateRepairOrderInvoiceAsync(int repairOrderId)
    {
        if (await _repository.ExistsByRepairOrderIdAsync(repairOrderId))
        {
            return false;
        }

        var repairOrderInvoice = new RepairOrdersInvoice
        {
            RepairOrderId = repairOrderId,
            Status = (byte)RepairOrderInvoiceStatus.Unpaid,
            InvoiceNumber = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow
        };

        var createdInvoice = await _repository.CreateAsync(repairOrderInvoice);
        createdInvoice.InvoiceNumber = GenerateInvoiceNumber(createdInvoice.Id);

        return await _repository.UpdateInvoiceNumberAsync(createdInvoice);
    }

    private string GenerateInvoiceNumber(int id)
    {
        string prefix = "INV";
        string timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        return $"{prefix}-{timestamp}-{id}";
    }

    public async Task<RepairOrderInvoiceDTO?> GetInvoiceDetails(int invoiceId)
    {
        var invoice = await _repository.GetInvoiceDetails(invoiceId);
        if (invoice is null)
            return null;

        return await MapInvoiceDetails(invoice);
    }

    public async Task<RepairOrderInvoiceDTO?> GetInvoiceDetailsByRepairOrderId(int repairOrderId)
    {
        var invoice = await _repository.GetInvoiceDetailsByRepairOrderId(repairOrderId);
        if (invoice is null)
            return null;

        return await MapInvoiceDetails(invoice);
    }

    private async Task<RepairOrderInvoiceDTO> MapInvoiceDetails(RepairOrderInvoiceModel invoice)
    {
        return new RepairOrderInvoiceDTO
        {
            WorkshopName = invoice.WorkshopName,
            WorkshopLogoUrl = invoice.WorkshopLogoUrl,
            WorkshopAddress = invoice.WorkshopAddress,
            WorkshopPhoneNumber = invoice.WorkshopPhoneNumber,
            InvoiceId = invoice.InvoiceId,
            InvoiceNumber = invoice.InvoiceNumber,
            InvoiceDate = await _generalSettingsService.ConvertUtcToLocalTimeAsync(invoice.InvoiceDate),
            Status = invoice.Status,
            PaymentMethod = invoice.PaymentMethod,
            PaymentDate = invoice.PaymentDate.HasValue
                ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(invoice.PaymentDate.Value)
                : null,
            PaymentReference = invoice.PaymentReference,
            RepairOrderId = invoice.RepairOrderId,
            RepairOrderNumber = invoice.RepairOrderNumber,
            CompletionDate = invoice.CompletionDate.HasValue
                ? await _generalSettingsService.ConvertUtcToLocalTimeAsync(invoice.CompletionDate.Value)
                : null,
            CustomerName = invoice.CustomerName,
            CustomerPhoneNumber = invoice.CustomerPhoneNumber,
            CustomerAddress = invoice.CustomerAddress,
            VehicleMake = invoice.VehicleMake,
            VehicleModel = invoice.VehicleModel,
            RegistrationNumber = invoice.RegistrationNumber,
            Vin = invoice.Vin,
            MileageAtCheckIn = invoice.MileageAtCheckIn,
            OriginalServices = invoice.OriginalServices.Select(line => new RepairInvoiceLineDTO
            {
                Description = line.Description,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice,
                Total = line.Total
            }).ToList(),
            OriginalParts = invoice.OriginalParts.Select(line => new RepairInvoiceLineDTO
            {
                Description = line.Description,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice,
                Total = line.Total
            }).ToList(),
            AdditionalAmendments = invoice.AdditionalAmendments.Select(amendment => new RepairInvoiceAmendmentDTO
            {
                Reason = amendment.Reason,
                Notes = amendment.Notes,
                ReasonOrDescription = amendment.ReasonOrDescription,
                Services = amendment.Services.Select(line => new RepairInvoiceLineDTO
                {
                    Description = line.Description,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    Total = line.Total
                }).ToList(),
                Parts = amendment.Parts.Select(line => new RepairInvoiceLineDTO
                {
                    Description = line.Description,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    Total = line.Total
                }).ToList(),
                Subtotal = amendment.Subtotal
            }).ToList(),
            OriginalServicesTotal = invoice.OriginalServicesTotal,
            OriginalPartsTotal = invoice.OriginalPartsTotal,
            AdditionalServicesTotal = invoice.AdditionalServicesTotal,
            AdditionalPartsTotal = invoice.AdditionalPartsTotal,
            TotalAmount = invoice.TotalAmount,
            AmountPaid = invoice.AmountPaid
        };
    }

    public async Task<CompletedRepairInvoicesResponseDTO> GetCompletedAsync(
        CompletedRepairInvoicesQueryDTO request)
    {
        var filter = new CompletedRepairInvoiceFilter
        {
            Search = request.Search,
            PaymentStatus = request.PaymentStatus,
            CompletionDateFrom = request.CompletionDateFrom,
            CompletionDateTo = request.CompletionDateTo,
            PaymentMethodId = request.PaymentMethod
        };

        var (items, totalCount) = await _repository.GetCompletedAsync(
            filter, request.PageNumber, request.PageSize);
        var data = new List<CompletedRepairInvoiceDTO>();
        foreach (var item in items)
        {
            data.Add(new CompletedRepairInvoiceDTO
            {
                InvoiceId = item.InvoiceId,
                InvoiceNumber = item.InvoiceNumber,
                InvoiceDate = await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.InvoiceDate),
                TotalAmount = item.TotalAmount,
                PaymentStatus = item.PaymentStatus,
                PaymentMethod = item.PaymentMethod,
                VehicleRepairId = item.VehicleRepairId,
                RepairOrderId = item.RepairOrderId,
                RepairOrderNumber = item.RepairOrderNumber,
                CompletionDate = await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.CompletionDate),
                CustomerId = item.CustomerId,
                CustomerName = item.CustomerName,
                CustomerPhone = item.CustomerPhone,
                VehicleId = item.VehicleId,
                VehicleMake = item.VehicleMake,
                VehicleModel = item.VehicleModel,
                VehicleRegistrationNumber = item.VehicleRegistrationNumber
            });
        }

        return new CompletedRepairInvoicesResponseDTO
        {
            Data = data,
            TotalRecords = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = request.PageSize == 0
                ? 0
                : (int)Math.Ceiling((double)totalCount / request.PageSize)
        };
    }

    public async Task<CompletedRepairInvoicesSummaryDTO> GetCompletedStatisticsAsync()
    {
        var statistics = await _repository.GetCompletedStatisticsAsync();

        return new CompletedRepairInvoicesSummaryDTO
        {
            TotalCompletedRepairs = statistics.TotalCompletedRepairs,
            UnpaidInvoicesCount = statistics.UnpaidInvoicesCount,
            PaidInvoicesCount = statistics.PaidInvoicesCount,
            TotalOutstandingAmount = statistics.TotalOutstandingAmount
        };
    }
}

