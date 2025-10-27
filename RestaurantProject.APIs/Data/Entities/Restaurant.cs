namespace RestaurantProject.APIs.Data.Entities
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public ICollection<Category> Categories { get; set; }
    }
}
