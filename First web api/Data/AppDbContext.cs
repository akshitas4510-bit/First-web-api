using Microsoft.EntityFrameworkCore;
using First_web_api.Models;

namespace First_web_api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>().ToTable("employee");

            base.OnModelCreating(modelBuilder);
        }
    }
}
