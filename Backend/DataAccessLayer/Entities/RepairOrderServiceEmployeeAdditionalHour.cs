using System;
using Shared.Enums;

namespace DataAccessLayer.Entities;

public partial class RepairOrderServiceEmployeeAdditionalHour
{
    public int Id { get; set; }
    public int RepairOrderServiceEmployeeId { get; set; }
    public decimal RequestedHours { get; set; }
    public decimal? ApprovedHours { get; set; }
    public RepairOrderServiceEmployeeAdditionalHourReason Reason { get; set; }
    public byte Status { get; set; }
    public int RequestedById { get; set; }
    public int? ReviewedById { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNotes { get; set; }

    public virtual RepairOrderServiceEmployee RepairOrderServiceEmployee { get; set; } = null!;
    public virtual Employee RequestedBy { get; set; } = null!;
    public virtual Employee? ReviewedBy { get; set; }
}
