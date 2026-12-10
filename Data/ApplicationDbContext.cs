
using Microsoft.EntityFrameworkCore;
using FixIt.Module7.Models;

namespace FixIt.Module7.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Service> Services => Set<Service>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Insert initial sample services
            modelBuilder.Entity<Service>().HasData(
                new Service
                {
                    Id = 1,
                    Name = "AC Repair",
                    Category = "Home Appliances",
                    Description = "AC maintenance and repair",
                    Price = 1200m,
                    IsAvailable = true
                },
                new Service
                {
                    Id = 2,
                    Name = "TV Repair",
                    Category = "Electronics",
                    Description = "Television repair service",
                    Price = 800m,
                    IsAvailable = true
                },
                new Service
                {
                    Id = 3,
                    Name = "Plumbing",
                    Category = "Home Maintenance",
                    Description = "Pipe leakage repair",
                    Price = 500m,
                    IsAvailable = true
                },
                new Service
                {
                    Id = 4,
                    Name = "Electrical Repair",
                    Category = "Electrical",
                    Description = "Electrical wiring repair",
                    Price = 900m,
                    IsAvailable = true
                },
                new Service
                {
                    Id = 5,
                    Name = "Bike Servicing",
                    Category = "Vehicle Repair",
                    Description = "Two-wheeler maintenance",
                    Price = 1500m,
                    IsAvailable = false
                }
            );
        }
    }
}
