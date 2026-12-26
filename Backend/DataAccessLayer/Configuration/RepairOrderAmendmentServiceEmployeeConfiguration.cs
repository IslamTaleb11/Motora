using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderAmendmentServiceEmployeeConfiguration : IEntityTypeConfiguration<RepairOrderAmendmentServiceEmployee>
    {
        public void Configure(EntityTypeBuilder<RepairOrderAmendmentServiceEmployee> entity)
        {
            entity.HasIndex(e => new { e.RepairOrderAmendmentServiceId, e.EmployeeId }, "UX_RepairOrderAmendmentServiceEmployees_Service_Employee").IsUnique();
            entity.Property(e => e.CompensationRate).HasColumnType("decimal(10,2)");
            entity.Property(e => e.AllocatedStandardLaborHours).HasColumnType("decimal(10,2)").HasDefaultValue(0m);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.WorkStatus).HasColumnType("tinyint").HasDefaultValue((byte)1);
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServiceEmployees_AllocatedHours", "[AllocatedStandardLaborHours] >= 0");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServiceEmployees_CompensationRate", "[CompensationRate] > 0");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServiceEmployees_CompensationType", "[CompensationType] IN (1, 2, 3)");
            entity.HasCheckConstraint("CK_RepairOrderAmendmentServiceEmployees_WorkStatus", "[WorkStatus] IN (1, 2, 3, 4)");
            entity.HasOne(e => e.AmendmentService).WithMany(e => e.Employees)
                .HasForeignKey(e => e.RepairOrderAmendmentServiceId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServiceEmployees_AmendmentServices");
            entity.HasOne(e => e.Employee).WithMany(e => e.RepairOrderAmendmentServiceEmployees)
                .HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServiceEmployees_Employees");
        }
    }
}
