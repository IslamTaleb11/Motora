using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class CustomerVehicle
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int VehicleId { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;
}
