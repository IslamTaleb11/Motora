using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class RepairOrderAmendmentService
{
    public int Id { get; set; }
    public int AmendmentId { get; set; }
    public int ServiceId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }

    public virtual RepairOrderAmendment Amendment { get; set; } = null!;
    public virtual Service Service { get; set; } = null!;
    public virtual ICollection<RepairOrderAmendmentServiceEmployee> Employees { get; set; } = new List<RepairOrderAmendmentServiceEmployee>();
}
