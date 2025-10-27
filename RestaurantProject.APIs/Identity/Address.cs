namespace RestaurantProject.APIs.Identity
{
    public class Address
    {
        public int id { get; set; }
        public string Street { get; set; }
        public string City { get; set; }

        // FK
        public string AppUserId { get; set; } // unique address for each user 
        public AppUser AppUser { get; set; }
    }
}
