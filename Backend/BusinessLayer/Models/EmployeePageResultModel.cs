using BusinessLayer.DTOs.Employees;

namespace BusinessLayer.Models;

public sealed class EmployeePageResultModel
{
    public IReadOnlyCollection<EmployeeListResponse> Items { get; init; } = Array.Empty<EmployeeListResponse>();
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int ActiveCount { get; init; }
    public int InactiveCount { get; init; }
}
