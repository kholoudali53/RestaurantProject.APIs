using RestaurantProject.APIs.Dtos.Product;

namespace RestaurantProject.APIs.Services.ProductServices
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);

        Task<ProductDto> CreateProductAsync(CreateProductDto ProductDto);
        Task<ProductDto?> UpdateProductAsync(int id, CreateProductDto ProductDto);
        Task<bool> DeleteProductAsync(int id);
    }
}
