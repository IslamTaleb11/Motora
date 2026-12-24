using System;
using Shared.Enums;

namespace DataAccessLayer.Entities;

public partial class StockReservation
{
    public int Id { get; set; }

    public int PartId { get; set; }

    public int? RepairOrderPartId { get; set; }

    public int? RepairOrderAmendmentPartId { get; set; }

    public int Quantity { get; set; }

    public StockReservationStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Part Part { get; set; } = null!;

    public virtual RepairOrderPart? RepairOrderPart { get; set; }

    public virtual RepairOrderAmendmentPart? RepairOrderAmendmentPart { get; set; }
}
