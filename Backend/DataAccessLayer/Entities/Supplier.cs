using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Supplier
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? TaxNumber { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<PartsPurchase> PartsPurchases { get; set; } = new List<PartsPurchase>();

    public virtual ICollection<SupplierPart> SupplierParts { get; set; } = new List<SupplierPart>();
}
