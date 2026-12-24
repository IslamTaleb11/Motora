using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Employees;

public class EmployeeCountQueryDTO
{
    [StringLength(255, ErrorMessage = "SearchTerm must be at most 255 characters.")]
    public string? SearchTerm { get; set; }

    // Optional role id to filter employees by role
    public int? RoleId { get; set; }
}
