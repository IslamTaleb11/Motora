namespace DataAccessLayer.Models;

public sealed class EmployeeMonthlyEarningModel
{
    public int EmployeeId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public byte CompensationType { get; set; }
    public decimal MonthlySalary { get; set; }
    public decimal MonthTotalEarnings { get; set; }
}
