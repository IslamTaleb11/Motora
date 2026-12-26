using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderConfiguration : IEntityTypeConfiguration<RepairOrder>
    {
        public void Configure(EntityTypeBuilder<RepairOrder> entity)
        {
            entity.HasIndex(e => e.Status, "IX_RepairOrders_Status");

            entity.HasIndex(e => e.OrderNumber, "UQ_RepairOrders_OrderNumber").IsUnique();

            entity.HasIndex(e => e.VehicleInspectionId, "UQ_RepairOrders_VehicleInspectionId").IsUnique();

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.OrderNumber)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.VehicleInspection).WithOne(p => p.RepairOrder)
                .HasForeignKey<RepairOrder>(d => d.VehicleInspectionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrders_VehicleInspections");
        }
    }
}
