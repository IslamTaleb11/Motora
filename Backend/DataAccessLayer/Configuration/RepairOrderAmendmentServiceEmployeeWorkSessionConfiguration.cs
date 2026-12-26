using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderAmendmentServiceEmployeeWorkSessionConfiguration : IEntityTypeConfiguration<RepairOrderAmendmentServiceEmployeeWorkSession>
    {
        public void Configure(EntityTypeBuilder<RepairOrderAmendmentServiceEmployeeWorkSession> entity)
        {
            entity.HasIndex(e => e.RepairOrderAmendmentServiceEmployeeId, "UX_RepairOrderAmendmentServiceEmployeeWorkSessions_Active")
                .IsUnique()
                .HasFilter("[EndedAt] IS NULL");
            entity.Property(e => e.StartedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.EndedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)").HasDefaultValueSql("GETUTCDATE()");
            entity.HasOne(e => e.AmendmentServiceEmployee).WithMany(e => e.WorkSessions)
                .HasForeignKey(e => e.RepairOrderAmendmentServiceEmployeeId).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServiceEmployeeWorkSessions_Employees");
            entity.HasOne(e => e.StartedBy).WithMany(e => e.StartedAmendmentWorkSessions)
                .HasForeignKey(e => e.StartedById).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServiceEmployeeWorkSessions_StartedBy");
            entity.HasOne(e => e.EndedBy).WithMany(e => e.EndedAmendmentWorkSessions)
                .HasForeignKey(e => e.EndedById).OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderAmendmentServiceEmployeeWorkSessions_EndedBy");
        }
    }
}
