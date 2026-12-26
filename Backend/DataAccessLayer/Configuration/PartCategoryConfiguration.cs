using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class PartCategoryConfiguration : IEntityTypeConfiguration<PartCategory>
    {
        public void Configure(EntityTypeBuilder<PartCategory> entity)
        {
            entity.HasIndex(e => e.Name, "IX_PartCategories_Name_Active").IsUnique().HasFilter("[IsActive] = 1");

            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        }
    }
}
