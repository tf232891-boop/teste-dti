using LeadManager.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LeadManager.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Lead> Leads { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Lead>()
                .Property(e => e.Price)
                .HasConversion<double>();
            base.OnModelCreating(modelBuilder);
        }
    }
}
