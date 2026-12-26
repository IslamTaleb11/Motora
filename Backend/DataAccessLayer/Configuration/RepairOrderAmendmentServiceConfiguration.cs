using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderAmendmentServiceConfiguration : IEntityTypeConfiguration<RepairOrderAmendmentService>
    {
        public void Configure(EntityTypeBuilder<RepairOrderAmendmentService> entity)
        {
            entity.HasIndex(e => e.AmendmentId, "IX_RepairOrderAmendmentServices_AmendmentId");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,2)");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServices_Quantity", "[Quantity] > 0");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServices_UnitPrice", "[UnitPrice] >= 0");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServices_TotalPrice", "[TotalPrice] >= 0");
            entity.HasOne(e => e.Amendment).WithMany(e => e.Services)
                .HasForeignKey(e => e.AmendmentId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServices_Amendments");
            entity.HasOne(e => e.Service).WithMany(e => e.RepairOrderAmendmentServices)
                .HasForeignKey(e => e.ServiceId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServices_Services");
        }
    }
}
