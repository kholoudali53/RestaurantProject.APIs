using Microsoft.EntityFrameworkCore;
using RestaurantProject.APIs.Contracts.Services;
using RestaurantProject.APIs.Data.AppDbContext;
using RestaurantProject.APIs.Data.Entities;
using RestaurantProject.APIs.Dtos.Product;

namespace RestaurantProject.APIs.Services.ProductServices
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _dbContext;

        public ProductService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _dbContext.Products
                .Select(c => new ProductDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    PictureUrl = c.PictureUrl,
                    Description = c.Description,
                    Price = c.Price,
                    CategoryId = c.CategoryId,
                    Category = c.Category.Name
                }).ToListAsync();

            return products;
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _dbContext.Products
                .Where(c => c.Id == id)
                .Select(c => new ProductDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    PictureUrl = c.PictureUrl,
                    Description = c.Description,
                    Price= c.Price,
                    CategoryId = c.CategoryId,
                    Category = c.Category.Name
                }).FirstOrDefaultAsync();

            return product;
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto productDto)
        {
            // Check that the Category exists  
            var categoryExists = await _dbContext.Categories.AnyAsync(c => c.Id == productDto.CategoryId);
            if (!categoryExists)
                throw new Exception($"Category {productDto.CategoryId} does not exist.");

            // Create and save Product
            var product = new Product
            {
                Name = productDto.Name,
                PictureUrl = productDto.PictureUrl,
                Description = productDto.Description,
                Price = productDto.Price,
                CategoryId = productDto.CategoryId.Value
            };

            await _dbContext.Products.AddAsync(product);
            await _dbContext.SaveChangesAsync();

            // Return a clean DTO
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                PictureUrl = product.PictureUrl,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId
            };
        }


        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _dbContext.Products.SingleOrDefaultAsync(c => c.Id == id);
            if (product == null)
            {
                throw new Exception("Product not found");
            }

            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<ProductDto?> UpdateProductAsync(int id, CreateProductDto productDto)
        {
            var product = await _dbContext.Products.Include(p => p.Category).SingleOrDefaultAsync(c => c.Id == id);
            if (product == null)
            {
                throw new Exception("Product not found");
            }

            product.Name = productDto.Name;
            product.PictureUrl = productDto.PictureUrl;
            product.Description = productDto.Description;
            product.Price = productDto.Price;

            await _dbContext.SaveChangesAsync();

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                PictureUrl = product.PictureUrl,
                Description = product.Description,
                Price = product.Price,
                Category = product.Category.Name
            };
        }

       
    }
}
