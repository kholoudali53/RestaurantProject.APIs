using Microsoft.EntityFrameworkCore;
using RestaurantProject.APIs.Contracts.Services;
using RestaurantProject.APIs.Data.AppDbContext;
using RestaurantProject.APIs.Data.Entities;
using RestaurantProject.APIs.Dtos.Category;
using RestaurantProject.APIs.Dtos.Customer;

namespace RestaurantProject.APIs.Services.CustomerServices
{
    public class CustomerService : ICustomerServices
    {
        private readonly AppDbContext _appDbContext;

        public CustomerService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<CustomerDto> CreateCustomerAsync(CustomerDto customerDto)
        {
            // Optional: basic validation
            if (string.IsNullOrWhiteSpace(customerDto.Email))
                throw new ArgumentException("Email is required.");

            // Optional: prevent duplicate customers by email
            var existingCustomer = await _appDbContext.Customers
                .FirstOrDefaultAsync(c => c.Email == customerDto.Email);
            if (existingCustomer != null)
                throw new Exception($"A customer with email {customerDto.Email} already exists.");

            // Map DTO to Entity
            var customer = new Customer
            {
                FirstName = customerDto.FirstName,
                LastName = customerDto.LastName,
                Email = customerDto.Email,
                PhoneNumber = customerDto.PhoneNumber
            };

            // Save to DB
            _appDbContext.Customers.Add(customer);
            await _appDbContext.SaveChangesAsync();

            // Map back to DTO with generated ID
            return new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber
            };
        }

        public Task<CustomerDto?> GetCustomerByIdAsync(int id)
        {
            var customer = _appDbContext.Customers
                .Where(c => c.Id == id)
                .Select(c => new CustomerDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber
                }).FirstOrDefaultAsync();

            return customer;
        }
    }
}
