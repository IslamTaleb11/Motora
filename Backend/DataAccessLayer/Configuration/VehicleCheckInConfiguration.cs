using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class VehicleCheckInConfiguration : IEntityTypeConfiguration<VehicleCheckIn>
    {
        public void Configure(EntityTypeBuilder<VehicleCheckIn> entity)
        {
            entity.HasIndex(e => e.CustomerId, "IX_VehicleCheckIns_CustomerId");

            entity.HasIndex(e => e.VehicleId, "IX_VehicleCheckIns_VehicleId");

            // Unique only among real appointments: many walk-in check-ins share a NULL AppointmentId.
            entity.HasIndex(e => e.AppointmentId, "UQ_VehicleCheckIns_AppointmentId")
                .IsUnique()
                .HasFilter("[AppointmentId] IS NOT NULL");

            entity.Property(e => e.CheckedInAt).HasColumnType("datetime");
            entity.Property(e => e.CompletedAt).HasColumnType("datetime");
            entity.Property(e => e.FuelLevel).HasColumnType("tinyint");
            entity.Property(e => e.Notes).HasColumnType("ntext");
            entity.Property(e => e.Status).HasDefaultValue(0);

            entity.HasOne(d => d.Appointment).WithOne(p => p.VehicleCheckIn)
                .HasForeignKey<VehicleCheckIn>(d => d.AppointmentId)
                .HasConstraintName("FK_VehicleCheckIns_Appointments");

            entity.Property(e => e.CreatedById).HasColumnName("CreatedById");
            entity.Property(e => e.Status).HasColumnName("Status");

            entity.HasOne(d => d.CreatedBy).WithMany()
                .HasForeignKey(d => d.CreatedById)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleCheckIns_Employees");

            entity.HasOne(d => d.Customer).WithMany(p => p.VehicleCheckIns)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleCheckIns_Customers");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleCheckIns)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleCheckIns_Vehicles");
        }
    }
}
