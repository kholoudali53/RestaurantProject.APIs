using System.ComponentModel.DataAnnotations;

namespace RestaurantProject.APIs.Dtos.OrdersDto
{
    public class CreateOrderItemDto
    {
        public int? ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
