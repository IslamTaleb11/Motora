using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderServiceEmployeeConfiguration : IEntityTypeConfiguration<RepairOrderServiceEmployee>
    {
        public void Configure(EntityTypeBuilder<RepairOrderServiceEmployee> entity)
        {
            entity.ToTable("RepairOrderServiceEmployees");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.RepairOrderServiceId, e.EmployeeId }, "UQ_RepairOrderServiceEmployees_Service_Employee").IsUnique();

            entity.Property(e => e.CompensationRate).HasColumnType("decimal(18,2)");
            entity.Property(e => e.AllocatedStandardLaborHours).HasColumnType("decimal(5,2)").HasDefaultValue(0m);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.WorkStatus).HasDefaultValue((byte)1);

            entity.HasOne(d => d.Employee).WithMany(p => p.RepairOrderServiceEmployees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServiceEmployees_Employees");

            entity.HasOne(d => d.RepairOrderService).WithMany(p => p.RepairOrderServiceEmployees)
                .HasForeignKey(d => d.RepairOrderServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServiceEmployees_RepairOrderServices");

            entity.HasCheckConstraint("CK_RepairOrderServiceEmployees_CompensationRate", "[CompensationRate] > 0");
            entity.HasCheckConstraint("CK_RepairOrderServiceEmployees_CompensationType", "[CompensationType] IN (1, 2, 3)");
            entity.HasCheckConstraint("CK_RepairOrderServiceEmployees_WorkStatus", "[WorkStatus] IN (1, 2, 3, 4)");
        }
    }
}
