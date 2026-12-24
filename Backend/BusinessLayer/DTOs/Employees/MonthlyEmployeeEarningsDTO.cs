namespace BusinessLayer.DTOs.Employees;

public sealed class MonthlyEmployeeEarningsDTO
{
    public decimal TotalMonthEarning { get; set; }
    public List<EmployeeMonthlyEarningDTO> Employees { get; set; } = new();
}
