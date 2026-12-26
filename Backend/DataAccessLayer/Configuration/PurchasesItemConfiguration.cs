using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class PurchasesItemConfiguration : IEntityTypeConfiguration<PurchasesItem>
    {
        public void Configure(EntityTypeBuilder<PurchasesItem> entity)
        {
            entity.HasIndex(e => new { e.PurchaseId, e.PartId }, "UQ_PurchasesItems_Purchase_Part").IsUnique();

            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitCost).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Part).WithMany(p => p.PurchasesItems)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchasesItems_Parts");

            entity.HasOne(d => d.Purchase).WithMany(p => p.PurchasesItems)
                .HasForeignKey(d => d.PurchaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PurchasesItems_PartsPurchases");
        }
    }
}
