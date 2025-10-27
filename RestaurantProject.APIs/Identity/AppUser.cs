using Microsoft.AspNetCore.Identity;

namespace RestaurantProject.APIs.Identity
{
    public class AppUser : IdentityUser
    {
        public string DisplayName { get; set; } // display after login
        public string Email { get; set; }
        public Address Address { get; set; }
    }
}
