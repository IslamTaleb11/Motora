using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.RepairOrderPayments;

public sealed class CustomerPaymentsQueryDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "PageNumber must be greater than zero.")]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100.")]
    public int PageSize { get; set; } = 20;

    public string? Search { get; set; }
}

public sealed class CustomerPaymentDTO
{
    public int PaymentId { get; set; }
    public int InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public int RepairOrderId { get; set; }
    public string RepairOrderNumber { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public int PaymentMethodId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? PaymentReference { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
}

public sealed class CustomerPaymentsResponseDTO
{
    public List<CustomerPaymentDTO> Data { get; set; } = new();
    public int TotalRecords { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
