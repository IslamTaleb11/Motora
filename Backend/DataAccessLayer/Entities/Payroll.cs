using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Payroll
{
    public int Id { get; set; }

    public string PayrollNumber { get; set; } = null!;

    public DateOnly PeriodStart { get; set; }

    public DateOnly PeriodEnd { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? FinalizedAt { get; set; }

    public virtual ICollection<PayrollDetail> PayrollDetails { get; set; } = new List<PayrollDetail>();
}
