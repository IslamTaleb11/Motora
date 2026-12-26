using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class GeneralSettingConfiguration : IEntityTypeConfiguration<GeneralSetting>
    {
        public void Configure(EntityTypeBuilder<GeneralSetting> entity)
        {
            entity.Property(e => e.PaymentPeriodByDays).HasDefaultValue(30);
            entity.Property(e => e.TimeZoneId)
                .HasMaxLength(100)
                .HasColumnName("TimeZoneId")
                .HasDefaultValue("Africa/Algiers");
            entity.Property(e => e.DateFormat)
                .HasMaxLength(20)
                .HasColumnName("DateFormat")
                .HasDefaultValue("dd/MM/yyyy");
            entity.Property(e => e.TimeFormat)
                .HasMaxLength(5)
                .HasColumnName("TimeFormat")
                .HasDefaultValue("24h");
            entity.Property(e => e.CurrencyCode)
                .HasMaxLength(3)
                .HasColumnName("CurrencyCode")
                .HasDefaultValue("USD");
            entity.Property(e => e.DistanceUnit)
                .HasMaxLength(2)
                .HasColumnName("DistanceUnit")
                .HasDefaultValue("km");
        }
    }
}
