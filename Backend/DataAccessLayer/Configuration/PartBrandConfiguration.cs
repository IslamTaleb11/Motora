using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class PartBrandConfiguration : IEntityTypeConfiguration<PartBrand>
    {
        public void Configure(EntityTypeBuilder<PartBrand> entity)
        {
            entity.HasIndex(e => e.Name, "IX_PartBrands_Name_Active").IsUnique().HasFilter("[IsActive] = 1");

            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        }
    }
}
