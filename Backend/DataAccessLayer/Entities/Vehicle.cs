using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Entities;

public partial class Vehicle
{
    public int Id { get; set; }

    public int CompanyId { get; set; }

    public int ModelId { get; set; }

    public string PlateNumber { get; set; } = null!;

    public short Year { get; set; }

    public int Mileage { get; set; }
    // Indicates whether the vehicle is active. Defaults to true for existing records.
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public virtual VehicleCompany Company { get; set; } = null!;

    public virtual ICollection<CustomerVehicle> CustomerVehicles { get; set; } = new List<CustomerVehicle>();
    public virtual VehicleModel Model { get; set; } = null!;

    // VehicleInspections has no VehicleId column; inspections reach a vehicle
    // through VehicleCheckIn. Without NotMapped EF creates a shadow VehicleId.
    [NotMapped]
    public virtual ICollection<VehicleInspection> VehicleInspections { get; set; } = new List<VehicleInspection>();
    public virtual ICollection<VehicleFuel> VehicleFuels { get; set; } = new List<VehicleFuel>();
    public virtual ICollection<VehicleCheckIn> VehicleCheckIns { get; set; } = new List<VehicleCheckIn>();

}
