using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClaimTrack.Api.Data;
using ClaimTrack.Api.Models;
using ClaimTrack.Api.DTOs;

namespace ClaimTrack.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClaimsOfficerController : ControllerBase
    {
        private readonly ClaimDbContext _context;

        public ClaimsOfficerController(ClaimDbContext context)
        {
            _context = context;
        }

        // GET: api/ClaimsOfficer
        [HttpGet]
        public async Task<IActionResult> GetAllOfficers()
        {
            var officers = await _context.ClaimsOfficers
                .OrderBy(o => o.Name)
                .ToListAsync();

            return Ok(officers);
        }

        // POST: api/ClaimsOfficer
        [HttpPost]
        public async Task<IActionResult> CreateOfficer(
            CreateClaimsOfficerRequest request)
        {
            var officer = new ClaimsOfficer
            {
                Name = request.Name,
                Email = request.Email,
                Market = request.Market,
                IsActive = true
            };

            _context.ClaimsOfficers.Add(officer);

            await _context.SaveChangesAsync();

           return CreatedAtAction(
    nameof(GetOfficerById),
    new { id = officer.Id },
    officer
            );
        }
        // GET: api/ClaimsOfficer/1
[HttpGet("{id}")]
public async Task<IActionResult> GetOfficerById(int id)
{
    var officer = await _context.ClaimsOfficers
        .FirstOrDefaultAsync(o => o.Id == id);

    if (officer == null)
    {
        return NotFound("Claims officer not found.");
    }

    return Ok(officer);
}
    }
}