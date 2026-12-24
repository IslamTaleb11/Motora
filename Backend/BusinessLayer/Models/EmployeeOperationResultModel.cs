using BusinessLayer.DTOs.Employees;
using Shared.Enums;

namespace BusinessLayer.Models;

public sealed class EmployeeOperationResultModel
{
    public EmployeeOperationResult Result { get; init; }
    public int? EmployeeId { get; init; }
    public EmployeeDetailsResponse? Employee { get; init; }
}
