using System;

namespace DataAccessLayer.Entities;

public partial class VehicleCheckInCustomerComplaint
{
    public int Id { get; set; }
    public int VehicleCheckInId { get; set; }

    public int CustomerComplaintId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual VehicleCheckIn VehicleCheckIn { get; set; } = null!;

    public virtual CustomerComplaint CustomerComplaint { get; set; } = null!;
}