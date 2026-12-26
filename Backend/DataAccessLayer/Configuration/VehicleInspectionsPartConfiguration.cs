using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class VehicleInspectionsPartConfiguration : IEntityTypeConfiguration<VehicleInspectionsPart>
    {
        public void Configure(EntityTypeBuilder<VehicleInspectionsPart> entity)
        {
            entity.HasIndex(e => new { e.VehicleInspectionId, e.PartId }, "UQ_VehicleInspectionsParts_Inspection_Part").IsUnique();

            entity.HasOne(d => d.Part).WithMany(p => p.VehicleInspectionsParts)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspectionsParts_Parts");

            entity.HasOne(d => d.VehicleInspection).WithMany(p => p.VehicleInspectionsParts)
                .HasForeignKey(d => d.VehicleInspectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspectionsParts_VehicleInspections");
        }
    }
}
