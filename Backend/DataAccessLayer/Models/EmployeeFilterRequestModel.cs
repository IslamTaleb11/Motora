using Shared.Enums;

namespace DataAccessLayer.Models;

public sealed class EmployeeFilterRequestModel
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public string? Search { get; init; }
    public EmployeeFilterEnum.EmployeeFilter Status { get; init; }
    public int? RoleId { get; init; }
    public CompensationType? CompensationType { get; init; }
}
