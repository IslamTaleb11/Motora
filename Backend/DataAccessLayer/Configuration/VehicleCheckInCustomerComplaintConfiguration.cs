using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class VehicleCheckInCustomerComplaintConfiguration : IEntityTypeConfiguration<VehicleCheckInCustomerComplaint>
    {
        public void Configure(EntityTypeBuilder<VehicleCheckInCustomerComplaint> entity)
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.VehicleCheckInId, e.CustomerComplaintId }, "UQ_VehicleCheckInCustomerComplaints").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime2(7)")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(d => d.VehicleCheckIn).WithMany(p => p.VehicleCheckInCustomerComplaints)
                .HasForeignKey(d => d.VehicleCheckInId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_VehicleCheckInCustomerComplaints_VehicleCheckIns");

            entity.HasOne(d => d.CustomerComplaint).WithMany()
                .HasForeignKey(d => d.CustomerComplaintId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleCheckInCustomerComplaints_CustomerComplaints");
        }
    }
}
