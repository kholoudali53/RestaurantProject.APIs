using RestaurantProject.APIs.Identity;
using System.ComponentModel.DataAnnotations;

namespace RestaurantProject.APIs.Dtos.Customer
{
    public class Register
    {
        [Required(ErrorMessage = "FirstName is required!")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "LastName is required!")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required!")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required!")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Phone number is required!")]
        [DataType(DataType.PhoneNumber)]
        public string PhoneNo { get; set; }
        public Address Address { get; set; }
    }
}
