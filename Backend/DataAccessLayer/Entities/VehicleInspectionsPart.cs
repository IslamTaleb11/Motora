using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VehicleInspectionsPart
{
    public int Id { get; set; }

    public int PartId { get; set; }

    public int VehicleInspectionId { get; set; }

    public int Quantity { get; set; }

    public virtual Part Part { get; set; } = null!;

    public virtual VehicleInspection VehicleInspection { get; set; } = null!;
}
