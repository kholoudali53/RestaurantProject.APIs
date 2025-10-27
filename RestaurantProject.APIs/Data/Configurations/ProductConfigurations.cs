using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantProject.APIs.Data.Entities;

namespace RestaurantProject.APIs.Data.Configurations
{
    public class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.PictureUrl)
                     .HasMaxLength(200);

            builder.Property(p => p.Description)
                     .HasMaxLength(500);

            builder.Property(p => p.Price)
                     .IsRequired()
                     .HasColumnType("decimal(18,2)");

            // Relationship configuration
            builder.HasOne(p => p.Category)
                   .WithMany(c => c.Products)
                   .HasForeignKey(p => p.CategoryId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.OrderItems)
                     .WithOne(oi => oi.Product)
                     .HasForeignKey(oi => oi.ProductId)
                     .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
