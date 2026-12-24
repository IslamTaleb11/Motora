using System;

namespace DataAccessLayer.Entities;

public partial class EmployeePayment
{
    public int Id { get; set; }

    public int PayrollDetailId { get; set; }

    public decimal Amount { get; set; }

    public int PaymentMethodId { get; set; }

    public DateTime PaymentDate { get; set; }

    public string? Notes { get; set; }

    public int CreatedById { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual PayrollDetail PayrollDetail { get; set; } = null!;

    public virtual PaymentMethod PaymentMethod { get; set; } = null!;

    public virtual Employee CreatedBy { get; set; } = null!;
}
