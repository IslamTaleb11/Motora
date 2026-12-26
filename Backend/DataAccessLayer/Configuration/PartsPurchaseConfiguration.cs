using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class PartsPurchaseConfiguration : IEntityTypeConfiguration<PartsPurchase>
    {
        public void Configure(EntityTypeBuilder<PartsPurchase> entity)
        {
            entity.HasIndex(e => e.PurchaseNumber, "UQ_PartsPurchases_PurchaseNumber").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Notes).HasColumnType("ntext");
            entity.Property(e => e.PurchaseDate).HasColumnType("datetime");
            entity.Property(e => e.PurchaseNumber).HasMaxLength(255);
            // The deployed PartsPurchases table stores Status as tinyint and
            // PaymentStatus as int; keep each provider mapping aligned with its column.
            entity.Property(e => e.Status).HasConversion<byte>();
            entity.Property(e => e.PaymentStatus).HasConversion<int>();
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Supplier).WithMany(p => p.PartsPurchases)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PartsPurchases_Suppliers");
        }
    }
}
