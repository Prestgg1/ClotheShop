using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities;         // Product, Category, Order
using App.Core.Entities.Common;  // User

using Microsoft.EntityFrameworkCore;

namespace App.DAL.Persistance
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        
         public DbSet<User> Users { get; set; } = null!;  // User entity
        public DbSet<Product> Products { get; set; } = null!;  // Product entity
        public DbSet<Category> Categories { get; set; } = null!; // Category entity
        public DbSet<Order> Orders { get; set; } = null!;        

        public DbSet<UserSession> UserSessions {  get; set; } = null!;

    }
}
