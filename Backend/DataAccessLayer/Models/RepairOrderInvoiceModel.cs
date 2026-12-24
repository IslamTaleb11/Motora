using Shared.Enums;

namespace DataAccessLayer.Models;

public sealed class RepairOrderInvoiceModel
{
    public string WorkshopName { get; set; } = string.Empty;
    public string? WorkshopLogoUrl { get; set; }
    public string? WorkshopAddress { get; set; }
    public string? WorkshopPhoneNumber { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;
    public int InvoiceId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public RepairOrderInvoiceStatus Status { get; set; }
    public string? PaymentMethod { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string? PaymentReference { get; set; }

    public int RepairOrderId { get; set; }
    public string RepairOrderNumber { get; set; } = string.Empty;
    public DateTime? CompletionDate { get; set; }

    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhoneNumber { get; set; } = string.Empty;
    public string? CustomerAddress { get; set; }

    public string VehicleMake { get; set; } = string.Empty;
    public string VehicleModel { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string? Vin { get; set; }
    public int? MileageAtCheckIn { get; set; }

    public List<RepairInvoiceLineModel> OriginalServices { get; set; } = new();
    public List<RepairInvoiceLineModel> OriginalParts { get; set; } = new();
    public List<RepairInvoiceAmendmentModel> AdditionalAmendments { get; set; } = new();

    public decimal OriginalServicesTotal { get; set; }
    public decimal OriginalPartsTotal { get; set; }
    public decimal AdditionalServicesTotal { get; set; }
    public decimal AdditionalPartsTotal { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AmountPaid { get; set; }
}

public sealed class RepairInvoiceLineModel
{
    public string Description { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total { get; set; }
}

public sealed class RepairInvoiceAmendmentModel
{
    public RepairOrderAmendmentReason Reason { get; set; }
    public string? Notes { get; set; }
    public string? ReasonOrDescription { get; set; }
    public List<RepairInvoiceLineModel> Services { get; set; } = new();
    public List<RepairInvoiceLineModel> Parts { get; set; } = new();
    public decimal Subtotal { get; set; }
}
