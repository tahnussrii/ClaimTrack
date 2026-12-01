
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

        public DbSet<AdditionalInformation> AdditionalInformationRequests { get; set; }

        // Configure relationships between database tables.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // One claims officer can handle multiple claims.
            modelBuilder.Entity<Claim>()
                .HasOne(c => c.AssignedOfficer)
                .WithMany(o => o.Claims)
                .HasForeignKey(c => c.AssignedOfficerId)
                .OnDelete(DeleteBehavior.SetNull);

            // One claim can have multiple additional information requests.
            modelBuilder.Entity<AdditionalInformation>()
                .HasOne(a => a.Claim)
                .WithMany()
                .HasForeignKey(a => a.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);

            // One officer can create multiple information requests.
            modelBuilder.Entity<AdditionalInformation>()
                .HasOne(a => a.RequestedByOfficer)
                .WithMany()
                .HasForeignKey(a => a.RequestedByOfficerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
