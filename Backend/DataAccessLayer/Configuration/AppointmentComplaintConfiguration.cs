using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class AppointmentComplaintConfiguration : IEntityTypeConfiguration<AppointmentComplaint>
    {
        public void Configure(EntityTypeBuilder<AppointmentComplaint> entity)
        {
            entity.HasIndex(e => new { e.AppointmentId, e.ComplainId }, "UQ_AppointmentComplaints_Appointment_Complaint").IsUnique();

            entity.HasOne(d => d.Appointment).WithMany(p => p.AppointmentComplaints)
                .HasForeignKey(d => d.AppointmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppointmentComplaints_Appointments");

            entity.HasOne(d => d.Complain).WithMany(p => p.AppointmentComplaints)
                .HasForeignKey(d => d.ComplainId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AppointmentComplaints_CustomerComplaints");
        }
    }
}
