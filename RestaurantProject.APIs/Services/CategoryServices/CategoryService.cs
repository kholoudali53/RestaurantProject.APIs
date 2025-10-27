using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantProject.APIs.Contracts.Services;
using RestaurantProject.APIs.Data.AppDbContext;
using RestaurantProject.APIs.Data.Entities;
using RestaurantProject.APIs.Dtos.Category;

namespace RestaurantProject.APIs.Services.CategoryServices
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _dbContext;

        public CategoryService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _dbContext.Categories
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name
                }).ToListAsync();

            return categories;
        }

        public Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = _dbContext.Categories
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name
                }).FirstOrDefaultAsync();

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
                RestaurantId = categoryDto.RestaurantId.Value  //  Assign FK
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
