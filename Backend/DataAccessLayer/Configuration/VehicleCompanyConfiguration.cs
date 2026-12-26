using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class VehicleCompanyConfiguration : IEntityTypeConfiguration<VehicleCompany>
    {
        public void Configure(EntityTypeBuilder<VehicleCompany> entity)
        {
            entity.HasIndex(e => e.CompanyName, "UQ_VehicleCompanies_CompanyName").IsUnique();

            entity.Property(e => e.CompanyName).HasMaxLength(255);
        }
    }
}
