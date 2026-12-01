
using Microsoft.AspNetCore.Mvc;
using ClaimTrack.Api.Models;

namespace ClaimTrack.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClaimController : ControllerBase
    {
        private static readonly List<Claim> claims = new List<Claim>();

        // GET: api/claim
        [HttpGet]
        public IActionResult GetAllClaims()
        {
            return Ok(claims);
        }

        // GET: api/claim/1
        [HttpGet("{id}")]
        public IActionResult GetClaimById(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);

            if (claim == null)
            {
                return NotFound("Claim not found.");
            }

            return Ok(claim);
        }

        // POST: api/claim
        [HttpPost]
        public IActionResult CreateClaim(Claim claim)
        {
            claim.Id = claims.Count + 1;
            claim.ClaimNumber = $"CLM-{DateTime.UtcNow.Year}-{claim.Id:D4}";
            claim.Status = "Submitted";
            claim.CreatedAt = DateTime.UtcNow;

            claims.Add(claim);

            return CreatedAtAction(
                nameof(GetClaimById),
                new { id = claim.Id },
                claim
            );
        }
    }
}
