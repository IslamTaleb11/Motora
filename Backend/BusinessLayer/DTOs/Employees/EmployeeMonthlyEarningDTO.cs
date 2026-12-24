using Shared.Enums;

namespace BusinessLayer.DTOs.Employees;

public sealed class EmployeeMonthlyEarningDTO
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public CompensationType CompensationType { get; set; }
    public decimal MonthlySalary { get; set; }
    public decimal MonthTotalEarnings { get; set; }
}
