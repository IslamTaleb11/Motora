using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class PayrollConfiguration : IEntityTypeConfiguration<Payroll>
    {
        public void Configure(EntityTypeBuilder<Payroll> entity)
        {
            entity.ToTable("Payrolls", t =>
            {
                t.HasCheckConstraint("CK_Payrolls_Period", "[PeriodStart] <= [PeriodEnd]");
                t.HasCheckConstraint("CK_Payrolls_Status", "[Status] IN (1, 2)");
            });

            entity.HasIndex(e => e.PayrollNumber, "UQ_Payrolls_PayrollNumber").IsUnique();
            entity.HasIndex(e => new { e.PeriodStart, e.PeriodEnd }, "UQ_Payrolls_Period").IsUnique();

            entity.Property(e => e.PayrollNumber).HasMaxLength(50);
            entity.Property(e => e.PeriodStart).HasColumnType("date");
            entity.Property(e => e.PeriodEnd).HasColumnType("date");
            entity.Property(e => e.Status)
                .HasColumnType("tinyint")
                .HasDefaultValue((byte)PayrollStatus.Draft);
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.FinalizedAt).HasColumnType("datetime2");
        }
    }
}
