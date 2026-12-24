using System;
using System.Collections.Generic;

namespace BusinessLayer.DTOs.Appointments;

// Single DTO containing flattened appointment details per request
public class AppointmentReadDTO
{
    public int Id { get; set; }
    public DateTime DateTime { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; }
    public Shared.Enums.AppointmentStatusEnum.enStatus Status { get; set; }

    // Customer info
    public int CustomerId { get; set; }
    public string? CustomerFirstName { get; set; }
    public string? CustomerLastName { get; set; }
    public string? CustomerPhoneNumber { get; set; }

    // Vehicle info
    public int VehicleId { get; set; }
    public string? VehiclePlateNumber { get; set; }
    public short? VehicleYear { get; set; }
    public string? VehicleMake { get; set; }
    public string? VehicleModel { get; set; }

    // Complaint names associated with the appointment
    public List<string> ComplaintNames { get; set; } = new List<string>();
}
