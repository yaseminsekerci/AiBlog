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
      
        public DbSet<Article> Articles { get; set; }
      
        public DbSet<About> Abouts{ get; set; }
      
        public DbSet<Contact> Contacts{ get; set; }
      
        public DbSet<Employee> Employees { get; set; }
      
        public DbSet<TradingVideo> TradingVideos{ get; set; }
      
    }
    }
