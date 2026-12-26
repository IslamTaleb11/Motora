using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderAmendmentServiceEmployeeAdditionalHourConfiguration : IEntityTypeConfiguration<RepairOrderAmendmentServiceEmployeeAdditionalHour>
    {
        public void Configure(EntityTypeBuilder<RepairOrderAmendmentServiceEmployeeAdditionalHour> entity)
        {
            entity.HasIndex(e => e.RepairOrderAmendmentServiceEmployeeId, "IX_AmendmentAdditionalHoursRequests_Assignment");
            entity.Property(e => e.RequestedHours).HasColumnType("decimal(10,2)");
            entity.Property(e => e.ApprovedHours).HasColumnType("decimal(5,2)");
            entity.Property(e => e.Reason).HasColumnType("tinyint");
            entity.Property(e => e.Status).HasColumnType("tinyint").HasDefaultValue((byte)0);
            entity.Property(e => e.ReviewNotes).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.ReviewedAt).HasColumnType("datetime2(7)");
            entity.HasOne(e => e.AmendmentServiceEmployee).WithMany(e => e.AdditionalHours)
                .HasForeignKey(e => e.RepairOrderAmendmentServiceEmployeeId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AmendmentAdditionalHoursRequests_AmendmentServiceEmployees");
            entity.HasOne(e => e.CreatedBy).WithMany(e => e.CreatedAmendmentAdditionalHours)
                .HasForeignKey(e => e.CreatedById).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AmendmentAdditionalHoursRequests_CreatedBy");
            entity.HasOne(e => e.ReviewedBy).WithMany(e => e.ReviewedAmendmentAdditionalHours)
                .HasForeignKey(e => e.ReviewedById).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AmendmentAdditionalHoursRequests_ReviewedBy");
        }
    }
}
