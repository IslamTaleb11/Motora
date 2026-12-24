using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class RepairOrderPart
{
    public int Id { get; set; }

    public int RepairOrderId { get; set; }

    public int PartId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public virtual Part Part { get; set; } = null!;

    public virtual RepairOrder RepairOrder { get; set; } = null!;

    public virtual ICollection<StockReservation> StockReservations { get; set; } = new List<StockReservation>();
}
