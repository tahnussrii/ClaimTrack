
namespace ClaimTrack.Api.Models
{
    public class AdditionalInformation
    {
        public int Id { get; set; }

        // Claim associated with this request.
        public int ClaimId { get; set; }

        public Claim? Claim { get; set; }

        // Officer who requested the information.
        public int RequestedByOfficerId { get; set; }

        public ClaimsOfficer? RequestedByOfficer { get; set; }

        // Information requested from the claimant.
        public string RequestMessage { get; set; } = string.Empty;

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        // Claimant's response.
        public string? ResponseMessage { get; set; }

        public DateTime? RespondedAt { get; set; }
    }
}
