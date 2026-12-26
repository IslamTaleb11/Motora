using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class VehicleInspectionsServiceConfiguration : IEntityTypeConfiguration<VehicleInspectionsService>
    {
        public void Configure(EntityTypeBuilder<VehicleInspectionsService> entity)
        {
            entity.HasIndex(e => new { e.VehicleInspectionId, e.ServiceId }, "UQ_VehicleInspectionsServices_Inspection_Service").IsUnique();

            entity.HasOne(d => d.Service).WithMany(p => p.VehicleInspectionsServices)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspectionsServices_Services");

            entity.HasOne(d => d.VehicleInspection).WithMany(p => p.VehicleInspectionsServices)
                .HasForeignKey(d => d.VehicleInspectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspectionsServices_VehicleInspections");
        }
    }
}
