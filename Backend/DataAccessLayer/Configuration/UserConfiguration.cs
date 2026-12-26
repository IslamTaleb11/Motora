using System;
using System.Collections.Generic;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;

namespace DataAccessLayer.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> entity)
        {
            // User-to-inspection is not a database relationship. Inspections point
            // to Employee (and Employee points to User), so mapping this inverse
            // navigation would make EF generate a nonexistent VehicleInspections.UserId
            // column in queries against VehicleInspections.
            entity.Ignore(e => e.VehicleInspections);

            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.HasIndex(e => e.PersonId, "UQ_Users_PersonId").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.EmailVerifiedAt)
                .HasColumnName("EmailVerifiedAt")
                .HasColumnType("datetime2");
            entity.Property(e => e.EmailVerificationTokenHash)
                .HasMaxLength(255)
                .HasColumnName("EmailVerificationTokenHash");
            entity.Property(e => e.EmailVerificationTokenExpiresAt)
                .HasColumnType("datetime2");

            entity.Property(e => e.PasswordResetTokenHash)
                .HasMaxLength(255)
                .HasColumnName("PasswordResetTokenHash");
            entity.Property(e => e.PasswordResetTokenExpiresAt)
                .HasColumnType("datetime2");

            entity.HasOne(d => d.Person).WithOne(p => p.User)
                .HasForeignKey<User>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_People");

        }
    }
}
