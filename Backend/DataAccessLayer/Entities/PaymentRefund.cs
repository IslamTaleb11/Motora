using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class PaymentRefund
{
    public int Id { get; set; }

    public int RepairOrdersPaymentId { get; set; }

    public decimal Amount { get; set; }

    public DateTime RefundDate { get; set; }

    public string? Reason { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual RepairOrdersPayment RepairOrdersPayment { get; set; } = null!;
}
