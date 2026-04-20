//using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;


namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        // this below will create the table in my database
        public DbSet<Category> Categories { get; set; }

        // this below is the default built in method that help in seeding data 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Anique", Age = 24, Email = "Anique1234@gmail.com", DisplayOrder = 2 },
                new Category { Id = 2, Name = " ali ", Age = 22, Email = "Aliii134@gmail.com", DisplayOrder = 5 },
                new Category { Id = 3, Name = "daud", Age = 22, Email = "ss789@gmail.com", DisplayOrder = 7 },
                new Category { Id = 4, Name = "umer", Age = 32, Email = "jkls@gmail.com", DisplayOrder = 89 }

                );
        }





    }
}
