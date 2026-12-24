using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Service
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public decimal StandardLaborHours { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<RepairOrderService> RepairOrderServices { get; set; } = new List<RepairOrderService>();

    public virtual ICollection<RepairOrderAmendmentService> RepairOrderAmendmentServices { get; set; } = new List<RepairOrderAmendmentService>();

    public virtual ICollection<VehicleInspectionsService> VehicleInspectionsServices { get; set; } = new List<VehicleInspectionsService>();
}
