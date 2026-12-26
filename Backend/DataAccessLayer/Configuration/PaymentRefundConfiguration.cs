using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class PaymentRefundConfiguration : IEntityTypeConfiguration<PaymentRefund>
    {
        public void Configure(EntityTypeBuilder<PaymentRefund> entity)
        {
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt).HasColumnType("datetime2(7)");
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.Property(e => e.RefundDate).HasColumnType("datetime2(7)");

            entity.HasOne(d => d.RepairOrdersPayment).WithMany(p => p.PaymentRefunds)
                .HasForeignKey(d => d.RepairOrdersPaymentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PaymentRefunds_RepairOrdersPayments");
        }
    }
}
