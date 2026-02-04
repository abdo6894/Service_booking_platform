using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBookingPlatform.Domain.Entities;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Data.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Rating)
                .IsRequired();

            builder.Property(r => r.Comment)
                .HasMaxLength(2000);

            // Relationships
            builder.HasOne(r => r.Customer)
                .WithMany(u => u.ReviewsWritten)
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Service)
                .WithMany(s => s.Reviews)
                .HasForeignKey(r => r.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.Booking)
                .WithOne(b => b.Review)
                .HasForeignKey<Review>(r => r.BookingId)
                .OnDelete(DeleteBehavior.SetNull);

            // ✅ Indexes
            builder.HasIndex(r => r.ServiceId);
            builder.HasIndex(r => r.CustomerId);
            builder.HasIndex(r => r.Rating);
            builder.HasIndex(r => r.IsDeleted);
            builder.HasIndex(r => new { r.CustomerId, r.ServiceId });

            // ✅ Query Filter - Soft Delete
            builder.HasQueryFilter(r => !r.IsDeleted);
        }
    }
}