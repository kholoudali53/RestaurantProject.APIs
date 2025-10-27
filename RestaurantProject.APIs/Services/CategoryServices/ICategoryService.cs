using RestaurantProject.APIs.Dtos.Category;
namespace RestaurantProject.APIs.Services.CategoryServices
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto> GetCategoryByIdAsync(int id);
        Task CreateAsync(CreateORUpdateCategoryDto dto);
        Task UpdateCategoryAsync(int id, CreateORUpdateCategoryDto categoryDto);
        Task DeleteCategoryAsync(int id);
    }
}
