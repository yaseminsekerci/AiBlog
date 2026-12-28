using AiBlogProject.WebApi.Entities;
using Microsoft.EntityFrameworkCore;        
namespace AiBlogProject.WebApi.Context
{
    public class BlogAIContext:DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-DI8CBL0\\SQLEXPRESS; initial catalog=AiBlogDb ;integrated security=True; TrustServerCertificate=True");
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

    }

    }