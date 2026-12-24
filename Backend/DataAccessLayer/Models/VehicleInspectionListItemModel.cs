namespace DataAccessLayer.Models;

/// <summary>
/// Database projection for a vehicle inspection row.
/// Kept flat so the listing is materialised from a single query without N+1 loads.
/// </summary>
public class VehicleInspectionListItemModel
{
    public int Id { get; set; }
    public string? VehicleMake { get; set; }
    public string? VehicleModel { get; set; }
    public string? LicensePlate { get; set; }
    public string? CustomerFirstName { get; set; }
    public string? CustomerLastName { get; set; }
    public string? CustomerPhone { get; set; }
    public DateTime InspectionDate { get; set; }
    public int? Mileage { get; set; }
    public int Status { get; set; }
    public string? MechanicFirstName { get; set; }
    public string? MechanicLastName { get; set; }
    public string? GeneralDiagnosis { get; set; }
    public string? Notes { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int VehicleCheckInId { get; set; }
    public int MechanicId { get; set; }
}
