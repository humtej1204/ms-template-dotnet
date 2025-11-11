using Microsoft.EntityFrameworkCore;
using HaruTestApi.Customer.Domain;

namespace HaruTestApi.Context.Database
{
    public class AppDBContext: DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options): base(options)
        {
        }

        // Add Entity Models
        public DbSet<CustomerModel> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            // Add Tables each Entity registered
            modelBuilder.Entity<CustomerModel>().ToTable("Customers");

            base.OnModelCreating(modelBuilder);
        }
    }
}
