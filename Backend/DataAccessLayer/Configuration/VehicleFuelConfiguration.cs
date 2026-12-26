using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class VehicleFuelConfiguration : IEntityTypeConfiguration<VehicleFuel>
    {
        public void Configure(EntityTypeBuilder<VehicleFuel> entity)
        {
            // composite primary key for the join table
            entity.HasKey(e => new { e.VehicleId, e.FuelTypeId });

            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleFuels)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VehicleFuels_Vehicles");

            entity.HasOne(d => d.FuelType).WithMany(p => p.VehicleFuels)
                .HasForeignKey(d => d.FuelTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleFuels_FuelTypes");

            entity.Property(e => e.IsPrimary);

            // VehicleFuel pivot mapping
            entity.ToTable("VehicleFuels");
            entity.HasKey(e => new { e.VehicleId, e.FuelTypeId });
            entity.Property(e => e.IsPrimary).HasColumnName("IsPrimary");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.VehicleFuels)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VehicleFuels_Vehicles");

            entity.HasOne(d => d.FuelType).WithMany(p => p.VehicleFuels)
                .HasForeignKey(d => d.FuelTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleFuels_FuelTypes");
        }
    }
}
