using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class VehiclesRepairConfiguration : IEntityTypeConfiguration<VehiclesRepair>
    {
        public void Configure(EntityTypeBuilder<VehiclesRepair> entity)
        {
            entity.ToTable("VehiclesRepair");

            entity.HasIndex(e => e.RepairOrderId, "UQ_VehiclesRepair_RepairOrderId").IsUnique();

            entity.Property(e => e.EndDateTime).HasColumnType("datetime");
            entity.Property(e => e.StartDateTime).HasColumnType("datetime");

            entity.HasOne(d => d.RepairOrder).WithOne(p => p.VehiclesRepair)
                .HasForeignKey<VehiclesRepair>(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehiclesRepair_RepairOrders");
        }
    }
}
