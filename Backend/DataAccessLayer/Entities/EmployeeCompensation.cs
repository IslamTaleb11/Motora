using System;

namespace DataAccessLayer.Entities;

public partial class EmployeeCompensation
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public byte CompensationType { get; set; }

    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
