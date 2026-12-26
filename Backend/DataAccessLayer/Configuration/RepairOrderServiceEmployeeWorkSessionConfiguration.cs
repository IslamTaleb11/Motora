using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrderServiceEmployeeWorkSessionConfiguration : IEntityTypeConfiguration<RepairOrderServiceEmployeeWorkSession>
    {
        public void Configure(EntityTypeBuilder<RepairOrderServiceEmployeeWorkSession> entity)
        {
            entity.ToTable("RepairOrderServiceEmployeeWorkSessions");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.StartedAt).HasColumnType("datetime2(0)");
            entity.Property(e => e.EndedAt).HasColumnType("datetime2(0)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(0)").HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(d => d.StartedBy).WithMany()
                .HasForeignKey(d => d.StartedById)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServiceEmployeeWorkSessions_StartedBy");

            entity.HasOne(d => d.EndedBy).WithMany()
                .HasForeignKey(d => d.EndedById)
                .HasConstraintName("FK_RepairOrderServiceEmployeeWorkSessions_EndedBy");

            entity.HasOne(d => d.RepairOrderServiceEmployee).WithMany(p => p.WorkSessions)
                .HasForeignKey(d => d.RepairOrderServiceEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrderServiceEmployeeWorkSessions_Assignment");

            entity.HasCheckConstraint("CK_RepairOrderServiceEmployeeWorkSessions_Time", "[EndedAt] IS NULL OR [EndedAt] > [StartedAt]");
            
        }
    }
}
