using RestaurantProject.APIs.Data.Entities.Orders;
using System.ComponentModel.DataAnnotations;

namespace RestaurantProject.APIs.Dtos.OrdersDto
{
    public class CreateOrderDto
    {
        public string EmailOfBuyer { get; set; }
        public Address Address { get; set; }
        public List<CreateOrderItemDto> Items { get; set; } 
        //public int? DeliveryDetailsId { get; set; }  // refer to existing delivery details
        public int? CustomerId { get; set; } // refer to existing customer
    }
}
