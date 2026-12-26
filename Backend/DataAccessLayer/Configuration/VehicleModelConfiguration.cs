using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class VehicleModelConfiguration : IEntityTypeConfiguration<VehicleModel>
    {
        public void Configure(EntityTypeBuilder<VehicleModel> entity)
        {
            entity.HasIndex(e => new { e.CompanyId, e.ModelName }, "UQ_VehicleModels_Company_Model").IsUnique();

            entity.Property(e => e.ModelName).HasMaxLength(255);
            entity.Property(e => e.TypeId).HasColumnName("vehicleTypeId");

            entity.HasOne(d => d.Company).WithMany(p => p.VehicleModels)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleModels_VehicleCompanies");

            entity.HasOne(d => d.Type).WithMany(p => p.VehicleModels)
                .HasForeignKey(d => d.TypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleModels_VehicleTypes");
        }
    }
}
