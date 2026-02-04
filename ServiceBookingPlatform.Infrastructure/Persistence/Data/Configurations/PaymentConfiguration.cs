using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBookingPlatform.Domain.Entities;
using ServiceBookingPlatform.Domain.Enums;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Data.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Currency)
                .IsRequired()
                .HasMaxLength(10)
                .HasDefaultValue("EGP");

            builder.Property(p => p.PaymentMethod)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(p => p.Status)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(PaymentStatus.Pending);

            builder.Property(p => p.TransactionId)
                .HasMaxLength(100);

    
            builder.HasIndex(p => p.BookingId).IsUnique();
            builder.HasIndex(p => p.Status);
            builder.HasIndex(p => p.TransactionId);
            builder.HasIndex(p => p.IsDeleted);


            builder.HasQueryFilter(p => !p.IsDeleted);
        }
    }
}