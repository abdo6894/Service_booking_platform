using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBookingPlatform.Domain.Entities;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Data.Configurations
{
    public class AddressConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.ToTable("Addresses");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Street)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.City)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.Country)
                .IsRequired()
                .HasMaxLength(100)
                .HasDefaultValue("Egypt");

            builder.Property(a => a.ZipCode)
                .HasMaxLength(20);

            builder.Property(a => a.IsPrimary)
                .IsRequired()
                .HasDefaultValue(false);

            // Relationships
            builder.HasOne(a => a.User)
                .WithMany(u => u.Addresses)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ Indexes
            builder.HasIndex(a => a.UserId);
            builder.HasIndex(a => a.IsDeleted);
            builder.HasIndex(a => new { a.UserId, a.IsPrimary });

            // ✅ Query Filter - Soft Delete
            builder.HasQueryFilter(a => !a.IsDeleted);
        }
    }
}