using Microsoft.EntityFrameworkCore;

namespace FirstBackendProject.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Consumption> Consumptions { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
