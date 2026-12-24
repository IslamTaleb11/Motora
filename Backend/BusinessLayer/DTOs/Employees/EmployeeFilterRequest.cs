using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.Employees;

public sealed class EmployeeFilterRequest
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    [StringLength(255)]
    public string? Search { get; set; }

    public EmployeeFilterEnum.EmployeeFilter Status { get; set; } = EmployeeFilterEnum.EmployeeFilter.All;

    [Range(1, int.MaxValue)]
    public int? RoleId { get; set; }

    [EnumDataType(typeof(CompensationType), ErrorMessage = "CompensationType is not valid.")]
    public CompensationType? CompensationType { get; set; }
}
