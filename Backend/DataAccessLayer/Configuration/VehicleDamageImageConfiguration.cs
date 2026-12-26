using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class VehicleDamageImageConfiguration : IEntityTypeConfiguration<VehicleDamageImage>
    {
        public void Configure(EntityTypeBuilder<VehicleDamageImage> entity)
        {
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("ntext");
            entity.Property(e => e.ImagePath).HasMaxLength(1000);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.VehicleCheckIn).WithMany(p => p.VehicleDamageImages)
                .HasForeignKey(d => d.VehicleCheckInId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleDamageImages_VehicleCheckIns");
        }
    }
}
