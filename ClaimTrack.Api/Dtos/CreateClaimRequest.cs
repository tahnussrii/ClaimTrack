
namespace ClaimTrack.Api.DTOs
{
    public class CreateClaimRequest
    {
        public string ClaimantName { get; set; } = string.Empty;

        public string ClaimantEmail { get; set; } = string.Empty;

        public string IncidentDescription { get; set; } = string.Empty;

        public DateTime IncidentDate { get; set; }

        public string Market { get; set; } = string.Empty;

        // Amount requested by the claimant.
public decimal ClaimedAmount { get; set; }

// Currency used for the claimed amount
public string CurrencyCode { get; set; } = string.Empty;
    }
}
