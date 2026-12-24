using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class CustomerComplaint
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }
    // indicates whether the complaint is active (soft-delete)
    public bool IsActive { get; set; } = true;

    public virtual ICollection<AppointmentComplaint> AppointmentComplaints { get; set; } = new List<AppointmentComplaint>();
}
