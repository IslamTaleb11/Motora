using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderServiceEmployeeAdditionalHourConfiguration : IEntityTypeConfiguration<RepairOrderServiceEmployeeAdditionalHour>
    {
        public void Configure(EntityTypeBuilder<RepairOrderServiceEmployeeAdditionalHour> entity)
        {
            entity.ToTable("RepairOrderServiceEmployeeAdditionalHours");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.RequestedHours).HasColumnType("decimal(5,2)");
            entity.Property(e => e.ApprovedHours).HasColumnType("decimal(10,2)").IsRequired(false);
            entity.Property(e => e.Status).HasDefaultValue((byte)1);
            entity.Property(e => e.Reason).HasColumnType("tinyint");
            entity.Property(e => e.ReviewNotes).HasMaxLength(500);
            entity.Property(e => e.RequestedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.ReviewedAt).HasColumnType("datetime2(0)");

            entity.HasOne(d => d.RequestedBy).WithMany()
                .HasForeignKey(d => d.RequestedById)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServiceEmployeeAdditionalHours_RequestedBy");

            entity.HasOne(d => d.ReviewedBy).WithMany()
                .HasForeignKey(d => d.ReviewedById)
                .HasConstraintName("FK_RepairOrderServiceEmployeeAdditionalHours_ReviewedBy");

            entity.HasOne(d => d.RepairOrderServiceEmployee).WithMany(p => p.AdditionalHours)
                .HasForeignKey(d => d.RepairOrderServiceEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServiceEmployeeAdditionalHours_Assignment");

            entity.HasCheckConstraint("CK_RepairOrderServiceEmployeeAdditionalHours_RequestedHours", "[RequestedHours] > 0");
            entity.HasCheckConstraint("CK_RepairOrderServiceEmployeeAdditionalHours_ApprovedHours", "[ApprovedHours] >= 0 AND [ApprovedHours] <= [RequestedHours]");
            entity.HasCheckConstraint("CK_RepairOrderServiceEmployeeAdditionalHours_Status", "[Status] IN (1, 2, 3, 4)");
        }
    }
}
