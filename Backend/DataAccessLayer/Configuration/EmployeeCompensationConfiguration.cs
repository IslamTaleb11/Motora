using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class EmployeeCompensationConfiguration : IEntityTypeConfiguration<EmployeeCompensation>
    {
        public void Configure(EntityTypeBuilder<EmployeeCompensation> entity)
        {
            entity.ToTable("EmployeeCompensations");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.CompensationType)
                .HasColumnType("tinyint");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime2(0)")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Employee).WithMany(p => p.EmployeeCompensations)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmployeeCompensations_Employees");
        }
    }
}
