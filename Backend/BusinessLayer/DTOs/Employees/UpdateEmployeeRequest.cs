using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Employees;

public sealed class UpdateEmployeeRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "RoleId must be greater than zero.")]
    public int RoleId { get; set; }

    [Required]
    public EmployeeCompensationDTO Compensation { get; set; } = null!;

    [Required]
    public byte[] RowVersion { get; set; } = null!;
}
