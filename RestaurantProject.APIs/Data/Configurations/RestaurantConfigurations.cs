using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantProject.APIs.Data.Entities;

namespace RestaurantProject.APIs.Data.Configurations
{
    public class RestaurantConfigurations : IEntityTypeConfiguration<Restaurant>
    {
        public void Configure(EntityTypeBuilder<Restaurant> builder)
        {
            builder.Property(p=>p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p=>p.Address)
                .IsRequired()
                .HasMaxLength(200);

            // Restaurant → Categories
            builder.HasMany(r => r.Categories)
                .WithOne(c => c.Restaurant)
                .HasForeignKey(c => c.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict); // match the change

        }
    }
}
