
namespace ClaimTrack.Api.DTOs
{
    public class CreateClaimRequest
    {
        public string ClaimantName { get; set; } = string.Empty;

        public string ClaimantEmail { get; set; } = string.Empty;

        public string IncidentDescription { get; set; } = string.Empty;

        public DateTime IncidentDate { get; set; }

        public string Market { get; set; } = string.Empty;
    }
}
