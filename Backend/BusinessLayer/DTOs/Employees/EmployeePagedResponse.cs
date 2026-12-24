namespace BusinessLayer.DTOs.Employees;

public sealed class EmployeePagedResponse
{
    public IReadOnlyCollection<EmployeeListResponse> Items { get; init; } = Array.Empty<EmployeeListResponse>();
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int ActiveCount { get; init; }
    public int InactiveCount { get; init; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
