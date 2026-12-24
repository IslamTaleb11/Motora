using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Employees;

public sealed class CreateEmployeeRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "EmployeeId must be greater than zero.")]
    public int EmployeeId { get; set; }

    [Required]
    public EmployeeCompensationDTO Compensation { get; set; } = null!;
}
