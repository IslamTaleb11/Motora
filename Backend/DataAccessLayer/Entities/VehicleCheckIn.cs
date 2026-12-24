using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VehicleCheckIn
{
    public int Id { get; set; }

    public int? AppointmentId { get; set; }

    public int VehicleId { get; set; }

    public int CustomerId { get; set; }

    public byte FuelLevel { get; set; }

    public string? Notes { get; set; }

    public DateTime CheckedInAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int CreatedById { get; set; }

    public int Status { get; set; }

    public virtual Appointment? Appointment { get; set; }

    public virtual Employee? CreatedBy { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;

    public virtual ICollection<VehicleDamageImage> VehicleDamageImages { get; set; } = new List<VehicleDamageImage>();

    public virtual VehicleInspection? VehicleInspection { get; set; }

    public virtual ICollection<VehicleCheckInCustomerComplaint> VehicleCheckInCustomerComplaints { get; set; } = new List<VehicleCheckInCustomerComplaint>();
}