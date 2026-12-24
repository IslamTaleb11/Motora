using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.RepairOrderInvoices;

public sealed class CompletedRepairInvoicesQueryDTO : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    public string? Search { get; set; }
    public RepairOrderInvoiceStatus? PaymentStatus { get; set; }
    public DateTime? CompletionDateFrom { get; set; }
    public DateTime? CompletionDateTo { get; set; }
    public int? PaymentMethod { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CompletionDateFrom.HasValue && CompletionDateTo.HasValue &&
            CompletionDateFrom.Value.Date > CompletionDateTo.Value.Date)
        {
            yield return new ValidationResult(
                "CompletionDateFrom must be on or before CompletionDateTo.",
                new[] { nameof(CompletionDateFrom), nameof(CompletionDateTo) });
        }

        if (PaymentMethod.HasValue && PaymentMethod.Value <= 0)
        {
            yield return new ValidationResult(
                "PaymentMethod must be greater than zero.",
                new[] { nameof(PaymentMethod) });
        }
    }
}

public sealed class CompletedRepairInvoiceDTO
{
    public int InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public decimal TotalAmount { get; set; }
    public RepairOrderInvoiceStatus PaymentStatus { get; set; }
    public string? PaymentMethod { get; set; }

    public int VehicleRepairId { get; set; }
    public int RepairOrderId { get; set; }
    public string RepairOrderNumber { get; set; } = string.Empty;
    public DateTime CompletionDate { get; set; }

    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;

    public int VehicleId { get; set; }
    public string VehicleMake { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string VehicleRegistrationNumber { get; set; } = string.Empty;
}

public sealed class CompletedRepairInvoicesSummaryDTO
{
    public int TotalCompletedRepairs { get; set; }
    public int UnpaidInvoicesCount { get; set; }
    public int PaidInvoicesCount { get; set; }
    public decimal TotalOutstandingAmount { get; set; }
}

public sealed class CompletedRepairInvoicesResponseDTO
{
    public List<CompletedRepairInvoiceDTO> Data { get; set; } = new();
    public int TotalRecords { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

public sealed class RecordInvoicePaymentDTO
{
    [Range(1, int.MaxValue)]
    public int InvoiceId { get; set; }

    [Range(1, int.MaxValue)]
    public int PaymentMethod { get; set; }

    [MaxLength(500)]
    public string? PaymentReference { get; set; }
}
