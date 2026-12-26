using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderServiceConfiguration : IEntityTypeConfiguration<RepairOrderService>
    {
        public void Configure(EntityTypeBuilder<RepairOrderService> entity)
        {
            entity.HasIndex(e => new { e.RepairOrderId, e.ServiceId }, "UQ_RepairOrderServices_Order_Service").IsUnique();

            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.RepairOrder).WithMany(p => p.RepairOrderServices)
                .HasForeignKey(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServices_RepairOrders");

            entity.HasOne(d => d.Service).WithMany(p => p.RepairOrderServices)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServices_Services");
        }
    }
}
