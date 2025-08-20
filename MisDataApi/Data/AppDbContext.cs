using Microsoft.EntityFrameworkCore;
using MisDataApi.Models;

namespace MisDataApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<MisData> MisData { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MisData>()
                .HasKey(m => m.sr_na); // 👈 use your existing column as PK
        }
    }
}
