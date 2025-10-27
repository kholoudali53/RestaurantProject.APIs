using RestaurantProject.APIs.Data.Entities.Orders;
using System.ComponentModel.DataAnnotations;

namespace RestaurantProject.APIs.Data.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        public ICollection<Order> Orders { get; set; }
    }
}
