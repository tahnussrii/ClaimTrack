using Microsoft.EntityFrameworkCore;
using ClaimTrack.Api.Models;

namespace ClaimTrack.Api.Data
{
    public class ClaimDbContext : DbContext
    {
        public ClaimDbContext(DbContextOptions<ClaimDbContext> options)
            : base(options)
        {
        }

        // Database tables.
        public DbSet<Claim> Claims { get; set; }

        public DbSet<ClaimsOfficer> ClaimsOfficers { get; set; }

        // Configure relationships between database tables.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Claim>()
                .HasOne(c => c.AssignedOfficer)
                .WithMany(o => o.Claims)
                .HasForeignKey(c => c.AssignedOfficerId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}