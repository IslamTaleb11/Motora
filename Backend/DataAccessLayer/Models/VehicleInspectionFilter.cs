using Shared.Enums;

namespace DataAccessLayer.Models;

/// <summary>
/// Shared filter used by every vehicle inspection query so listing, counting and
/// searching cannot drift apart.
/// </summary>
public class VehicleInspectionFilter
{
    public InspectionStatusEnum.enStatus? Status { get; set; }
    public int? MechanicId { get; set; }
    public int? VehicleCheckInId { get; set; }
    public DateTime? Date { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
