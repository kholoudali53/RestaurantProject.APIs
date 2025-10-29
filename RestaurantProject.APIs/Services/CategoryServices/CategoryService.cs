using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantProject.APIs.Contracts.Services;
using RestaurantProject.APIs.Data.AppDbContext;
using RestaurantProject.APIs.Data.Entities;
using RestaurantProject.APIs.Dtos.Category;
using RestaurantProject.APIs.Dtos.Product;

namespace RestaurantProject.APIs.Services.CategoryServices
{
    public class CategoryService : ICategoryServices
    {
        private readonly AppDbContext _dbContext;

        public CategoryService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns> Return All Categories </returns>
        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _dbContext.Categories
                .Include(c => c.Restaurant)   // include Restaurant Name
                .Include(c => c.Products)     // include Products of this category
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    RestaurantId = c.RestaurantId,
                    Restaurant = c.Restaurant.Name,
                    Products = c.Products.Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        PictureUrl = p.PictureUrl,
                        Description = p.Description,
                        CategoryId = c.Id,              
                        Category = c.Name
                    }).ToList()
                })
                .ToListAsync();

            return categories;
        }


        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _dbContext.Categories
                .Include(c => c.Restaurant)
                .Include(c => c.Products)
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    RestaurantId = c.RestaurantId,
                    Restaurant = c.Restaurant.Name,
                    Products = c.Products.Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        PictureUrl = p.PictureUrl,
                        Description = p.Description,
                        CategoryId = c.Id,
                        Category = c.Name
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return category;
        }

        public async Task CreateAsync(CreateORUpdateCategoryDto categoryDto)
        {
            //  Check that the Restaurant exists
            var restaurantExists = await _dbContext.Restaurants.AnyAsync(r => r.Id == categoryDto.RestaurantId);
            if (!restaurantExists)
                throw new Exception($"Restaurant with ID {categoryDto.RestaurantId} does not exist.");

            var category = new Category
            {
                Name = categoryDto.Name,
                RestaurantId = categoryDto.RestaurantId.Value  //  exiplicitly type from int? to int
            };
            await _dbContext.Categories.AddAsync(category);
            await _dbContext.SaveChangesAsync();
        }
        public async Task UpdateCategoryAsync(int id, CreateORUpdateCategoryDto categoryDto)
        {
            var category = await _dbContext.Categories.SingleOrDefaultAsync(c => c.Id == id);
            var updatedCategory = category ?? throw new Exception("Category not found");

            category.Name = categoryDto.Name;

            await _dbContext.SaveChangesAsync();
        }
        
        public async Task DeleteCategoryAsync(int id)
        {
            var category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
            var deletedCategory = category ?? throw new Exception("Category not Deleted");

            _dbContext.Categories.Remove(category);
            await _dbContext.SaveChangesAsync();
        }  
    }
}
