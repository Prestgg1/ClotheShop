using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using App.DAL.Persistance;
using App.BL.Services.Abstracts;
using App.BL.Services.Concretes;
using App.DAL.Repositories.Abstracts;
using App.DAL.Repositories.Concretes;
using App.BL.Services.Interfaces;
using App.Core.Entities;
using App.DAL.Repositories.Interfaces;
using App.API.Middlewares;



namespace App.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Environment-based DbContext
            var connectionString = builder.Configuration.GetConnectionString("Default");
            
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                if (builder.Environment.IsDevelopment())
                {
                    options.UseSqlite(connectionString); // Dev = SQLite
                }
                else
                {
                    options.UseNpgsql(connectionString); // Prod = PostgreSQL
                }
            });


            // Controllers
            builder.Services.AddControllers();

            // DI
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IRepostory<Category>, Repostory<Category>>();
            builder.Services.AddScoped<ICategoryService , CategoryService>();
            builder.Services.AddScoped<IRepostory<Product>, Repostory<Product>>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IRepostory<Order>, Repostory<Order>>();
            builder.Services.AddScoped<IOrderService, OrderService>();


            // JWT Authentication
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]);

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });

            builder.Services.AddAuthorization();

            // Swagger


            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            // Program.cs faylında app.UseDeveloperExceptionPage() hissəsindən sonra və ya əvəzinə:
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                catch (Exception ex)
                {
                    context.Response.ContentType = "application/json";

                    context.Response.StatusCode = ex.GetType().Name.Contains("ValidationException") ? 422 : 500;

                    var result = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        error = ex.Message,
                        status = context.Response.StatusCode
                    });
                    await context.Response.WriteAsync(result);
                }
            });

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}