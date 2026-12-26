using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class EmployeePaymentConfiguration : IEntityTypeConfiguration<EmployeePayment>
    {
        public void Configure(EntityTypeBuilder<EmployeePayment> entity)
        {
            entity.ToTable("EmployeePayments", t => t.HasCheckConstraint("CK_EmployeePayments_Amount", "[Amount] > 0"));

            entity.HasIndex(e => e.PayrollDetailId, "UQ_EmployeePayments_PayrollDetail").IsUnique();

            entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
            entity.Property(e => e.PaymentDate).HasColumnType("datetime2");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(d => d.PayrollDetail).WithOne(p => p.EmployeePayment)
                .HasForeignKey<EmployeePayment>(d => d.PayrollDetailId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeePayments_PayrollDetails");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.EmployeePayments)
                .HasForeignKey(d => d.PaymentMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeePayments_PaymentMethods");

            entity.HasOne(d => d.CreatedBy).WithMany(p => p.CreatedEmployeePayments)
                .HasForeignKey(d => d.CreatedById)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeePayments_Employees");
        }
    }
}
