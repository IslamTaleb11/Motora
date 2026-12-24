namespace BusinessLayer.DTOs.Employees;

public class EmployeeListResponse
{
    public int EmployeeId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public bool IsActive { get; set; }
    public EmployeeCompensationResponse? Compensation { get; set; }
    public byte[]? CompensationRowVersion { get; set; }
}
