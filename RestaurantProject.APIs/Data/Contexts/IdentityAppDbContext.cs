using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RestaurantProject.APIs.Identity;

namespace RestaurantProject.APIs.Data.Contexts
{
    public class IdentityAppDbContext : IdentityDbContext<AppUser>
    {
        // clr create this constructor and i need to inject it in dependency injection in program.cs
        public IdentityAppDbContext(DbContextOptions<IdentityAppDbContext> contextOptions) : base(contextOptions)
        {

        }
    }
}
