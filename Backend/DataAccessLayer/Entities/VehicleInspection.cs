using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class VehicleInspection
{
    public int Id { get; set; }

    public int VehicleCheckInId { get; set; }

    public int MechanicId { get; set; }

    public int Status { get; set; }

    public string GeneralDiagnosis { get; set; } = null!;

    public string? Notes { get; set; }

    public DateTime InspectedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Employee Mechanic { get; set; } = null!;

    public virtual RepairOrder? RepairOrder { get; set; }

    public virtual VehicleCheckIn VehicleCheckIn { get; set; } = null!;

    public virtual ICollection<VehicleInspectionItem> VehicleInspectionItems { get; set; } = new List<VehicleInspectionItem>();

    public virtual ICollection<VehicleInspectionsPart> VehicleInspectionsParts { get; set; } = new List<VehicleInspectionsPart>();

    public virtual ICollection<VehicleInspectionsService> VehicleInspectionsServices { get; set; } = new List<VehicleInspectionsService>();
}
