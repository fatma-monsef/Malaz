using Malaz.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Malaz.DAL.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.FullName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(u => u.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(u => u.NationalId)
                   .IsRequired()
                   .HasMaxLength(14);

            builder.Property(u => u.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(u => u.PasswordHash)
                   .IsRequired();

            builder.Property(u => u.Role)
                   .IsRequired();

            builder.Property(u => u.IsActive)
                   .IsRequired();

            builder.HasIndex(u => u.NationalId)
                   .IsUnique();

            builder.HasIndex(u => u.PhoneNumber)
                   .IsUnique();

            builder.HasIndex(u => u.Email)
                   .IsUnique();

            builder.HasOne(u => u.Hospital)
                   .WithMany(h => h.Receptionists)
                   .HasForeignKey(u => u.HospitalId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}