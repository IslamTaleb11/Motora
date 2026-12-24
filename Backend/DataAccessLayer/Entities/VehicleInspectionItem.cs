using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VehicleInspectionItem
{
    public int Id { get; set; }

    public int VehicleInspectionId { get; set; }

    public int InspectionItemId { get; set; }

    public byte Status { get; set; }

    public string? Notes { get; set; }

    public virtual InspectionItem InspectionItem { get; set; } = null!;

    public virtual VehicleInspection VehicleInspection { get; set; } = null!;
}
