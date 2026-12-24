namespace BusinessLayer.DTOs.Employees;

public class EmployeeResponseDTO
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public bool IsActive { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
}
