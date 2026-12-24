using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class RepairOrderService
{
    public int Id { get; set; }

    public int ServiceId { get; set; }

    public int RepairOrderId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public virtual RepairOrder RepairOrder { get; set; } = null!;

    public virtual Service Service { get; set; } = null!;

    public virtual ICollection<RepairOrderServiceEmployee> RepairOrderServiceEmployees { get; set; } = new List<RepairOrderServiceEmployee>();
}
