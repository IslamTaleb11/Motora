using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class PaymentMethod
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<RepairOrdersPayment> RepairOrdersPayments { get; set; } = new List<RepairOrdersPayment>();

    public virtual ICollection<OrdersPreInvoicePayment> OrdersPreInvoicePayments { get; set; } = new List<OrdersPreInvoicePayment>();

    public virtual ICollection<EmployeePayment> EmployeePayments { get; set; } = new List<EmployeePayment>();
}
