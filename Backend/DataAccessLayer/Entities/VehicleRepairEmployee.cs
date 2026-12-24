using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VehicleRepairEmployee
{
    public int Id { get; set; }

    public int RepairId { get; set; }

    public int EmployeeId { get; set; }

    public byte PaymentType { get; set; }

    public decimal Amount { get; set; }

    public decimal? CommissionPercentage { get; set; }

    public byte? CommissionType { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual VehiclesRepair Repair { get; set; } = null!;
}
