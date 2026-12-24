using System;
using System.Collections.Generic;

namespace DataAccessLayer.Entities;

public partial class Part
{
    public int Id { get; set; }

    public string Sku { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int CategoryId { get; set; }

    public int BrandId { get; set; }

    public decimal CostPrice { get; set; }

    public decimal SellingPrice { get; set; }

    public int QuantityInStock { get; set; }

    public int MinimumStock { get; set; }

    public string? Location { get; set; }

    public string? Barcode { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual PartBrand Brand { get; set; } = null!;

    public virtual PartCategory Category { get; set; } = null!;

    public virtual ICollection<PurchasesItem> PurchasesItems { get; set; } = new List<PurchasesItem>();

    public virtual ICollection<SupplierPart> SupplierParts { get; set; } = new List<SupplierPart>();

    public virtual ICollection<RepairOrderPart> RepairOrderParts { get; set; } = new List<RepairOrderPart>();

    public virtual ICollection<RepairOrderAmendmentPart> RepairOrderAmendmentParts { get; set; } = new List<RepairOrderAmendmentPart>();

    public virtual ICollection<VehicleInspectionsPart> VehicleInspectionsParts { get; set; } = new List<VehicleInspectionsPart>();

    public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

    public virtual ICollection<StockReservation> StockReservations { get; set; } = new List<StockReservation>();
}
