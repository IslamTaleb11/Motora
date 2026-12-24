using Shared.Enums;

namespace DataAccessLayer.Models;

public sealed class CompletedRepairInvoiceFilter
{
    public string? Search { get; set; }
    public RepairOrderInvoiceStatus? PaymentStatus { get; set; }
    public DateTime? CompletionDateFrom { get; set; }
    public DateTime? CompletionDateTo { get; set; }
    public int? PaymentMethodId { get; set; }
}

public sealed class CompletedRepairInvoiceListModel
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

public sealed class CompletedRepairInvoicesSummaryModel
{
    public int TotalCompletedRepairs { get; set; }
    public int UnpaidInvoicesCount { get; set; }
    public int PaidInvoicesCount { get; set; }
    public decimal TotalOutstandingAmount { get; set; }
}
