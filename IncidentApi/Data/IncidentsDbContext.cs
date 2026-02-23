using IncidentApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace IncidentApi.Data
{
    public class IncidentsDbContext : DbContext
    {
        public IncidentsDbContext(DbContextOptions<IncidentsDbContext> options) : base(options) { }
        public DbSet<Incident> Incidents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Incident>(b =>
            {
                b.HasKey(i => i.Id);
                b.Property(i => i.Title).IsRequired().HasMaxLength(200);
                b.Property(i => i.Description).HasMaxLength(4000);
                b.Property(i => i.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
                b.Property(i => i.UpdatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            });
        }
    }
}
