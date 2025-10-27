using Microsoft.AspNetCore.Mvc;
using RestaurantProject.APIs.Dtos.Restaurant;
using RestaurantProject.APIs.Services.RestaurantServices;

namespace RestaurantProject.APIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantController : ControllerBase
    {
        private readonly IRestaurantServices _restaurantServices;

        public RestaurantController(IRestaurantServices restaurantServices)
        {
            _restaurantServices = restaurantServices;
        }

        [HttpPost("CreatRestaurant")]
        public async Task<IActionResult> CreateRestaurant([FromBody] RestaurantDto restaurantDto)
        {
            if (restaurantDto == null)
            {
                return BadRequest("Invalid restaurant data.");
            }

            try
            {
                var createdRestaurant = await _restaurantServices.CreateRestaurantAsync(restaurantDto);
                return CreatedAtAction(nameof(CreateRestaurant), new { id = createdRestaurant.Id }, createdRestaurant);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("UpdateRestaurant/{id}")]
        public async Task<IActionResult> UpdateRestaurant(int id, [FromBody] RestaurantDto restaurantDto)
        {
            if (restaurantDto == null)
            {
                return BadRequest("Invalid restaurant data.");
            }
            try
            {
                var updatedRestaurant = await _restaurantServices.UpdateRestaurantAsync(id, restaurantDto);
                if (updatedRestaurant == null)
                {
                    return NotFound("Restaurant not found.");
                }
                return Ok(updatedRestaurant);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
