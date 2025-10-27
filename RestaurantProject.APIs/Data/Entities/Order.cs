namespace RestaurantProject.APIs.Data.Entities
{
    public class Order
    {
        public int id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
    }
}
