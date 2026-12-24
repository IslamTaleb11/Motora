namespace Shared.Enums;

public enum RecordInvoicePaymentResult : byte
{
    Success = 0,
    InvoiceNotFound = 1,
    InvoiceCanceled = 2,
    InvoiceAlreadyPaid = 3,
    PaymentMethodNotFound = 4,
    Failed = 5
}
