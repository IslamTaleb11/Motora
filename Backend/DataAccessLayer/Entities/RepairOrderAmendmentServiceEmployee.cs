using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class RepairOrderAmendmentServiceEmployee
{
    public int Id { get; set; }
    public int RepairOrderAmendmentServiceId { get; set; }
    public int EmployeeId { get; set; }
    public byte CompensationType { get; set; }
    public decimal CompensationRate { get; set; }
    public decimal AllocatedStandardLaborHours { get; set; }
    public byte WorkStatus { get; set; }
    public DateTime CreatedAt { get; set; }

    public virtual RepairOrderAmendmentService AmendmentService { get; set; } = null!;
    public virtual Employee Employee { get; set; } = null!;
    public virtual ICollection<RepairOrderAmendmentServiceEmployeeAdditionalHour> AdditionalHours { get; set; } = new List<RepairOrderAmendmentServiceEmployeeAdditionalHour>();
    public virtual ICollection<RepairOrderAmendmentServiceEmployeeWorkSession> WorkSessions { get; set; } = new List<RepairOrderAmendmentServiceEmployeeWorkSession>();
}
