using System;
using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Appointments;

public class AppointmentUpdateDTO
{
    [Required(ErrorMessage = "DateTime is required and must be in the future.")]
    public DateTime DateTime { get; set; }

    // Allow updating business status
    public Shared.Enums.AppointmentStatusEnum.enStatus Status { get; set; } = Shared.Enums.AppointmentStatusEnum.enStatus.Confirmed;

    // Whether the appointment record is active
    public bool IsActive { get; set; } = true;

    // Optional: replace or set the complaint ids associated with this appointment
    public List<int>? ComplainIds { get; set; }

    // Optional: change the vehicle for this appointment
    public int? VehicleId { get; set; }
}
