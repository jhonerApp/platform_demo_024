using Microsoft.EntityFrameworkCore;
using PlatformDemo.Core.Models;

namespace PlatformDemo.Core
{
    /// <summary>
    /// Entity Framework DbContext for the PlatformDemo application.
    /// Manages database interactions for ServicePlans and Timesheets entities.
    /// Connects to a SQL Server Express instance and includes data seeding functionality.
    /// </summary>
    public class PlatformDbContext : DbContext
    {
        /// <summary>DbSet for ServicePlan entities. Provides CRUD operations for service plans.</summary>
        public DbSet<ServicePlan> ServicePlans { get; set; }

        /// <summary>DbSet for Timesheet entities. Provides CRUD operations for timesheets.</summary>
        public DbSet<Timesheet> Timesheets { get; set; }

        /// <summary>
        /// Configures the database connection to use SQL Server Express.
        /// Uses Windows Authentication and trusts the self-signed SSL certificate for local development.
        /// </summary>
        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlServer(@"Server=MSI\SQLEXPRESS01;Database=PlatformDemoDB;Trusted_Connection=true;Trust Server Certificate=true;");

        /// <summary>
        /// Seeds the database with sample data (12 service plans, each with 0-5 random timesheets).
        /// Runs only once on initial database creation. Skips if data already exists.
        /// This method generates realistic sample data for testing and demonstration purposes.
        /// </summary>
        public void SeedData()
        {
            // Check if database already has data to prevent duplicate seeding
            if (ServicePlans.Any())
            {
                Console.WriteLine("Database already has data, skipping seed.");
                return;
            }

            try
            {
                Console.WriteLine("Starting to seed database...");
                var random = new Random();

                // Create 12 service plans with purchase dates spread over ~120 days
                for (int i = 1; i <= 12; i++)
                {
                    var plan = new ServicePlan { PurchaseDate = DateTime.UtcNow.AddDays(-i * 10) };

                    // Randomly assign 0-5 timesheets to each plan
                    int sheetCount = random.Next(0, 6);

                    for (int j = 0; j < sheetCount; j++)
                    {
                        plan.Timesheets.Add(new Timesheet
                        {
                            StartTime = DateTime.UtcNow.AddHours(-j),
                            EndTime = DateTime.UtcNow.AddHours(-j + 1),
                            Description = $"Work task {j} for plan {i}"
                        });
                    }
                    ServicePlans.Add(plan);
                }

                // Persist all changes to the database
                SaveChanges();
                Console.WriteLine("Database seeding completed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error seeding database: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                throw;
            }
        }
    }

}
