using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VehicleCompany
{
    public int Id { get; set; }

    public string CompanyName { get; set; } = null!;

    public virtual ICollection<VehicleModel> VehicleModels { get; set; } = new List<VehicleModel>();

    public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
}
