using System.ComponentModel.DataAnnotations;
using Shared.Enums;

namespace BusinessLayer.DTOs.CheckIns;

public class CheckInUpdateDTO
{
    public int? AppointmentId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "VehicleId must be greater than 0")]
    public int VehicleId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "CustomerId must be greater than 0")]
    public int CustomerId { get; set; }

    [Required]
    [Range(0, 4, ErrorMessage = "FuelLevel must be between 0 and 4")]
    public int FuelLevel { get; set; }

    public string? Notes { get; set; }

    [Required]
    public DateTime CheckInAt { get; set; }

    [Required]
    public CheckInStatusEnum.enStatus Status { get; set; }

    public List<int>? ComplaintIds { get; set; }
}