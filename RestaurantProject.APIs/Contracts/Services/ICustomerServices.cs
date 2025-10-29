using RestaurantProject.APIs.Dtos.Customer;
using RestaurantProject.APIs.Dtos.Product;

namespace RestaurantProject.APIs.Contracts.Services
{
    public interface ICustomerServices
    {
        Task<CustomerDto> CreateCustomerAsync(CustomerDto customerDto);
        Task<CustomerDto?> GetCustomerByIdAsync(int id);
    }
}
