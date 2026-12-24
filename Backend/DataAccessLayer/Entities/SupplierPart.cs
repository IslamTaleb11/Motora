using System;

namespace DataAccessLayer.Entities;

public partial class SupplierPart
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public int PartId { get; set; }

    public string? SupplierPartNumber { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual Part Part { get; set; } = null!;
}
