
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClaimTrack.Api.Data;
using ClaimTrack.Api.DTOs;
using ClaimTrack.Api.Models;

namespace ClaimTrack.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdditionalInformationController : ControllerBase
    {
        private readonly ClaimDbContext _context;

        public AdditionalInformationController(ClaimDbContext context)
        {
            _context = context;
        }

        // POST: api/AdditionalInformation
        [HttpPost]
        public async Task<IActionResult> CreateRequest(
            CreateAdditionalInformationRequest request)
        {
            // Check whether the claim exists.
            var claim = await _context.Claims
                .FindAsync(request.ClaimId);

            if (claim == null)
            {
                return NotFound("Claim not found.");
            }

            // Check whether the claims officer exists.
            var officer = await _context.ClaimsOfficers
                .FindAsync(request.RequestedByOfficerId);

            if (officer == null)
            {
                return NotFound("Claims officer not found.");
            }

            // Check whether the officer is active.
            if (!officer.IsActive)
            {
                return BadRequest(
                    "Inactive officers cannot request additional information.");
            }

            // Check that the request message is not empty.
            if (string.IsNullOrWhiteSpace(request.RequestMessage))
            {
                return BadRequest("Request message is required.");
            }

            // Create the additional information request.
            var informationRequest = new AdditionalInformation
            {
                ClaimId = claim.Id,
                RequestedByOfficerId = officer.Id,
                RequestMessage = request.RequestMessage.Trim(),
                RequestedAt = DateTime.UtcNow
            };

            _context.AdditionalInformationRequests.Add(informationRequest);

            // Update the claim status.
            claim.Status = "Additional Information Required";

            await _context.SaveChangesAsync();

            return Ok(new
{
    informationRequest.Id,
    informationRequest.ClaimId,
    informationRequest.RequestedByOfficerId,
    informationRequest.RequestMessage,
    informationRequest.RequestedAt,
    informationRequest.ResponseMessage,
    informationRequest.RespondedAt
});
        }
        
        // GET: api/AdditionalInformation/claim/1
        [HttpGet("claim/{claimId}")]
        public async Task<IActionResult> GetRequestsByClaim(int claimId)
        {
            // Check whether the claim exists.
            var claimExists = await _context.Claims
                .AnyAsync(c => c.Id == claimId);

            if (!claimExists)
            {
                return NotFound("Claim not found.");
            }

            // Retrieve all information requests for this claim.
            var requests = await _context.AdditionalInformationRequests
                .Where(a => a.ClaimId == claimId)
                .OrderByDescending(a => a.RequestedAt)
                .ToListAsync();

            return Ok(requests);
        }

        // PUT: api/AdditionalInformation/1/response
        [HttpPut("{id}/response")]
        public async Task<IActionResult> SubmitResponse(
            int id,
            SubmitAdditionalInformationResponse request)
        {
            // Find the additional information request.
            var informationRequest = await _context.AdditionalInformationRequests
                .FindAsync(id);

            if (informationRequest == null)
            {
                return NotFound("Additional information request not found.");
            }

            // Check that the response is not empty.
            if (string.IsNullOrWhiteSpace(request.ResponseMessage))
            {
                return BadRequest("Response message is required.");
            }

            // Prevent the claimant from responding more than once.
            if (informationRequest.RespondedAt != null)
            {
                return BadRequest("A response has already been submitted.");
            }

            // Save the claimant's response.
            informationRequest.ResponseMessage = request.ResponseMessage.Trim();
            informationRequest.RespondedAt = DateTime.UtcNow;

            // Move the claim back to Under Review.
            var claim = await _context.Claims
                .FindAsync(informationRequest.ClaimId);

            if (claim != null)
            {
                claim.Status = "Under Review";
            }

            await _context.SaveChangesAsync();

            return Ok(informationRequest);
        }

    }
    
}

