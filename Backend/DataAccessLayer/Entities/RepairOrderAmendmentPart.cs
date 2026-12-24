using System;

namespace DataAccessLayer.Entities;

public partial class RepairOrderAmendmentPart
{
    public int Id { get; set; }
    public int AmendmentId { get; set; }
    public int PartId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }

    public virtual RepairOrderAmendment Amendment { get; set; } = null!;
    public virtual Part Part { get; set; } = null!;

    public virtual ICollection<StockReservation> StockReservations { get; set; } = new List<StockReservation>();
}
