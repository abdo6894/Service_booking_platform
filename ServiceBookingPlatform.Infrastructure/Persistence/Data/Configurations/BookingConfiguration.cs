using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBookingPlatform.Domain.Entities;
using ServiceBookingPlatform.Domain.Enums;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Data.Configurations
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.ToTable("Bookings");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Status)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(BookingStatus.Pending);

            builder.Property(b => b.Notes)
                .HasMaxLength(1000);

            builder.Property(b => b.Location)
                .HasMaxLength(500);

            builder.Property(b => b.TotalPrice)
                .HasColumnType("decimal(18,2)");

            builder.Property(b => b.BookingDate)
                .IsRequired();

            builder.Property(b => b.StartTime)
                .IsRequired();

            builder.Property(b => b.EndTime)
                .IsRequired();
          builder.HasOne(b => b.Customer)
                .WithMany(u => u.BookingsAsCustomer)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Service)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Payment)
                .WithOne(p => p.Booking)
                .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(b => b.Review)
                .WithOne(r => r.Booking)
                .HasForeignKey<Review>(r => r.BookingId)
                .OnDelete(DeleteBehavior.SetNull);

 
            builder.HasIndex(b => b.CustomerId);
            builder.HasIndex(b => b.ServiceId);
            builder.HasIndex(b => b.Status);
            builder.HasIndex(b => b.BookingDate);
            builder.HasIndex(b => b.IsDeleted);
            builder.HasIndex(b => new { b.CustomerId, b.Status });
            builder.HasIndex(b => new { b.ServiceId, b.BookingDate });

            builder.HasQueryFilter(b => !b.IsDeleted);
        }
    }
}