using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class VehicleInspectionItemConfiguration : IEntityTypeConfiguration<VehicleInspectionItem>
    {
        public void Configure(EntityTypeBuilder<VehicleInspectionItem> entity)
        {
            entity.HasIndex(e => new { e.VehicleInspectionId, e.InspectionItemId }, "UQ_VehicleInspectionItems_Inspection_Item").IsUnique();

            entity.Property(e => e.Notes).HasColumnType("ntext");

            entity.HasOne(d => d.InspectionItem).WithMany(p => p.VehicleInspectionItems)
                .HasForeignKey(d => d.InspectionItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspectionItems_InspectionItems");

            entity.HasOne(d => d.VehicleInspection).WithMany(p => p.VehicleInspectionItems)
                .HasForeignKey(d => d.VehicleInspectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspectionItems_VehicleInspections");
        }
    }
}
