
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
    }
}
