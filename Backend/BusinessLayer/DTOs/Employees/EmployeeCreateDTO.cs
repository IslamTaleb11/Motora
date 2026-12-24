using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Employees;

public class EmployeeCreateDTO
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "User ID must be a positive integer")]
    public int UserId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Role ID must be a positive integer")]
    public int RoleId { get; set; }
}
