using Shared.Enums;

namespace BusinessLayer.DTOs.Employees;

public sealed class EmployeeCompensationResponse
{
    public CompensationType CompensationType { get; set; }
    public decimal Amount { get; set; }
}
