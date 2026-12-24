using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VehicleFuel
{
    public int VehicleId { get; set; }
    public int FuelTypeId { get; set; }
    public bool IsPrimary { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
    public virtual FuelType FuelType { get; set; } = null!;
}
