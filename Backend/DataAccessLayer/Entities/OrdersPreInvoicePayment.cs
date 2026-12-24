using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class OrdersPreInvoicePayment
{
    public int Id { get; set; }

    public int RepairOrderId { get; set; }

    public int? InvoiceId { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    public int PaymentMethodId { get; set; }

    public string? Notes { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual RepairOrder RepairOrder { get; set; } = null!;

    public virtual PaymentMethod PaymentMethod { get; set; } = null!;

    public virtual RepairOrdersInvoice? Invoice { get; set; }
}
