using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class CustomerComplaintConfiguration : IEntityTypeConfiguration<CustomerComplaint>
    {
        public void Configure(EntityTypeBuilder<CustomerComplaint> entity)
        {
            entity.HasIndex(e => e.Name, "UQ_CustomerComplaints_Name").IsUnique();

            entity.Property(e => e.Description).HasColumnType("ntext");
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        }
    }
}
