using RestaurantProject.APIs.Dtos.OrdersDto;
using RestaurantProject.APIs.Dtos.Product;

namespace RestaurantProject.APIs.Contracts.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
        Task<OrderDto?> GetOrderByIdAsync(int id);
        Task<OrderDto> CreateOrderAsync(CreateProductDto ProductDto);
        Task<OrderDto?> UpdateOrderAsync(int id, CreateProductDto ProductDto);
        Task<bool> DeleteOrderAsync(int id);
    }
}
