using System;
using System.Collections.Generic;
using Shared.Enums;

namespace DataAccessLayer.Entities;

public partial class PartsPurchase
{
    public int Id { get; set; }

    public string PurchaseNumber { get; set; } = null!;

    public int SupplierId { get; set; }

    public DateTime PurchaseDate { get; set; }

    public decimal TotalAmount { get; set; }

    public PurchaseStatus Status { get; set; }

    public PaymentStatus PaymentStatus { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<PurchasesItem> PurchasesItems { get; set; } = new List<PurchasesItem>();

    public virtual Supplier Supplier { get; set; } = null!;
}
