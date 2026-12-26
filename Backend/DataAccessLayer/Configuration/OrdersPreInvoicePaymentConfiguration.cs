using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class OrdersPreInvoicePaymentConfiguration : IEntityTypeConfiguration<OrdersPreInvoicePayment>
    {
        public void Configure(EntityTypeBuilder<OrdersPreInvoicePayment> entity)
        {
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.PaymentDate).HasColumnType("datetime2(7)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime2(7)");

            entity.HasOne(d => d.RepairOrder).WithMany(p => p.OrdersPreInvoicePayments)
                .HasForeignKey(d => d.RepairOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrdersPreInvoicePayments_RepairOrders");

            entity.HasOne(d => d.PaymentMethod).WithMany(p => p.OrdersPreInvoicePayments)
                .HasForeignKey(d => d.PaymentMethodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrdersPreInvoicePayments_PaymentMethods");

            entity.HasOne(d => d.Invoice).WithMany()
                .HasForeignKey(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_OrdersPreInvoicePayments_RepairOrdersInvoices");
        }
    }
}
