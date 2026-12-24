using System;
using System.Collections.Generic;
using Shared.Enums;

namespace DataAccessLayer.Entities;

public partial class StockMovement
{
    public int Id { get; set; }

    public int PartId { get; set; }

    public MovementType MovementType { get; set; }

    public int Quantity { get; set; }

    public int QuantityBefore { get; set; }

    public int QuantityAfter { get; set; }

    public ReferenceType? ReferenceType { get; set; }

    public int? ReferenceId { get; set; }

    public string? Reason { get; set; }

    public int? CreatedByUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Part Part { get; set; } = null!;

    public virtual User? CreatedByUser { get; set; }
}
