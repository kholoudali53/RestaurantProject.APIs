using Microsoft.EntityFrameworkCore;
using RestaurantProject.APIs.Contracts.Services;
using RestaurantProject.APIs.Data.AppDbContext;
using RestaurantProject.APIs.Data.Entities;
using RestaurantProject.APIs.Dtos.Restaurant;

namespace RestaurantProject.APIs.Services.RestaurantServices
{
    public class RestaurantServices : IRestaurantServices
    {
        private readonly AppDbContext _dbContext;

        public RestaurantServices(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<RestaurantDto> CreateRestaurantAsync(RestaurantDto restaurantDto)
        {
            var restaurant = new Restaurant
            {
                Name = restaurantDto.Name,
                Address = restaurantDto.Address
            };
            await _dbContext.Restaurants.AddAsync(restaurant);
            await _dbContext.SaveChangesAsync();

            return new RestaurantDto
            {
                Id = restaurant.Id,
                Name = restaurant.Name,
                Address = restaurant.Address
            };
        }

        public async Task<RestaurantDto?> UpdateRestaurantAsync(int id, RestaurantDto restaurantDto)
        {
            var restaurant = await _dbContext.Restaurants.SingleOrDefaultAsync(r => r.Id == id);
            var updatedRestaurant = restaurant ?? throw new Exception("Restaurant not found");

            restaurant.Name = restaurantDto.Name;
            restaurant.Address = restaurantDto.Address;

            await _dbContext.SaveChangesAsync();

            var updatedRestaurantDto = new RestaurantDto
            {
                Id = restaurant.Id,
                Name = restaurant.Name,
                Address = restaurant.Address
            };

            return updatedRestaurantDto;
        }

    }
}
