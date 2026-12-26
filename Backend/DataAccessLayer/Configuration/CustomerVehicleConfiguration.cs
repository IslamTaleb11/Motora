using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class CustomerVehicleConfiguration : IEntityTypeConfiguration<CustomerVehicle>
    {
        public void Configure(EntityTypeBuilder<CustomerVehicle> entity)
        {
            entity.HasIndex(e => new { e.CustomerId, e.VehicleId }, "UQ_CustomerVehicles_Customer_Vehicle").IsUnique();

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerVehicles)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerVehicles_Customers");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.CustomerVehicles)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CustomerVehicles_Vehicles");
        }
    }
}
