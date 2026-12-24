using System;
using System.Collections.Generic;
using Shared.Enums;

namespace DataAccessLayer.Entities;

public partial class RepairOrderAmendment
{
    public int Id { get; set; }
    public int RepairOrderId { get; set; }
    public RepairOrderAmendmentReason Reason { get; set; }
    public string? Notes { get; set; }
    public decimal TotalAmount { get; set; }
    public byte Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public virtual RepairOrder RepairOrder { get; set; } = null!;
    public virtual ICollection<RepairOrderAmendmentPart> Parts { get; set; } = new List<RepairOrderAmendmentPart>();
    public virtual ICollection<RepairOrderAmendmentService> Services { get; set; } = new List<RepairOrderAmendmentService>();
}
