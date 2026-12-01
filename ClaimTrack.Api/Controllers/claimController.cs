
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClaimTrack.Api.Models;
using ClaimTrack.Api.Data;

namespace ClaimTrack.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClaimController : ControllerBase
    {
        private readonly ClaimDbContext _context;

        public ClaimController(ClaimDbContext context)
        {
            _context = context;
        }

        // GET: api/claim
        [HttpGet]
        public async Task<IActionResult> GetAllClaims()
        {
            var claims = await _context.Claims
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return Ok(claims);
        }

        // GET: api/claim/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClaimById(int id)
        {
            var claim = await _context.Claims
                .FirstOrDefaultAsync(c => c.Id == id);

            if (claim == null)
            {
                return NotFound("Claim not found.");
            }

            return Ok(claim);
        }

        // POST: api/claim
        [HttpPost]
        public async Task<IActionResult> CreateClaim(Claim claim)
        {
            claim.Id = 0;
            claim.ClaimNumber =
                $"CLM-{DateTime.UtcNow.Year}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

            claim.Status = "Submitted";
            claim.CreatedAt = DateTime.UtcNow;

            _context.Claims.Add(claim);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetClaimById),
                new { id = claim.Id },
                claim
            );
        }
    }
}
