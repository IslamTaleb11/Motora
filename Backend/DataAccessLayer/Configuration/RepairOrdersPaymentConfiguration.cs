using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class RepairOrdersPaymentConfiguration : IEntityTypeConfiguration<RepairOrdersPayment>
    {
        public void Configure(EntityTypeBuilder<RepairOrdersPayment> entity)
        {
            entity.HasIndex(e => e.InvoiceId, "IX_RepairOrdersPayments_InvoiceId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Notes).HasColumnType("ntext");
            entity.Property(e => e.PaymentDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Invoice).WithMany(p => p.RepairOrdersPayments)
                .HasForeignKey(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RepairOrdersPayments_RepairOrdersInvoices");
        }
    }
}
