namespace DataAccessLayer.Models;

public sealed class EmployeeCreateModel
{
    public int UserId { get; init; }
    public int RoleId { get; init; }
    public byte CompensationType { get; init; }
    public decimal Amount { get; init; }
}
