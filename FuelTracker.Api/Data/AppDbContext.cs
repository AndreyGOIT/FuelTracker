using Microsoft.EntityFrameworkCore;
using FuelTracker.Api.Models;

namespace FuelTracker.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<FuelEntry> FuelEntries { get; set; } = null!;
    }
}
