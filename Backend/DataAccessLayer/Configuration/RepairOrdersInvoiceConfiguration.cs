using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrdersInvoiceConfiguration : IEntityTypeConfiguration<RepairOrdersInvoice>
    {
        public void Configure(EntityTypeBuilder<RepairOrdersInvoice> entity)
        {
            entity.HasIndex(e => e.InvoiceNumber, "UQ_RepairOrdersInvoices_InvoiceNumber").IsUnique();

            entity.HasIndex(e => e.RepairOrderId, "UX_RepairOrdersInvoices_ActiveRepairOrder").IsUnique().HasFilter("[Status] <> 3");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.InvoiceNumber).HasMaxLength(255);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.RepairOrder).WithOne(p => p.RepairOrdersInvoice)
                .HasForeignKey<RepairOrdersInvoice>(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrdersInvoices_RepairOrders");
        }
    }
}
