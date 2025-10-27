using Microsoft.AspNetCore.Mvc;
using RestaurantProject.APIs.Dtos.Category;
using RestaurantProject.APIs.Services.CategoryServices;

namespace RestaurantProject.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("GetAllCategories")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAllCategories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return Ok(categories);
        }

        [HttpGet("GetCategoryBy/{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategoryById(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            
            var result = category ?? throw new Exception("Not found Category");
            
            return Ok(category);
        }

        [HttpPost("CreateCategory")]
        public async Task<ActionResult> CreateCategory([FromBody] CreateORUpdateCategoryDto categoryDto)
        {
            await _categoryService.CreateAsync(categoryDto);
            return Ok("Category created successfully");
        }

        [HttpPut("UpdateCategory/{id}")]
        public async Task<ActionResult> UpdateCategory(int id, [FromBody] CategoryDto categoryDto)
        {
            await _categoryService.UpdateCategoryAsync(id, new CreateORUpdateCategoryDto { Name = categoryDto.Name });
            return Ok("Category updated successfully");
        }

        [HttpDelete("DeleteCategory/{id}")]
        public async Task<ActionResult> DeleteCategory(int id)
        {
            await _categoryService.DeleteCategoryAsync(id);
            return Ok("Category deleted successfully");
        }
    }
}
