namespace DataAccessLayer.Models;

public sealed class EmployeeListModel
{
    public int EmployeeId { get; init; }
    public int UserId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public int RoleId { get; init; }
    public string RoleName { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public byte? CompensationType { get; init; }
    public decimal? CompensationAmount { get; init; }
    public byte[]? CompensationRowVersion { get; init; }
}
