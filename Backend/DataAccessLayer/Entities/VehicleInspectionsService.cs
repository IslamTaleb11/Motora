using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VehicleInspectionsService
{
    public int Id { get; set; }

    public int VehicleInspectionId { get; set; }

    public int ServiceId { get; set; }

    public virtual Service Service { get; set; } = null!;

    public virtual VehicleInspection VehicleInspection { get; set; } = null!;
}
