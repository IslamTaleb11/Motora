using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VehiclesRepair
{
    public int Id { get; set; }

    public int RepairOrderId { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime? EndDateTime { get; set; }

    public byte Status { get; set; }

    public virtual RepairOrder RepairOrder { get; set; } = null!;

    public virtual ICollection<VehicleRepairEmployee> VehicleRepairEmployees { get; set; } = new List<VehicleRepairEmployee>();
}
