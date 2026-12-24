using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VehicleModel
{
    public int Id { get; set; }

    public string ModelName { get; set; } = null!;

    public int CompanyId { get; set; }
    public int TypeId { get; set; }

    public virtual VehicleCompany Company { get; set; } = null!;
    public virtual VehicleType Type { get; set; }

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
