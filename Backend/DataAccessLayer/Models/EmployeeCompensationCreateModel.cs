namespace DataAccessLayer.Models;

public sealed class EmployeeCompensationCreateModel
{
    public int EmployeeId { get; init; }
    public byte CompensationType { get; init; }
    public decimal Amount { get; init; }
}
