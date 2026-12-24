using System;

namespace DataAccessLayer.Entities;

public partial class RepairOrderServiceEmployeeWorkSession
{
    public int Id { get; set; }
    public int RepairOrderServiceEmployeeId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public int StartedById { get; set; }
    public int? EndedById { get; set; }
    public DateTime CreatedAt { get; set; }

    public virtual RepairOrderServiceEmployee RepairOrderServiceEmployee { get; set; } = null!;
    public virtual Employee StartedBy { get; set; } = null!;
    public virtual Employee? EndedBy { get; set; }
}
