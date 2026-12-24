using BusinessLayer.DTOs.RepairOrderInvoices;
using BusinessLayer.DTOs.RepairOrderPayments;
using DataAccessLayer.Repositories;
using Shared.Enums;

namespace BusinessLayer.Services;

public sealed class RepairOrderPaymentService
{
    private readonly RepairOrderPaymentRepository _repository;
    private readonly RepairOrderInvoiceService _invoiceService;
    private readonly GeneralSettingsService _generalSettingsService;

    public RepairOrderPaymentService(
        RepairOrderPaymentRepository repository,
        RepairOrderInvoiceService invoiceService,
        GeneralSettingsService generalSettingsService)
    {
        _repository = repository;
        _invoiceService = invoiceService;
        _generalSettingsService = generalSettingsService;
    }

    public async Task<(RecordInvoicePaymentResult Result, RepairOrderInvoiceDTO? Invoice)> RecordFullPaymentAsync(
        RecordInvoicePaymentDTO request)
    {
        var result = await _repository.RecordFullPaymentAsync(
            request.InvoiceId, request.PaymentMethod, request.PaymentReference);

        if (result != RecordInvoicePaymentResult.Success)
            return (result, null);

        return (result, await _invoiceService.GetInvoiceDetails(request.InvoiceId));
    }

    public async Task<CustomerPaymentsResponseDTO> GetByCustomerAsync(
        int customerId, CustomerPaymentsQueryDTO request)
    {
        var (items, totalCount) = await _repository.GetByCustomerAsync(
            customerId, request.Search, request.PageNumber, request.PageSize);

        var data = new List<CustomerPaymentDTO>();
        foreach (var item in items)
        {
            data.Add(new CustomerPaymentDTO
            {
                PaymentId = item.PaymentId,
                InvoiceId = item.InvoiceId,
                InvoiceNumber = item.InvoiceNumber,
                RepairOrderId = item.RepairOrderId,
                RepairOrderNumber = item.RepairOrderNumber,
                Amount = item.Amount,
                PaymentDate = await _generalSettingsService.ConvertUtcToLocalTimeAsync(item.PaymentDate),
                PaymentMethodId = item.PaymentMethodId,
                PaymentMethod = item.PaymentMethod,
                PaymentReference = item.PaymentReference,
                CustomerId = item.CustomerId,
                CustomerName = item.CustomerName
            });
        }

        return new CustomerPaymentsResponseDTO
        {
            Data = data,
            TotalRecords = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize)
        };
    }
}
