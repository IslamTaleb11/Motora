using System;

namespace DataAccessLayer.Entities;

public partial class RepairOrderAmendmentServiceEmployeeAdditionalHour
{
    public int Id { get; set; }
    public int RepairOrderAmendmentServiceEmployeeId { get; set; }
    public decimal RequestedHours { get; set; }
    public decimal? ApprovedHours { get; set; }
    public byte Reason { get; set; }
    public byte Status { get; set; }
    public int CreatedById { get; set; }
    public int? ReviewedById { get; set; }
    public string? ReviewNotes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }

    public virtual RepairOrderAmendmentServiceEmployee AmendmentServiceEmployee { get; set; } = null!;
    public virtual Employee CreatedBy { get; set; } = null!;
    public virtual Employee? ReviewedBy { get; set; }
}
