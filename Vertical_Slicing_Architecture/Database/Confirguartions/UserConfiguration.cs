using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Database.Confirguartions
{
    public class UserConfiguration
        : IEntityTypeConfiguration<User>
    {
        public void Configure(
            EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(x => x.Id);


            // Full Name

            builder.Property(x => x.FullName)
                .IsRequired()
                .HasMaxLength(100);


            // Email

            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(254);

            builder.Property(x => x.NormalizedEmail)
                .IsRequired()
                .HasMaxLength(256);


            // Filtered Unique Index

            builder.HasIndex(x => x.NormalizedEmail)
                .IsUnique()
                .HasFilter("[Deleted] = 0");


            // Password

            builder.Property(x => x.PasswordHash)
                .IsRequired();


            // Personal Information

            builder.Property(x => x.PhoneNumber)
                .HasMaxLength(50);

            builder.Property(x => x.DateOfBirth)
                .IsRequired(false);


            // User Type

            builder.Property(x => x.UserType)
                .HasConversion<byte>()
                .IsRequired();


            // Account Status

            builder.Property(x => x.IsEmailVerified)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();


            // Base Entity Properties

            builder.Property(x => x.Deleted)
                .HasDefaultValue(false);

            builder.Property(x => x.CreatedDate)
                .IsRequired();

            builder.Property(x => x.UpdatedDate)
                .IsRequired(false);

            builder.Property(x => x.DeletedDate)
                .IsRequired(false);
        }
    }
}