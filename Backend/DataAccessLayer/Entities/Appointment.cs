using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Appointment
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int VehicleId { get; set; }

    public DateTime DateTime { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
    // Indicates whether the appointment record is active. Defaults to true for new records.
    public bool IsActive { get; set; } = true;

    // Business status of the appointment (stored as a byte). Project uses numeric status values mapped elsewhere.
    public byte Status { get; set; }

    public virtual ICollection<AppointmentComplaint> AppointmentComplaints { get; set; } = new List<AppointmentComplaint>();

    public virtual VehicleCheckIn? VehicleCheckIn { get; set; }
}
