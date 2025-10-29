using RestaurantProject.APIs.Data.Entities.Orders;
using RestaurantProject.APIs.Dtos.OrdersDto;

namespace RestaurantProject.APIs.Contracts.Services
{
    public interface IOrderServices
    {
        Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
        //Task<OrderDto?> GetOrderByIdAsync(int id);
        Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto);
        //Task<CreateOrderDto?> UpdateOrderAsync(int id, CreateOrderDto createOrderDto);
        //Task<bool> DeleteOrderAsync(int id);
    }
}
