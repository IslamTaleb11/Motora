using Shared.Enums;

namespace BusinessLayer.DTOs.CheckIns;

public class CheckInReadDTO
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int VehicleId { get; set; }
    public int? AppointmentId { get; set; }
    public string? Notes { get; set; }
    public List<int> ComplaintIds { get; set; } = new List<int>();
    public List<DamageImageDTO> DamageImages { get; set; } = new List<DamageImageDTO>();
    public string? VehicleName { get; set; }
    public string? LicensePlate { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public int? Mileage { get; set; }
    public int FuelLevel { get; set; }
    public string? IntakeType { get; set; }
    public DateTime Received { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Advisor { get; set; }
    public CheckInStatusEnum.enStatus Status { get; set; }
}