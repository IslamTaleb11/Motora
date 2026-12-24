using System;

namespace DataAccessLayer.Entities;

public partial class RepairOrderServiceEmployee
{
    public int Id { get; set; }
    public int RepairOrderServiceId { get; set; }
    public int EmployeeId { get; set; }
    public byte CompensationType { get; set; }
    public decimal CompensationRate { get; set; }
    public decimal AllocatedStandardLaborHours { get; set; }
    public DateTime CreatedAt { get; set; }
    public byte WorkStatus { get; set; }

    public virtual Employee Employee { get; set; } = null!;
    public virtual RepairOrderService RepairOrderService { get; set; } = null!;
    public virtual ICollection<RepairOrderServiceEmployeeAdditionalHour> AdditionalHours { get; set; } = new List<RepairOrderServiceEmployeeAdditionalHour>();
    public virtual ICollection<RepairOrderServiceEmployeeWorkSession> WorkSessions { get; set; } = new List<RepairOrderServiceEmployeeWorkSession>();
}
