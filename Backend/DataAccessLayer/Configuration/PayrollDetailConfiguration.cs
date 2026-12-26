using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class PayrollDetailConfiguration : IEntityTypeConfiguration<PayrollDetail>
    {
        public void Configure(EntityTypeBuilder<PayrollDetail> entity)
        {
            entity.ToTable("PayrollDetails", t => t.HasCheckConstraint(
                "CK_PayrollDetails_Amounts",
                "[RepairEarnings] >= 0 AND [MonthlySalary] >= 0 AND [Bonuses] >= 0 AND [Deductions] >= 0 AND [NetAmount] >= 0 AND [NetAmount] = [RepairEarnings] + [MonthlySalary] + [Bonuses] - [Deductions]"));

            entity.HasIndex(e => new { e.PayrollId, e.EmployeeId }, "UQ_PayrollDetails_Payroll_Employee").IsUnique();

            entity.Property(e => e.RepairEarnings)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0m);
            entity.Property(e => e.MonthlySalary)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0m);
            entity.Property(e => e.Bonuses)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0m);
            entity.Property(e => e.Deductions)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0m);
            entity.Property(e => e.NetAmount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status)
                .HasColumnType("tinyint")
                .HasDefaultValue(PayrollDetailStatus.Unpaid);
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(d => d.Payroll).WithMany(p => p.PayrollDetails)
                .HasForeignKey(d => d.PayrollId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayrollDetails_Payrolls");

            entity.HasOne(d => d.Employee).WithMany(p => p.PayrollDetails)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayrollDetails_Employees");
        }
    }
}
