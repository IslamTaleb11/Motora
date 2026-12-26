using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class StockReservationConfiguration : IEntityTypeConfiguration<StockReservation>
    {
        public void Configure(EntityTypeBuilder<StockReservation> entity)
        {
            entity.ToTable("StockReservations");
            entity.HasKey(e => e.Id)
                .HasName("PK_StockReservations");

            entity.Property(e => e.Status).HasColumnType("tinyint");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)");

            entity.HasCheckConstraint(
                "CK_StockReservations_Reference",
                "([RepairOrderPartId] IS NOT NULL AND [RepairOrderAmendmentPartId] IS NULL) OR ([RepairOrderPartId] IS NULL AND [RepairOrderAmendmentPartId] IS NOT NULL)");
            entity.HasCheckConstraint(
                "CK_StockReservations_Quantity",
                "[Quantity] > 0");
            entity.HasCheckConstraint(
                "CK_StockReservations_Status",
                "[Status] IN (1, 2, 3, 4)");

            entity.HasOne(d => d.Part).WithMany(p => p.StockReservations)
                .HasForeignKey(d => d.PartId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_StockReservations_Parts");

            entity.HasOne(d => d.RepairOrderPart).WithMany(p => p.StockReservations)
                .HasForeignKey(d => d.RepairOrderPartId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_StockReservations_RepairOrderParts");

            entity.HasOne(d => d.RepairOrderAmendmentPart).WithMany(p => p.StockReservations)
                .HasForeignKey(d => d.RepairOrderAmendmentPartId)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_StockReservations_RepairOrderAmendmentParts");
        }
    }
}
