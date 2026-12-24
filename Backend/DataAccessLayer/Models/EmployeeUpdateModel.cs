namespace DataAccessLayer.Models;

public sealed class EmployeeUpdateModel
{
    public int RoleId { get; init; }
    public byte CompensationType { get; init; }
    public decimal Amount { get; init; }
    public byte[] RowVersion { get; init; } = null!;
}
