using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
    {
        public void Configure(EntityTypeBuilder<StockMovement> entity)
        {
            entity.HasIndex(e => new { e.PartId, e.CreatedAt }, "IX_StockMovements_PartId_CreatedAt");

            entity.HasIndex(e => new { e.ReferenceType, e.ReferenceId }, "IX_StockMovements_Reference");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)");
            entity.Property(e => e.MovementType).HasConversion<byte>();
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.Property(e => e.ReferenceType)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            entity.HasOne(d => d.Part).WithMany(p => p.StockMovements)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_StockMovements_Parts");

            entity.HasOne(d => d.CreatedByUser).WithMany()
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_StockMovements_Users");
        }
    }
}
