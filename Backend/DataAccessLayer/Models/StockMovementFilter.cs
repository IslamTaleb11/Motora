using Shared.Enums;

namespace DataAccessLayer.Models;

public class StockMovementFilter
{
    public int? PartId { get; set; }
    public MovementType? MovementType { get; set; }
    public ReferenceType? ReferenceType { get; set; }
    public int? ReferenceId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
}
