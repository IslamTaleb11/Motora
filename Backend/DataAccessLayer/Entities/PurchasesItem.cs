using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class PurchasesItem
{
    public int Id { get; set; }

    public int PartId { get; set; }

    public int PurchaseId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitCost { get; set; }

    public decimal TotalPrice { get; set; }

    public virtual Part Part { get; set; } = null!;

    public virtual PartsPurchase Purchase { get; set; } = null!;
}
