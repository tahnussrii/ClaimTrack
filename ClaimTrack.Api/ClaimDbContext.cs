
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

        public DbSet<Claim> Claims { get; set; }
    }
}
