using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderAmendmentPartConfiguration : IEntityTypeConfiguration<RepairOrderAmendmentPart>
    {
        public void Configure(EntityTypeBuilder<RepairOrderAmendmentPart> entity)
        {
            entity.HasIndex(e => e.AmendmentId, "IX_RepairOrderAmendmentParts_AmendmentId");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentParts_Quantity", "[Quantity] > 0");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentParts_UnitPrice", "[UnitPrice] >= 0");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentParts_TotalPrice", "[TotalPrice] >= 0");
            entity.HasOne(e => e.Amendment).WithMany(e => e.Parts)
                .HasForeignKey(e => e.AmendmentId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentParts_Amendments");
            entity.HasOne(e => e.Part).WithMany(e => e.RepairOrderAmendmentParts)
                .HasForeignKey(e => e.PartId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentParts_Parts");
        }
    }
}
