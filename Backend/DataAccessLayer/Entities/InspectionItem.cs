using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class InspectionItem
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public bool IsActive { get; set; }

    public virtual ICollection<VehicleInspectionItem> VehicleInspectionItems { get; set; } = new List<VehicleInspectionItem>();
}
