using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class SupplierPartConfiguration : IEntityTypeConfiguration<SupplierPart>
    {
        public void Configure(EntityTypeBuilder<SupplierPart> entity)
        {
            entity.HasIndex(e => new { e.SupplierId, e.PartId }, "UQ_SupplierParts_Supplier_Part").IsUnique();

            entity.Property(e => e.SupplierPartNumber).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierParts)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierParts_Suppliers");

            entity.HasOne(d => d.Part).WithMany(p => p.SupplierParts)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SupplierParts_Parts");
        }
    }
}
