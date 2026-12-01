namespace ClaimTrack.Api.DTOs
{
    public class CreateClaimsOfficerRequest
    {
        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Market { get; set; } = string.Empty;
    }
}