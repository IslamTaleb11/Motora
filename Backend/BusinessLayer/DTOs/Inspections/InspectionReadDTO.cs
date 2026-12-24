using Shared.Enums;

namespace BusinessLayer.DTOs.Inspections;

/// <summary>
/// Vehicle inspection fields required by the management listing.
/// </summary>
public class InspectionReadDTO
{
    public int Id { get; set; }
    public string? Vehicle { get; set; }
    public string? LicensePlate { get; set; }
    public string? Customer { get; set; }
    public string? CustomerPhone { get; set; }
    public DateTime InspectionDate { get; set; }
    public int? Mileage { get; set; }
    public InspectionStatusEnum.enStatus Status { get; set; }
    public string? AssignedEmployee { get; set; }

    // Additional fields already present on the inspection record.
    public string? GeneralDiagnosis { get; set; }
    public string? Notes { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int VehicleCheckInId { get; set; }
    public int MechanicId { get; set; }
}
