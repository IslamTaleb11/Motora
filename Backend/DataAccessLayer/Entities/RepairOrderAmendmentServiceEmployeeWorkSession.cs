using System;

namespace DataAccessLayer.Entities;

public partial class RepairOrderAmendmentServiceEmployeeWorkSession
{
    public int Id { get; set; }
    public int RepairOrderAmendmentServiceEmployeeId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public int StartedById { get; set; }
    public int? EndedById { get; set; }
    public DateTime CreatedAt { get; set; }

    public virtual RepairOrderAmendmentServiceEmployee AmendmentServiceEmployee { get; set; } = null!;
    public virtual Employee StartedBy { get; set; } = null!;
    public virtual Employee? EndedBy { get; set; }
}
