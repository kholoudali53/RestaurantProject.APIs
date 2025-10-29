using RestaurantProject.APIs.Dtos.Category;
namespace RestaurantProject.APIs.Contracts.Services
{
    public interface ICategoryServices
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto> GetCategoryByIdAsync(int id);
        Task CreateAsync(CreateORUpdateCategoryDto dto);
        Task UpdateCategoryAsync(int id, CreateORUpdateCategoryDto categoryDto);
        Task DeleteCategoryAsync(int id);
    }
}
