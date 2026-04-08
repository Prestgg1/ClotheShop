

using App.BL.Services.Concretes;
using App.BL.Services.Interfaces;
using App.Core.Entities;
using App.DAL.Repostories.Concretes;
using App.DAL.Repostories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace App.API
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);
            if (builder.Environment.IsDevelopment())
            {
                builder.Services.AddDbContext<AppDbContext>(opt =>
                    opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));
            }
            else
            {
                builder.Services.AddDbContext<AppDbContext>(opt =>
                    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
            }
            builder.Services.AddScoped<IRepostory<Product> , Repostory<Product>>();
            builder.Services.AddScoped<IProductService , ProductService>();
            builder.Services.AddScoped<IRepostory<Order>, Repostory<Order>>();
            builder.Services.AddScoped<IOrderService, OrderService>();  
            builder.Services.AddScoped<IRepostory<Category>, Repostory<Category>>();
            builder.Services.AddScoped<ICategoryService , CategoryService>();

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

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
