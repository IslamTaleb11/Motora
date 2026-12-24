using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Inspections;

public class UpdateVehicleInspectionRequest
{
    [Range(1, int.MaxValue)]
    public int MechanicId { get; set; }

    public string GeneralDiagnosis { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime InspectedAt { get; set; }
    public List<VehicleInspectionItemRequest> InspectionItems { get; set; } = new List<VehicleInspectionItemRequest>();
    public List<VehicleInspectionPartRequest> InspectionParts { get; set; } = new List<VehicleInspectionPartRequest>();
    public List<VehicleInspectionServiceRequest> InspectionServices { get; set; } = new List<VehicleInspectionServiceRequest>();
}
