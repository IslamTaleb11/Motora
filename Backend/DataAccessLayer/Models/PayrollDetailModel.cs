using Shared.Enums;

namespace DataAccessLayer.Models;

public sealed class PayrollDetailModel
{
    public int PayrollDetailId { get; set; }
    public int EmployeeId { get; set; }
    public decimal RepairEarnings { get; set; }
    public decimal MonthlySalary { get; set; }
    public string FullName { get; set; } = string.Empty;
    public CompensationType? CompensationType { get; set; }
    public decimal Bonus { get; set; }
    public decimal Deductions { get; set; }
    public decimal NetTotal { get; set; }
    public PayrollDetailStatus Status { get; set; }
}
