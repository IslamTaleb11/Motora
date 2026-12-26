using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class VehicleInspectionConfiguration : IEntityTypeConfiguration<VehicleInspection>
    {
        public void Configure(EntityTypeBuilder<VehicleInspection> entity)
        {
            entity.HasIndex(e => e.MechanicId, "IX_VehicleInspections_MechanicId");

            entity.HasIndex(e => e.VehicleCheckInId, "UQ_VehicleInspections_VehicleCheckInId").IsUnique();

            entity.Property(e => e.GeneralDiagnosis).HasColumnType("ntext");
            entity.Property(e => e.InspectedAt).HasColumnType("datetime");
            entity.Property(e => e.Notes).HasColumnType("ntext");
            entity.Property(e => e.Status).HasColumnType("int");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Mechanic).WithMany(p => p.VehicleInspections)
                .HasForeignKey(d => d.MechanicId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspections_Employees");

            entity.HasOne(d => d.VehicleCheckIn).WithOne(p => p.VehicleInspection)
                .HasForeignKey<VehicleInspection>(d => d.VehicleCheckInId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleInspections_VehicleCheckIns");
        }
    }
}
