using RestaurantProject.APIs.Dtos.Restaurant;
namespace RestaurantProject.APIs.Services.RestaurantServices
{
    public interface IRestaurantServices
    {
        Task<RestaurantDto> CreateRestaurantAsync(RestaurantDto restaurantDto);
        Task<RestaurantDto?> UpdateRestaurantAsync(int id, RestaurantDto restaurantDto);
    }
}
