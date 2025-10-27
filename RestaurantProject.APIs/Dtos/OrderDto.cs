namespace RestaurantProject.APIs.Dtos
{
    public class OrderDto
    {
        public int id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
