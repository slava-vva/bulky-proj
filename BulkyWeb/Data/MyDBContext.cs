

using BulkyWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BulkyWeb.Data
{
    public class MyDBContext : DbContext
    {
        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {


        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Action", DisplayOrder = 1, CreatedDateTime = new DateTime(2025, 10, 01) },
                new Category { Id = 2, Name = "SciFi", DisplayOrder = 2, CreatedDateTime = new DateTime(2025, 10, 01) },
                new Category { Id = 3, Name = "History", DisplayOrder = 3, CreatedDateTime = new DateTime(2025, 10, 01) }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Title = "Coral Island", Author = "Johnatan Swift", Description = "Great Adventures about sailors", ISBN = "34324332" },
                new Product { Id = 2, Title = "The Beach", Author = "Leo DiCaprio", Description = "Movie about curious people", ISBN = "14324332" },
                new Product { Id = 3, Title = "The Departires", Author = "Mett Deimon", Description = "Police detective thriller", ISBN = "122243325" }
            );
            
        }
    }
}
