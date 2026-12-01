namespace ClaimTrack.Api.Models
{
    public class Claim
    {
        public int Id { get; set; }

        public string ClaimNumber { get; set; } = string.Empty;

        public string ClaimantName { get; set; } = string.Empty;

        public string ClaimantEmail { get; set; } = string.Empty;

        public string IncidentDescription { get; set; } = string.Empty;

        public DateTime IncidentDate { get; set; }

        public string Status { get; set; } = "Submitted";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string Market { get; set; } = string.Empty;

        // Amount requested by the claimant.
public decimal ClaimedAmount { get; set; }

// Currency of the claimed amount.
public string CurrencyCode { get; set; } = string.Empty;
        public int? AssignedOfficerId { get; set; }

        public ClaimsOfficer? AssignedOfficer { get; set; }
    }
}