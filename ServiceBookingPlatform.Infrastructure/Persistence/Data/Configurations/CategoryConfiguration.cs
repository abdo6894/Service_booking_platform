using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBookingPlatform.Domain.Entities;

namespace ServiceBookingPlatform.Infrastructure.Persistence.Data.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Description)
                .HasMaxLength(500);

            builder.Property(c => c.IconUrl)
                .HasMaxLength(500);

            // ✅ Indexes
            builder.HasIndex(c => c.Name);
            builder.HasIndex(c => c.IsDeleted);

            // ✅ Query Filter - Soft Delete
            builder.HasQueryFilter(c => !c.IsDeleted);
        }
    }
}