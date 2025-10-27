using System.ComponentModel.DataAnnotations;
namespace RestaurantProject.APIs.Data.Entities.Orders;

public class Order
{
    public int Id { get; set; }
    [EmailAddress]
    public string EmailOfBuyer { get; set; }
    public Address Address { get; set; }
    public ICollection<OrderItem> Items { get; set; }
    public decimal Total { get; set; }
    public DeliveryDetails DeliveryDetails { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public int CustomerId { get; set; }
    public Customer Customer { get; set; }
}
