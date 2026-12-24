using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class RepairOrderEmployeeEarningDetail
{
    public int Id { get; set; }

    public int RepairOrderEmployeeEarningId { get; set; }

    public byte EarningType { get; set; }

    public string? Description { get; set; }

    public decimal Quantity { get; set; }

    public decimal Rate { get; set; }

    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual RepairOrderEmployeeEarning RepairOrderEmployeeEarning { get; set; } = null!;
}
