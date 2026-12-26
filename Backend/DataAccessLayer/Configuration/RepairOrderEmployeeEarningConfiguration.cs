using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderEmployeeEarningConfiguration : IEntityTypeConfiguration<RepairOrderEmployeeEarning>
    {
        public void Configure(EntityTypeBuilder<RepairOrderEmployeeEarning> entity)
        {
            entity.ToTable("RepairOrderEmployeeEarnings");

            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.RepairOrderId, e.EmployeeId },
                "UX_RepairOrderEmployeeEarnings_RepairOrder_Employee").IsUnique();

            entity.Property(e => e.TotalEarnings).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.FinalizedAt).HasColumnType("datetime2");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasCheckConstraint(
                "CK_RepairOrderEmployeeEarnings_TotalEarnings",
                "[TotalEarnings] >= 0");

            entity.HasOne(d => d.RepairOrder).WithMany(p => p.RepairOrderEmployeeEarnings)
                .HasForeignKey(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderEmployeeEarnings_RepairOrders");

            entity.HasOne(d => d.Employee).WithMany(p => p.RepairOrderEmployeeEarnings)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderEmployeeEarnings_Employees");
        }
    }
}
