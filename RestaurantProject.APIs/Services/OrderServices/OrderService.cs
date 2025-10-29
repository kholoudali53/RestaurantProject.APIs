using Microsoft.EntityFrameworkCore;
using RestaurantProject.APIs.Contracts.Services;
using RestaurantProject.APIs.Data.AppDbContext;
using RestaurantProject.APIs.Data.Entities.Orders;
using RestaurantProject.APIs.Dtos.OrdersDto;

namespace RestaurantProject.APIs.Services.OrderServices
{
    public class OrderService : IOrderServices
    {
        private readonly AppDbContext _dbContext;

        public OrderService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
        {
            var orders = await _dbContext.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.Items)
                .ThenInclude(i => i.ProductItemOrder)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    EmailOfBuyer = o.EmailOfBuyer,
                    Address = o.Address,
                    Items = o.Items.Select(i => new OrderItemDto
                    {
                        Id = i.Id,
                        ProductId = i.ProductId,
                        Quantity = i.Quantity,
                        Price = i.Price,
                        ProductName = i.ProductItemOrder.name,
                        PictureUrl = i.ProductItemOrder.PictureUrl
                    }).ToList(),
                    Total = o.Total,
                    OrderDate = o.OrderDate,
                    Status = o.Status.ToString(),
                    CustomerId = o.CustomerId,
                    CustomerName = $"{o.Customer.FirstName} {o.Customer.LastName}"
                })
                .ToListAsync();

            return orders;
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto createOrderDto)
        {
            // Validate customer
            var customer = await _dbContext.Customers.FindAsync(createOrderDto.CustomerId);
            if (customer == null)
                throw new Exception($"Customer with ID {createOrderDto.CustomerId} not found.");

            // Create the order
            var order = new Order
            {
                EmailOfBuyer = createOrderDto.EmailOfBuyer,
                Address = createOrderDto.Address,
                OrderDate = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                CustomerId = createOrderDto.CustomerId.Value
            };

            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync(); // save in database

            decimal total = 0m;
            var orderItems = new List<OrderItem>();

            foreach (var itemDto in createOrderDto.Items)
            {
                var product = await _dbContext.Products.FindAsync(itemDto.ProductId);
                if (product == null)
                    throw new Exception($"Product with ID {itemDto.ProductId} not found.");

                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = product.Id,
                    Quantity = itemDto.Quantity,
                    Price = itemDto.Price,
                    ProductItemOrder = new ProductItemOrder
                    {
                        name = product.Name,
                        PictureUrl = product.PictureUrl
                    }
                };

                total += itemDto.Price * itemDto.Quantity;
                orderItems.Add(orderItem);
            }

            // save items in database
            _dbContext.OrderItems.AddRange(orderItems);

            // update total
            order.Total = total;

            await _dbContext.SaveChangesAsync(); // save all in DB

            // Reload the order with all includes
            var createdOrder = await _dbContext.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items)
                    .ThenInclude(i => i.ProductItemOrder)
                .FirstOrDefaultAsync(o => o.Id == order.Id);

            // Map to DTO
            return new OrderDto
            {
                Id = order.Id,
                EmailOfBuyer = order.EmailOfBuyer,
                Address = order.Address,
                Items = orderItems.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price,
                    ProductName = i.ProductItemOrder.name,
                    PictureUrl = i.ProductItemOrder.PictureUrl
                }).ToList(),
                Total = order.Total,
                OrderDate = order.OrderDate,
                Status = order.Status.ToString(),
                CustomerId = order.CustomerId,
                CustomerName = $"{customer.FirstName} {customer.LastName}"
            };
        }
    }
}
