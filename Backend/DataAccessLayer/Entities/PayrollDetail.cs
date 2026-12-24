using System;
using System.Collections.Generic;
using Shared.Enums;

namespace DataAccessLayer.Entities;

public partial class PayrollDetail
{
    public int Id { get; set; }

    public int PayrollId { get; set; }

    public int EmployeeId { get; set; }

    public decimal RepairEarnings { get; set; }

    public decimal MonthlySalary { get; set; }

    public decimal Bonuses { get; set; }

    public decimal Deductions { get; set; }

    public decimal NetAmount { get; set; }

    public PayrollDetailStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Payroll Payroll { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual EmployeePayment? EmployeePayment { get; set; }
}
