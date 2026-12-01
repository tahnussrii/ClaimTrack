
namespace ClaimTrack.Api.DTOs
{
    public class ClaimTrackingResponse
    {
        public int ClaimId { get; set; }

        public string ClaimNumber { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string IncidentDescription { get; set; } = string.Empty;

        public DateTime IncidentDate { get; set; }

        public DateTime CreatedAt { get; set; }

        public string Market { get; set; } = string.Empty;
    }
}
