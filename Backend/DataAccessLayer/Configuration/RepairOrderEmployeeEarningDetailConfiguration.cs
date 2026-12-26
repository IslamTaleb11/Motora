using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderEmployeeEarningDetailConfiguration : IEntityTypeConfiguration<RepairOrderEmployeeEarningDetail>
    {
        public void Configure(EntityTypeBuilder<RepairOrderEmployeeEarningDetail> entity)
        {
            entity.ToTable("RepairOrderEmployeeEarningDetails");

            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.RepairOrderEmployeeEarningId,
                "IX_RepairOrderEmployeeEarningDetails_EarningId");

            entity.Property(e => e.EarningType).HasColumnType("tinyint");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Quantity).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Rate).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasCheckConstraint(
                "CK_RepairOrderEmployeeEarningDetails_Quantity",
                "[Quantity] > 0");
            entity.HasCheckConstraint(
                "CK_RepairOrderEmployeeEarningDetails_Rate",
                "[Rate] >= 0");
            entity.HasCheckConstraint(
                "CK_RepairOrderEmployeeEarningDetails_Amount",
                "[Amount] >= 0");

            entity.HasOne(d => d.RepairOrderEmployeeEarning)
                .WithMany(p => p.Details)
                .HasForeignKey(d => d.RepairOrderEmployeeEarningId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderEmployeeEarningDetails_Earnings");
        }
    }
}
