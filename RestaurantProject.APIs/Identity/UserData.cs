using Microsoft.AspNetCore.Identity;

namespace RestaurantProject.APIs.Identity
{
    public static class UserData
    {
        public async static Task SeedAppUserAsync(UserManager<AppUser> _userManager)
        {
           
            var user = new AppUser()
            {
                Email = "kholoudali@gmail.com",
                DisplayName = "Kholoud Ali",
                UserName = "kholoud.ali",
                PhoneNumber = "1234567890",
                Address = new Address
                {
                    Street = "123MainSteet",
                    City = "Cairo"
                },
                
            };

            await _userManager.CreateAsync(user, "P@sswords");
        }
    }
}