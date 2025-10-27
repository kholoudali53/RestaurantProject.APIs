namespace RestaurantProject.APIs.Dtos
{
    public class OrderItemDto
    {
        public int id { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
