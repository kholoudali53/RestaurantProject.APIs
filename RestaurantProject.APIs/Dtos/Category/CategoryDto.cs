using RestaurantProject.APIs.Data.Entities;
using RestaurantProject.APIs.Dtos.Product;

namespace RestaurantProject.APIs.Dtos.Category
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }


        public int? RestaurantId { get; set; }
        public string? Restaurant { get; set; }

        public ICollection<ProductDto> Products { get; set; }
    }
}
