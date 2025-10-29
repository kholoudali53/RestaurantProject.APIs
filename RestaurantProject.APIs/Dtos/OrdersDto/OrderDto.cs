using RestaurantProject.APIs.Data.Entities.Orders;

namespace RestaurantProject.APIs.Dtos.OrdersDto
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string EmailOfBuyer { get; set; }
        public Address Address { get; set; }
        public List<OrderItemDto> Items { get; set; }
        public decimal Total { get; set; }
        //public DeliveryDetails DeliveryDetails { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }   
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; } 
    }
}
