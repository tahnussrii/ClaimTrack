
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClaimTrack.Api.Models;
using ClaimTrack.Api.Data;
using ClaimTrack.Api.DTOs;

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

     
[HttpPost]
public async Task<IActionResult> CreateClaim(CreateClaimRequest request)
{
    // Validate required information.
    if (string.IsNullOrWhiteSpace(request.ClaimantName))
    {
        return BadRequest("Claimant name is required.");
    }

    if (string.IsNullOrWhiteSpace(request.ClaimantEmail))
    {
        return BadRequest("Claimant email is required.");
    }

    if (string.IsNullOrWhiteSpace(request.IncidentDescription))
    {
        return BadRequest("Incident description is required.");
    }

    if (string.IsNullOrWhiteSpace(request.Market))
    {
        return BadRequest("Market is required.");
    }

    if (request.ClaimedAmount <= 0)
{
    return BadRequest("Claimed amount must be greater than zero.");
}

if (string.IsNullOrWhiteSpace(request.CurrencyCode))
{
    return BadRequest("Currency code is required.");
}

    if (request.IncidentDate == default)
    {
        return BadRequest("Incident date is required.");
    }

    // Create a new claim using the submitted information.
    var claim = new Claim
    {
        ClaimantName = request.ClaimantName.Trim(),
        ClaimantEmail = request.ClaimantEmail.Trim(),
        IncidentDescription = request.IncidentDescription.Trim(),
        IncidentDate = request.IncidentDate,
        Market = request.Market.Trim(),
ClaimedAmount = request.ClaimedAmount,
CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant(),
        // Values controlled by the system.
        ClaimNumber =
            $"CLM-{DateTime.UtcNow.Year}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
        Status = "Submitted",
        CreatedAt = DateTime.UtcNow
    };

    _context.Claims.Add(claim);

    await _context.SaveChangesAsync();

    return CreatedAtAction(
        nameof(GetClaimById),
        new { id = claim.Id },
        claim
    );
}


        // PUT: api/claim/1/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateClaimStatus(
            int id,
            UpdateClaimStatusRequest request)
        {
            var allowedStatuses = new[]
            {
                "Submitted",
                "Under Review",
                "Additional Information Required",
                "Approved",
                "Rejected",
                "Settled"
            };

            var newStatus = allowedStatuses.FirstOrDefault(
                status => string.Equals(
                    status,
                    request.Status?.Trim(),
                    StringComparison.OrdinalIgnoreCase
                )
            );

            if (newStatus == null)
            {
                return BadRequest("Invalid claim status.");
            }

            var claim = await _context.Claims.FindAsync(id);

            if (claim == null)
            {
                return NotFound("Claim not found.");
            }

            claim.Status = newStatus;

            await _context.SaveChangesAsync();

            return Ok(claim);
        }

        // PUT: api/claim/1/assign
        [HttpPut("{id}/assign")]
        public async Task<IActionResult> AssignClaim(
            int id,
            AssignClaimRequest request)
        {
            // Find the claim.
            var claim = await _context.Claims.FindAsync(id);

            if (claim == null)
            {
                return NotFound("Claim not found.");
            }

            // Find the officer.
            var officer = await _context.ClaimsOfficers
                .FindAsync(request.OfficerId);

            if (officer == null)
            {
                return NotFound("Claims officer not found.");
            }

            // Check whether the officer is active.
            if (!officer.IsActive)
            {
                return BadRequest(
                    "Cannot assign a claim to an inactive officer.");
            }
// Check whether the claim and officer belong to the same market.
if (string.IsNullOrWhiteSpace(claim.Market) ||
    string.IsNullOrWhiteSpace(officer.Market))
{
    return BadRequest(
        "Both claim and officer must have a market assigned.");
}

if (!string.Equals(
    claim.Market.Trim(),
    officer.Market.Trim(),
    StringComparison.OrdinalIgnoreCase))
{
    return BadRequest(
        "Cannot assign a claim to an officer from a different market.");
}
            // Assign the officer to the claim.
            claim.AssignedOfficerId = officer.Id;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Claim successfully assigned.",
                ClaimId = claim.Id,
                ClaimNumber = claim.ClaimNumber,
                AssignedOfficerId = officer.Id,
                AssignedOfficerName = officer.Name
            });
        }

        // GET: api/claim/unassigned
        [HttpGet("unassigned")]
        public async Task<IActionResult> GetUnassignedClaims()
        {
            var claims = await _context.Claims
                .Where(c => c.AssignedOfficerId == null)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();

            return Ok(claims);
        }

        // GET: api/claim/workload
        [HttpGet("workload")]
        public async Task<IActionResult> GetOfficerWorkload()
        {
            var workload = await _context.ClaimsOfficers
                .Where(o => o.IsActive)
                .Select(o => new
                {
                    OfficerId = o.Id,
                    OfficerName = o.Name,
                    Market = o.Market,

                    ActiveClaimsCount = o.Claims.Count(c =>
    c.Status != "Settled" &&
    c.Status != "Rejected"),

SettledClaimsCount = o.Claims.Count(c =>
    c.Status == "Settled"),

RejectedClaimsCount = o.Claims.Count(c =>
    c.Status == "Rejected"),

ResolvedClaimsCount = o.Claims.Count(c =>
    c.Status == "Settled" ||
    c.Status == "Rejected")
                })
                .OrderByDescending(o => o.ActiveClaimsCount)
                .ToListAsync();

            return Ok(workload);
        }

        // GET: api/claim/track
        [HttpGet("track")]
        public async Task<IActionResult> TrackClaim(
            string claimNumber,
            string email)
        {
            // Validate the search information.
            if (string.IsNullOrWhiteSpace(claimNumber) ||
                string.IsNullOrWhiteSpace(email))
            {
                return BadRequest(
                    "Claim number and email are required.");
            }

            // Find the claim using its claim number and claimant email.
            var claim = await _context.Claims
                .FirstOrDefaultAsync(c =>
                    c.ClaimNumber == claimNumber.Trim() &&
                    c.ClaimantEmail == email.Trim());

            // Return an error if the claim cannot be found.
            if (claim == null)
            {
                return NotFound(
                    "Claim not found. Please check your claim number and email.");
            }

            // Return only the information needed for claim tracking.
            var response = new ClaimTrackingResponse
            {
                ClaimNumber = claim.ClaimNumber,
                Status = claim.Status,
                IncidentDescription = claim.IncidentDescription,
                IncidentDate = claim.IncidentDate,
                CreatedAt = claim.CreatedAt,
                Market = claim.Market
            };

            return Ok(response);
        }

        // GET: api/claim/liability
        [HttpGet("liability")]
        public async Task<IActionResult> GetLiabilityExposure()
        {
            // Outstanding claims are claims not yet settled or rejected.
            var outstandingClaims = await _context.Claims
                .Where(c =>
                    c.Status != "Settled" &&
                    c.Status != "Rejected")
                .ToListAsync();

            // Group outstanding exposure by currency.
            var exposureByCurrency = outstandingClaims
                .GroupBy(c => string.IsNullOrWhiteSpace(c.CurrencyCode)
                    ? "Unknown"
                    : c.CurrencyCode.Trim().ToUpperInvariant())
                .Select(g => new
                {
                    CurrencyCode = g.Key,
                    TotalClaimedAmount = g.Sum(c => c.ClaimedAmount),
                    ClaimsCount = g.Count()
                })
                .ToList();

            // Group outstanding exposure by market and currency.
            var exposureByMarket = outstandingClaims
                .GroupBy(c => new
                {
                    c.Market,
                    CurrencyCode = string.IsNullOrWhiteSpace(c.CurrencyCode)
                        ? "Unknown"
                        : c.CurrencyCode.Trim().ToUpperInvariant()
                })
                .Select(g => new
                {
                    Market = g.Key.Market,
                    CurrencyCode = g.Key.CurrencyCode,
                    TotalClaimedAmount = g.Sum(c => c.ClaimedAmount),
                    ClaimsCount = g.Count()
                })
                .ToList();

            return Ok(new
            {
                OutstandingClaimsCount = outstandingClaims.Count,
                ExposureByCurrency = exposureByCurrency,
                ExposureByMarket = exposureByMarket
            });
        }

    }
}
