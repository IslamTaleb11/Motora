using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class FuelType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public virtual ICollection<VehicleFuel> VehicleFuels { get; set; } = new List<VehicleFuel>();
}
