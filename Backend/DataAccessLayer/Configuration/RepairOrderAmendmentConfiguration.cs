using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderAmendmentConfiguration : IEntityTypeConfiguration<RepairOrderAmendment>
    {
        public void Configure(EntityTypeBuilder<RepairOrderAmendment> entity)
        {
            entity.HasIndex(e => e.RepairOrderId, "IX_RepairOrderAmendments_RepairOrderId");
            entity.Property(e => e.Reason).HasColumnType("tinyint");
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status)
                .HasConversion<byte>()
                .HasColumnType("tinyint");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)");
            entity.HasCheckConstraint("CK_RepairOrderAmendments_Status", "[Status] IN (1, 2, 3)");
            entity.HasCheckConstraint("CK_RepairOrderAmendments_TotalAmount", "[TotalAmount] >= 0");

            entity.HasOne(e => e.RepairOrder).WithMany(e => e.RepairOrderAmendments)
                .HasForeignKey(e => e.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendments_RepairOrders");
        }
    }
}
