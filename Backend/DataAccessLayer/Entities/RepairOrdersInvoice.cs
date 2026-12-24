using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class RepairOrdersInvoice
{
    public int Id { get; set; }

    public int RepairOrderId { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual RepairOrder RepairOrder { get; set; } = null!;

    public virtual ICollection<RepairOrdersPayment> RepairOrdersPayments { get; set; } = new List<RepairOrdersPayment>();
}
