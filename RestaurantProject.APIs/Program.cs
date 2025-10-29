using Microsoft.EntityFrameworkCore;
using RestaurantProject.APIs.Contracts.Services;
using RestaurantProject.APIs.Data.AppDbContext;
using RestaurantProject.APIs.Services.CategoryServices;
using RestaurantProject.APIs.Services.CustomerServices;
using RestaurantProject.APIs.Services.OrderServices;
using RestaurantProject.APIs.Services.ProductServices;
using RestaurantProject.APIs.Services.RestaurantServices;

namespace RestaurantProject.APIs
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<AppDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });


            builder.Services.AddScoped<IRestaurantServices, RestaurantServices>();
            builder.Services.AddScoped<ICategoryServices, CategoryService>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IOrderServices, OrderService>();
            builder.Services.AddScoped<ICustomerServices, CustomerService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
