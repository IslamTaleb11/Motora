using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderPartConfiguration : IEntityTypeConfiguration<RepairOrderPart>
    {
        public void Configure(EntityTypeBuilder<RepairOrderPart> entity)
        {
            entity.HasIndex(e => new { e.RepairOrderId, e.PartId }, "UQ_RepairOrderParts_Order_Part").IsUnique();

            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Part).WithMany(p => p.RepairOrderParts)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderParts_Parts");

            entity.HasOne(d => d.RepairOrder).WithMany(p => p.RepairOrderParts)
                .HasForeignKey(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderParts_RepairOrders");
        }
    }
}
