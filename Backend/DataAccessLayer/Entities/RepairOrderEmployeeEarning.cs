using System;

namespace DataAccessLayer.Entities;

public partial class RepairOrderEmployeeEarning
{
    public int Id { get; set; }

    public int RepairOrderId { get; set; }

    public int EmployeeId { get; set; }

    public decimal TotalEarnings { get; set; }

    public DateTime FinalizedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual RepairOrder RepairOrder { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<RepairOrderEmployeeEarningDetail> Details { get; set; } = new List<RepairOrderEmployeeEarningDetail>();
}
